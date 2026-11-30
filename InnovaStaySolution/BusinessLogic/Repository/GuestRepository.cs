using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Model;

namespace BusinessLogic.Repository
{
    public class GuestRepository
    {
        private readonly string _connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=InnovaStayDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public GuestRepository()
        {
        }

        public GuestRepository(string connectionString)
        {
            if (!string.IsNullOrWhiteSpace(connectionString))
                _connectionString = connectionString;
        }

        public bool IsIdNumberInUse(string idNumber, int? excludeGuestId = null)
        {
            string normalized = (idNumber ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(normalized))
                return false;

            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.tbl_Guests
                WHERE LTRIM(RTRIM(ISNULL(id_number, ''))) <> ''
                  AND LOWER(LTRIM(RTRIM(id_number))) = LOWER(@IdNumber)
                  AND (@ExcludeGuestId IS NULL OR guest_id <> @ExcludeGuestId);";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@IdNumber", SqlDbType.NVarChar, 100).Value = normalized;
            cmd.Parameters.Add("@ExcludeGuestId", SqlDbType.Int).Value = (object?)excludeGuestId ?? DBNull.Value;

            conn.Open();
            int count = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
            return count > 0;
        }

        public GuestModel? GetGuestByIdNumber(string idNumber)
        {
            string normalized = (idNumber ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(normalized))
                return null;

            const string sql = @"
                SELECT TOP 1
                    guest_id,
                    first_name,
                    middle_name,
                    last_name,
                    email,
                    phone_number,
                    address,
                    age,
                    date_of_birth,
                    id_type,
                    id_number,
                    created_at,
                    updated_at
                FROM dbo.tbl_Guests
                WHERE LTRIM(RTRIM(ISNULL(id_number, ''))) <> ''
                  AND LOWER(LTRIM(RTRIM(id_number))) = LOWER(@IdNumber)
                ORDER BY guest_id DESC;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@IdNumber", SqlDbType.NVarChar, 100).Value = normalized;

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            return new GuestModel
            {
                GuestId = reader["guest_id"] != DBNull.Value ? Convert.ToInt32(reader["guest_id"]) : 0,
                FirstName = reader["first_name"] != DBNull.Value ? reader["first_name"].ToString() ?? string.Empty : string.Empty,
                MiddleName = reader["middle_name"] != DBNull.Value ? reader["middle_name"].ToString() ?? string.Empty : string.Empty,
                LastName = reader["last_name"] != DBNull.Value ? reader["last_name"].ToString() ?? string.Empty : string.Empty,
                Email = reader["email"] != DBNull.Value ? reader["email"].ToString() ?? string.Empty : string.Empty,
                PhoneNumber = reader["phone_number"] != DBNull.Value ? reader["phone_number"].ToString() ?? string.Empty : string.Empty,
                Address = reader["address"] != DBNull.Value ? reader["address"].ToString() ?? string.Empty : string.Empty,
                Age = reader["age"] != DBNull.Value ? Convert.ToInt32(reader["age"]) : 0,
                DateOfBirth = reader["date_of_birth"] != DBNull.Value ? Convert.ToDateTime(reader["date_of_birth"]) : null,
                IdType = reader["id_type"] != DBNull.Value ? reader["id_type"].ToString() ?? string.Empty : string.Empty,
                IdNumber = reader["id_number"] != DBNull.Value ? reader["id_number"].ToString() ?? string.Empty : string.Empty,
                CreatedAt = reader["created_at"] != DBNull.Value ? Convert.ToDateTime(reader["created_at"]) : DateTime.MinValue,
                UpdatedAt = reader["updated_at"] != DBNull.Value ? Convert.ToDateTime(reader["updated_at"]) : DateTime.MinValue
            };
        }

