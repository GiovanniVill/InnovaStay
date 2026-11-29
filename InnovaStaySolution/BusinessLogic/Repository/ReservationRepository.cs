using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Model;

namespace BusinessLogic.Repository
{
    public class ReservationRepository
    {
        private readonly string _connectionString;

        public ReservationRepository()
        {
            _connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=InnovaStayDB;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        public ReservationRepository(string connectionString)
        {
            _connectionString = string.IsNullOrWhiteSpace(connectionString)
                ? @"Server=(localdb)\MSSQLLocalDB;Database=InnovaStayDB;Trusted_Connection=True;TrustServerCertificate=True;"
                : connectionString;
        }

        public static int CalculateBillableNights(DateTime checkInDate, DateTime checkOutDate)
        {
            if (checkOutDate <= checkInDate)
                return 0;

            double totalHours = (checkOutDate - checkInDate).TotalHours;
            return Math.Max(1, (int)Math.Ceiling(totalHours / 24.0));
        }

        public bool IsRoomAvailable(int roomId, DateTime checkInDate, DateTime checkOutDate, int? excludeReservationId = null)
        {
            if (roomId <= 0 || checkOutDate <= checkInDate)
                return false;

            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                string[] statusCols = { "status", "Status" };
                string[] idCols = { "ReservationId", "reservation_id" };

                foreach (string sCol in statusCols)
                {
                    foreach (string idCol in idCols)
                    {
                        try
                        {
                            string sql = $@"
                                SELECT COUNT(1)
                                FROM dbo.Reservations
                                WHERE RoomId = @RoomId
                                  AND [{sCol}] NOT IN ('Cancelled', 'Canceled', 'Checked-Out', 'CheckedOut')
                                  AND CheckInDate < @CheckOutDate
                                  AND CheckOutDate > @CheckInDate
                                  AND (@ExcludeId IS NULL OR [{idCol}] <> @ExcludeId);";

                            using var cmd = new SqlCommand(sql, conn);
                            cmd.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                            cmd.Parameters.Add("@CheckInDate", SqlDbType.DateTime).Value = checkInDate;
                            cmd.Parameters.Add("@CheckOutDate", SqlDbType.DateTime).Value = checkOutDate;
                            cmd.Parameters.Add("@ExcludeId", SqlDbType.Int).Value = (object?)excludeReservationId ?? DBNull.Value;

                            int conflicts = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
                            return conflicts == 0;
                        }
                        catch
                        {
                            // Try next column combination
                        }
                    }
                }
            }
            catch
            {
                // Fall through
            }

            return true;
        }

        public (bool Success, string Message, int ReservationId) CreateReservation(ReservationModel model)
        {
            if (model == null)
                return (false, "Reservation details are missing.", 0);

            if (model.CheckOutDate <= model.CheckInDate)
                return (false, "Check-out date and time must be later than check-in date and time.", 0);

            int billableNights = CalculateBillableNights(model.CheckInDate, model.CheckOutDate);
            if (model.TotalAmount < 0)
                model.TotalAmount = billableNights * 0m;

            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var actualColumns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                using (var colCmd = new SqlCommand(
                    "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'Reservations'",
                    conn))
                using (var reader = colCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string col = reader.GetString(0);
                        actualColumns[col] = col;
                    }
                }

                var insertCols = new List<string>();
                var insertParams = new List<string>();
                var usedColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using var cmd = new SqlCommand { Connection = conn };
                int paramIndex = 0;

                void AddColumnValue(string[] candidateNames, object? val, SqlDbType dbType)
                {
                    foreach (string candidate in candidateNames)
                    {
                        if (actualColumns.TryGetValue(candidate, out string? realCol) && usedColumns.Add(realCol))
                        {
                            string pName = $"@p{paramIndex++}";
                            insertCols.Add($"[{realCol}]");
                            insertParams.Add(pName);
                            cmd.Parameters.Add(pName, dbType).Value = val ?? DBNull.Value;
                            return;
                        }
                    }
                }