        public DataTable GetAllGuestInventory(string search = "")
        {
            var dt = new DataTable();

            const string query = @"
                WITH RankedReservations AS (
                    SELECT
                        r.*,
                        ROW_NUMBER() OVER (
                            PARTITION BY r.GuestId
                            ORDER BY
                                CASE
                                    WHEN LTRIM(RTRIM(ISNULL(r.Status, ''))) IN ('Checked-In', 'CheckedIn', 'Occupied') THEN 1
                                    WHEN LTRIM(RTRIM(ISNULL(r.Status, ''))) IN ('Reserved', 'Confirmed', 'Pending') THEN 2
                                    ELSE 3
                                END ASC,
                                r.ReservationId DESC
                        ) AS rn
                    FROM dbo.Reservations r
                ),
                GuestBookedRooms AS (
                    SELECT
                        r.GuestId,
                        STUFF((
                            SELECT DISTINCT ', ' + ISNULL(rm2.room_number, CAST(r2.RoomId AS NVARCHAR(20)))
                            FROM dbo.Reservations r2
                            LEFT JOIN dbo.tbl_Rooms rm2 ON r2.RoomId = rm2.room_id
                            WHERE r2.GuestId = r.GuestId
                            FOR XML PATH(''), TYPE
                        ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS BookedRooms,
                        STUFF((
                            SELECT DISTINCT ', ' + ISNULL(rm2.room_type, 'Room')
                            FROM dbo.Reservations r2
                            LEFT JOIN dbo.tbl_Rooms rm2 ON r2.RoomId = rm2.room_id
                            WHERE r2.GuestId = r.GuestId
                            FOR XML PATH(''), TYPE
                        ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS BookedRoomTypes
                    FROM dbo.Reservations r
                    GROUP BY r.GuestId
                )
                SELECT
                    g.guest_id AS [Guest ID],
                    ISNULL(NULLIF(LTRIM(RTRIM(CONCAT(g.first_name, ' ', g.middle_name, ' ', g.last_name))), ''), 'Guest #' + CAST(g.guest_id AS NVARCHAR)) AS [Guest Name],
                    g.phone_number AS [Contact],
                    g.email AS [Email],
                    ISNULL(g.address, '') AS [Address],
                    ISNULL(g.age, 0) AS [Age],
                    g.date_of_birth AS [Date of Birth],
                    ISNULL(g.id_type, '') AS [ID Type],
                    ISNULL(g.id_number, '') AS [ID Number],
                    COUNT(r_all.ReservationId) AS [Total Stays],
                    ISNULL(NULLIF(gbr.BookedRooms, ''), ISNULL(rm.room_number, 'None')) AS [Room],
                    ISNULL(NULLIF(gbr.BookedRoomTypes, ''), ISNULL(rm.room_type, 'None')) AS [Room Type],
                    r_cur.CheckInDate AS [Check-In],
                    r_cur.CheckOutDate AS [Check-Out],
                    ISNULL(SUM(r_all.TotalAmount), 0) AS [Total],
                    ISNULL(r_cur.Status, 'Registered') AS [Status]
                FROM dbo.tbl_Guests g
                LEFT JOIN dbo.Reservations r_all ON g.guest_id = r_all.GuestId
                LEFT JOIN RankedReservations r_cur ON g.guest_id = r_cur.GuestId AND r_cur.rn = 1
                LEFT JOIN GuestBookedRooms gbr ON g.guest_id = gbr.GuestId
                LEFT JOIN dbo.tbl_Rooms rm ON r_cur.RoomId = rm.room_id
                WHERE (@Search = ''
                       OR g.first_name LIKE '%' + @Search + '%'
                       OR g.middle_name LIKE '%' + @Search + '%'
                       OR g.last_name LIKE '%' + @Search + '%'
                       OR g.phone_number LIKE '%' + @Search + '%'
                       OR g.email LIKE '%' + @Search + '%'
                       OR ISNULL(g.id_number, '') LIKE '%' + @Search + '%'
                       OR CAST(g.guest_id AS NVARCHAR(20)) LIKE '%' + @Search + '%')
                GROUP BY
                    g.guest_id,
                    g.first_name,
                    g.middle_name,
                    g.last_name,
                    g.phone_number,
                    g.email,
                    g.address,
                    g.age,
                    g.date_of_birth,
                    g.id_type,
                    g.id_number,
                    gbr.BookedRooms,
                    gbr.BookedRoomTypes,
                    rm.room_number,
                    rm.room_type,
                    r_cur.CheckInDate,
                    r_cur.CheckOutDate,
                    r_cur.Status
                ORDER BY g.guest_id DESC;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 150).Value = search?.Trim() ?? string.Empty;

            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);

            return dt;
        }

        public List<GuestModel> GetAllGuests()
        {
            var list = new List<GuestModel>();

            const string query = @"
                SELECT
                    guest_id,
                    first_name,
                    middle_name,
                    last_name,
                    email,
                    phone_number,
                    address,
                    age,
                    date_of_birth,
                    id_type,
                    id_number,
                    created_at,
                    updated_at
                FROM dbo.tbl_Guests
                ORDER BY guest_id DESC;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            conn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new GuestModel
                {
                    GuestId = reader["guest_id"] != DBNull.Value ? Convert.ToInt32(reader["guest_id"]) : 0,
                    FirstName = reader["first_name"] != DBNull.Value ? reader["first_name"].ToString() ?? string.Empty : string.Empty,
                    MiddleName = reader["middle_name"] != DBNull.Value ? reader["middle_name"].ToString() ?? string.Empty : string.Empty,
                    LastName = reader["last_name"] != DBNull.Value ? reader["last_name"].ToString() ?? string.Empty : string.Empty,
                    Email = reader["email"] != DBNull.Value ? reader["email"].ToString() ?? string.Empty : string.Empty,
                    PhoneNumber = reader["phone_number"] != DBNull.Value ? reader["phone_number"].ToString() ?? string.Empty : string.Empty,
                    Address = reader["address"] != DBNull.Value ? reader["address"].ToString() ?? string.Empty : string.Empty,
                    Age = reader["age"] != DBNull.Value ? Convert.ToInt32(reader["age"]) : 0,
                    DateOfBirth = reader["date_of_birth"] != DBNull.Value ? Convert.ToDateTime(reader["date_of_birth"]) : null,
                    IdType = reader["id_type"] != DBNull.Value ? reader["id_type"].ToString() ?? string.Empty : string.Empty,
                    IdNumber = reader["id_number"] != DBNull.Value ? reader["id_number"].ToString() ?? string.Empty : string.Empty,
                    CreatedAt = reader["created_at"] != DBNull.Value ? Convert.ToDateTime(reader["created_at"]) : DateTime.MinValue,
                    UpdatedAt = reader["updated_at"] != DBNull.Value ? Convert.ToDateTime(reader["updated_at"]) : DateTime.MinValue
                });
            }

            return list;
        }