                AddColumnValue(new[] { "GuestId", "guest_id" }, model.GuestId, SqlDbType.Int);
                AddColumnValue(new[] { "RoomId", "room_id" }, model.RoomId, SqlDbType.Int);
                AddColumnValue(new[] { "CheckInDate", "check_in_date" }, model.CheckInDate, SqlDbType.DateTime);
                AddColumnValue(new[] { "CheckOutDate", "check_out_date" }, model.CheckOutDate, SqlDbType.DateTime);
                AddColumnValue(new[] { "TotalAmount", "total_amount" }, model.TotalAmount, SqlDbType.Decimal);
                AddColumnValue(new[] { "status", "Status" }, string.IsNullOrWhiteSpace(model.Status) ? "Reserved" : model.Status.Trim(), SqlDbType.NVarChar);
                AddColumnValue(new[] { "IdType", "id_type" }, string.IsNullOrWhiteSpace(model.IdType) ? null : model.IdType.Trim(), SqlDbType.NVarChar);
                AddColumnValue(new[] { "IdNumber", "id_number" }, string.IsNullOrWhiteSpace(model.IdNumber) ? null : model.IdNumber.Trim(), SqlDbType.NVarChar);
                AddColumnValue(new[] { "GuestName", "guest_name" }, string.IsNullOrWhiteSpace(model.GuestName) ? null : model.GuestName.Trim(), SqlDbType.NVarChar);
                AddColumnValue(new[] { "RoomNumber", "room_number" }, string.IsNullOrWhiteSpace(model.RoomNumber) ? null : model.RoomNumber.Trim(), SqlDbType.NVarChar);
                AddColumnValue(new[] { "RoomType", "room_type" }, string.IsNullOrWhiteSpace(model.RoomType) ? null : model.RoomType.Trim(), SqlDbType.NVarChar);
                AddColumnValue(new[] { "CreatedAt", "created_at" }, model.CreatedAt == default ? DateTime.Now : model.CreatedAt, SqlDbType.DateTime);

                if (insertCols.Count == 0)
                    return (false, "No matching columns found in dbo.Reservations.", 0);

                cmd.CommandText = $"INSERT INTO dbo.Reservations ({string.Join(", ", insertCols)}) VALUES ({string.Join(", ", insertParams)}); SELECT CAST(SCOPE_IDENTITY() AS INT);";
                object? scalar = cmd.ExecuteScalar();
                int newId = scalar != null && scalar != DBNull.Value ? Convert.ToInt32(scalar) : 0;
                model.ReservationId = newId;

                return newId > 0
                    ? (true, "Reservation created.", newId)
                    : (false, "Failed to create reservation.", 0);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, 0);
            }
        }

        public List<ReservationModel> GetRecentReservations(int limit = 500)
        {
            var list = new List<ReservationModel>();

            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                foreach (string orderCol in new[] { "ReservationId", "reservation_id" })
                {
                    try
                    {
                        using var cmd = new SqlCommand(
                            $"SELECT TOP (@Limit) * FROM dbo.Reservations ORDER BY [{orderCol}] DESC;",
                            conn);
                        cmd.Parameters.Add("@Limit", SqlDbType.Int).Value = Math.Max(1, limit);

                        using var reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            list.Add(MapReservation(reader));
                        }

                        if (list.Count > 0)
                            break;
                    }
                    catch
                    {
                        // Try next order column
                    }
                }

                if (list.Count == 0)
                {
                    using var fallbackCmd = new SqlCommand(
                        "SELECT TOP (@Limit) * FROM dbo.Reservations;",
                        conn);
                    fallbackCmd.Parameters.Add("@Limit", SqlDbType.Int).Value = Math.Max(1, limit);
                    using var reader = fallbackCmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(MapReservation(reader));
                    }
                }
            }
            catch
            {
                // Return whatever rows were read
            }

            return list;
        }

        public List<ReservationModel> GetPendingCheckIns()
        {
            return GetRecentReservations(500).FindAll(r =>
            {
                string st = (r.Status ?? "").Trim();
                return st.Equals("Reserved", StringComparison.OrdinalIgnoreCase) ||
                       st.Equals("Confirmed", StringComparison.OrdinalIgnoreCase) ||
                       st.Equals("Pending", StringComparison.OrdinalIgnoreCase);
            });
        }

        public List<ReservationModel> GetActiveStays()
        {
            return GetRecentReservations(500).FindAll(r =>
            {
                string st = (r.Status ?? "").Trim();
                return st.Equals("Checked-In", StringComparison.OrdinalIgnoreCase) ||
                       st.Equals("CheckedIn", StringComparison.OrdinalIgnoreCase) ||
                       st.Equals("Occupied", StringComparison.OrdinalIgnoreCase);
            });
        }

        public (bool Success, string Message) CheckInGuest(int reservationId, int roomId)
        {
            return UpdateStatus(reservationId, roomId, "Checked-In", "Occupied");
        }

        public (bool Success, string Message) CheckOutGuest(int reservationId, int roomId)
        {
            return UpdateStatus(reservationId, roomId, "Checked-Out", "Available");
        }

        private (bool Success, string Message) UpdateStatus(int reservationId, int roomId, string reservationStatus, string roomStatus)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                int rows = 0;
                foreach (string statusCol in new[] { "status", "Status" })
                {
                    foreach (string idCol in new[] { "ReservationId", "reservation_id" })
                    {
                        try
                        {
                            using var resCmd = new SqlCommand(
                                $"UPDATE dbo.Reservations SET [{statusCol}] = @Status WHERE [{idCol}] = @ReservationId;",
                                conn);
                            resCmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = reservationStatus;
                            resCmd.Parameters.Add("@ReservationId", SqlDbType.Int).Value = reservationId;
                            rows = resCmd.ExecuteNonQuery();
                            if (rows > 0) break;
                        }
                        catch
                        {
                            // Try next column combination
                        }
                    }
                    if (rows > 0) break;
                }

                if (roomId > 0)
                {
                    foreach (string statusCol in new[] { "status", "Status" })
                    {
                        foreach (string idCol in new[] { "RoomId", "room_id" })
                        {
                            try
                            {
                                using var roomCmd = new SqlCommand(
                                    $"UPDATE dbo.tbl_Rooms SET [{statusCol}] = @RoomStatus WHERE [{idCol}] = @RoomId;",
                                    conn);
                                roomCmd.Parameters.Add("@RoomStatus", SqlDbType.NVarChar, 50).Value = roomStatus;
                                roomCmd.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                                if (roomCmd.ExecuteNonQuery() > 0) break;
                            }
                            catch
                            {
                                // Try next column combination
                            }
                        }
                    }
                }

                return rows > 0
                    ? (true, "Updated.")
                    : (false, "Reservation not found.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        private static ReservationModel MapReservation(SqlDataReader reader)
        {
            var model = new ReservationModel();

            for (int i = 0; i < reader.FieldCount; i++)
            {
                string col = reader.GetName(i);
                object val = reader.GetValue(i);
                if (val == null || val == DBNull.Value) continue;

                if (col.Equals("ReservationId", StringComparison.OrdinalIgnoreCase) || col.Equals("reservation_id", StringComparison.OrdinalIgnoreCase))
                    model.ReservationId = Convert.ToInt32(val);
                else if (col.Equals("GuestId", StringComparison.OrdinalIgnoreCase) || col.Equals("guest_id", StringComparison.OrdinalIgnoreCase))
                    model.GuestId = Convert.ToInt32(val);
                else if (col.Equals("RoomId", StringComparison.OrdinalIgnoreCase) || col.Equals("room_id", StringComparison.OrdinalIgnoreCase))
                    model.RoomId = Convert.ToInt32(val);
                else if (col.Equals("CheckInDate", StringComparison.OrdinalIgnoreCase))
                    model.CheckInDate = Convert.ToDateTime(val);
                else if (col.Equals("CheckOutDate", StringComparison.OrdinalIgnoreCase))
                    model.CheckOutDate = Convert.ToDateTime(val);
                else if (col.Equals("TotalAmount", StringComparison.OrdinalIgnoreCase) || col.Equals("total_amount", StringComparison.OrdinalIgnoreCase))
                    model.TotalAmount = Convert.ToDecimal(val);
                else if (col.Equals("status", StringComparison.OrdinalIgnoreCase) || col.Equals("Status", StringComparison.OrdinalIgnoreCase))
                    model.Status = val.ToString()!.Trim();
                else if (col.Equals("IdType", StringComparison.OrdinalIgnoreCase) || col.Equals("id_type", StringComparison.OrdinalIgnoreCase))
                    model.IdType = val.ToString()!.Trim();
                else if (col.Equals("IdNumber", StringComparison.OrdinalIgnoreCase) || col.Equals("id_number", StringComparison.OrdinalIgnoreCase))
                    model.IdNumber = val.ToString()!.Trim();
                else if (col.Equals("GuestName", StringComparison.OrdinalIgnoreCase))
                    model.GuestName = val.ToString()!.Trim();
                else if (col.Equals("RoomNumber", StringComparison.OrdinalIgnoreCase))
                    model.RoomNumber = val.ToString()!.Trim();
                else if (col.Equals("RoomType", StringComparison.OrdinalIgnoreCase))
                    model.RoomType = val.ToString()!.Trim();
            }

            return model;
        }
    }
}