        public bool AddGuest(GuestModel guest, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (!string.IsNullOrWhiteSpace(guest.IdNumber) && IsIdNumberInUse(guest.IdNumber))
            {
                errorMessage = $"ID number \"{guest.IdNumber.Trim()}\" is already registered to another guest.";
                return false;
            }

            try
            {
                const string sql = @"
                    INSERT INTO dbo.tbl_Guests (
                        first_name, middle_name, last_name, email, phone_number,
                        address, age, date_of_birth, id_type, id_number, created_at, updated_at
                    )
                    VALUES (
                        @FirstName, @MiddleName, @LastName, @Email, @PhoneNumber,
                        @Address, @Age, @DateOfBirth, @IdType, @IdNumber, GETDATE(), GETDATE()
                    );";

                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = guest.FirstName.Trim();
                cmd.Parameters.Add("@MiddleName", SqlDbType.NVarChar, 50).Value = guest.MiddleName.Trim();
                cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = guest.LastName.Trim();
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = guest.Email.Trim();
                cmd.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar, 20).Value = guest.PhoneNumber.Trim();
                cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value = guest.Address.Trim();
                cmd.Parameters.Add("@Age", SqlDbType.Int).Value = guest.Age;
                cmd.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = (object?)guest.DateOfBirth?.Date ?? DBNull.Value;
                cmd.Parameters.Add("@IdType", SqlDbType.NVarChar, 80).Value = guest.IdType.Trim();
                cmd.Parameters.Add("@IdNumber", SqlDbType.NVarChar, 100).Value = guest.IdNumber.Trim();

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows <= 0)
                {
                    errorMessage = "No guest row was inserted.";
                    return false;
                }

                return true;
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                errorMessage = ex.Message.Contains("id_number", StringComparison.OrdinalIgnoreCase) ||
                               ex.Message.Contains("UX_tbl_Guests_IdNumber", StringComparison.OrdinalIgnoreCase)
                    ? $"ID number \"{guest.IdNumber.Trim()}\" is already registered to another guest."
                    : "A guest with that Email or ID number already exists.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool UpdateGuest(GuestModel guest, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (!string.IsNullOrWhiteSpace(guest.IdNumber) && IsIdNumberInUse(guest.IdNumber, guest.GuestId))
            {
                errorMessage = $"ID number \"{guest.IdNumber.Trim()}\" is already registered to another guest.";
                return false;
            }

            try
            {
                const string sql = @"
                    UPDATE dbo.tbl_Guests
                    SET first_name = @FirstName,
                        middle_name = @MiddleName,
                        last_name = @LastName,
                        email = @Email,
                        phone_number = @PhoneNumber,
                        address = @Address,
                        age = @Age,
                        date_of_birth = @DateOfBirth,
                        id_type = @IdType,
                        id_number = @IdNumber,
                        updated_at = GETDATE()
                    WHERE guest_id = @GuestId;";

                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@GuestId", SqlDbType.Int).Value = guest.GuestId;
                cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = guest.FirstName.Trim();
                cmd.Parameters.Add("@MiddleName", SqlDbType.NVarChar, 50).Value = guest.MiddleName.Trim();
                cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = guest.LastName.Trim();
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = guest.Email.Trim();
                cmd.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar, 20).Value = guest.PhoneNumber.Trim();
                cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value = guest.Address.Trim();
                cmd.Parameters.Add("@Age", SqlDbType.Int).Value = guest.Age;
                cmd.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = (object?)guest.DateOfBirth?.Date ?? DBNull.Value;
                cmd.Parameters.Add("@IdType", SqlDbType.NVarChar, 80).Value = guest.IdType.Trim();
                cmd.Parameters.Add("@IdNumber", SqlDbType.NVarChar, 100).Value = guest.IdNumber.Trim();

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows <= 0)
                {
                    errorMessage = "No guest row was updated.";
                    return false;
                }

                return true;
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                errorMessage = ex.Message.Contains("id_number", StringComparison.OrdinalIgnoreCase) ||
                               ex.Message.Contains("UX_tbl_Guests_IdNumber", StringComparison.OrdinalIgnoreCase)
                    ? $"ID number \"{guest.IdNumber.Trim()}\" is already registered to another guest."
                    : "A guest with that Email or ID number already exists.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool DeleteGuest(int guestId, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                const string sql = "DELETE FROM dbo.tbl_Guests WHERE guest_id = @GuestId;";

                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@GuestId", SqlDbType.Int).Value = guestId;

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows <= 0)
                {
                    errorMessage = "No guest row was deleted.";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}