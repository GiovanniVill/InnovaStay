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

        private static void EnsureGuestIdColumns(SqlConnection conn)
        {
            using var alterCmd = new SqlCommand(@"
                IF COL_LENGTH('dbo.tbl_Guests', 'id_type') IS NULL
                    ALTER TABLE dbo.tbl_Guests ADD [id_type] NVARCHAR(80) NULL;
                IF COL_LENGTH('dbo.tbl_Guests', 'id_number') IS NULL
                    ALTER TABLE dbo.tbl_Guests ADD [id_number] NVARCHAR(100) NULL;", conn);
            alterCmd.ExecuteNonQuery();
        }

        private static void SaveGuestIdFields(SqlConnection conn, int guestId, string? idType, string? idNumber)
        {
            if (guestId <= 0) return;

            EnsureGuestIdColumns(conn);

            using var cmd = new SqlCommand(@"
                UPDATE dbo.tbl_Guests
                SET [id_type] = CASE WHEN @IdType IS NOT NULL AND LTRIM(RTRIM(@IdType)) <> '' THEN @IdType ELSE [id_type] END,
                    [id_number] = CASE WHEN @IdNumber IS NOT NULL AND LTRIM(RTRIM(@IdNumber)) <> '' THEN @IdNumber ELSE [id_number] END,
                    [updated_at] = GETDATE()
                WHERE [guest_id] = @GuestId;", conn);

            cmd.Parameters.Add("@IdType", SqlDbType.NVarChar, 80).Value =
                string.IsNullOrWhiteSpace(idType) ? (object)DBNull.Value : idType.Trim();
            cmd.Parameters.Add("@IdNumber", SqlDbType.NVarChar, 100).Value =
                string.IsNullOrWhiteSpace(idNumber) ? (object)DBNull.Value : idNumber.Trim();
            cmd.Parameters.Add("@GuestId", SqlDbType.Int).Value = guestId;
            cmd.ExecuteNonQuery();
        }

        public bool AddGuest(GuestModel guest, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                EnsureGuestIdColumns(conn);

                using var cmd = new SqlCommand("sp_Guest_CRUD", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "INSERT");
                cmd.Parameters.AddWithValue("@first_name", guest.FirstName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@middle_name", string.IsNullOrWhiteSpace(guest.MiddleName) ? (object)DBNull.Value : guest.MiddleName);
                cmd.Parameters.AddWithValue("@last_name", guest.LastName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@email", guest.Email ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@phone_number", guest.PhoneNumber ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@address", guest.Address ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@age", guest.Age > 0 ? guest.Age : (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@date_of_birth", guest.DateOfBirth.HasValue ? guest.DateOfBirth.Value.Date : (object)DBNull.Value);

                object result = cmd.ExecuteScalar();
                if (result != null && decimal.TryParse(result.ToString(), out decimal newId) && newId > 0)
                {
                    guest.GuestId = Convert.ToInt32(newId);
                    SaveGuestIdFields(conn, guest.GuestId, guest.IdType, guest.IdNumber);
                    return true;
                }

                errorMessage = "Failed to retrieve new guest ID.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public List<GuestModel> GetAllGuests()
        {
            var list = new List<GuestModel>();

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var cmd = new SqlCommand("sp_Guest_CRUD", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT_ALL");

            using var reader = cmd.ExecuteReader();
            var cols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < reader.FieldCount; i++)
                cols.Add(reader.GetName(i));

            while (reader.Read())
            {
                list.Add(new GuestModel
                {
                    GuestId = Convert.ToInt32(reader["guest_id"]),
                    FirstName = reader["first_name"].ToString() ?? string.Empty,
                    MiddleName = cols.Contains("middle_name") && reader["middle_name"] != DBNull.Value ? reader["middle_name"].ToString() ?? string.Empty : string.Empty,
                    LastName = reader["last_name"].ToString() ?? string.Empty,
                    Email = reader["email"] != DBNull.Value ? reader["email"].ToString() ?? string.Empty : string.Empty,
                    PhoneNumber = reader["phone_number"] != DBNull.Value ? reader["phone_number"].ToString() ?? string.Empty : string.Empty,
                    Address = reader["address"] != DBNull.Value ? reader["address"].ToString() ?? string.Empty : string.Empty,
                    Age = cols.Contains("age") && reader["age"] != DBNull.Value ? Convert.ToInt32(reader["age"]) : 0,
                    DateOfBirth = cols.Contains("date_of_birth") && reader["date_of_birth"] != DBNull.Value ? Convert.ToDateTime(reader["date_of_birth"]) : (DateTime?)null,
                    IdType = cols.Contains("id_type") && reader["id_type"] != DBNull.Value ? reader["id_type"].ToString() ?? string.Empty : string.Empty,
                    IdNumber = cols.Contains("id_number") && reader["id_number"] != DBNull.Value ? reader["id_number"].ToString() ?? string.Empty : string.Empty,
                    CreatedAt = reader["created_at"] != DBNull.Value ? Convert.ToDateTime(reader["created_at"]) : DateTime.MinValue,
                    UpdatedAt = reader["updated_at"] != DBNull.Value ? Convert.ToDateTime(reader["updated_at"]) : DateTime.MinValue
                });
            }

            reader.Close();

            // Also read id_type and id_number directly from dbo.tbl_Guests in case sp_Guest_CRUD SELECT_ALL doesn't include those columns
            try
            {
                var idMap = new Dictionary<int, (string IdType, string IdNumber)>();
                using var idCmd = new SqlCommand(
                    "SELECT [guest_id], [id_type], [id_number] FROM dbo.tbl_Guests;",
                    conn);
                using var idReader = idCmd.ExecuteReader();
                while (idReader.Read())
                {
                    int gid = Convert.ToInt32(idReader["guest_id"]);
                    string iType = idReader["id_type"] != DBNull.Value ? idReader["id_type"].ToString() ?? string.Empty : string.Empty;
                    string iNum = idReader["id_number"] != DBNull.Value ? idReader["id_number"].ToString() ?? string.Empty : string.Empty;
                    idMap[gid] = (iType, iNum);
                }

                foreach (var g in list)
                {
                    if (idMap.TryGetValue(g.GuestId, out var pair))
                    {
                        if (!string.IsNullOrWhiteSpace(pair.IdType)) g.IdType = pair.IdType;
                        if (!string.IsNullOrWhiteSpace(pair.IdNumber)) g.IdNumber = pair.IdNumber;
                    }
                }
            }
            catch
            {
                // Ignore if columns are not yet created
            }

            return list;
        }

        public bool UpdateGuest(GuestModel guest, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_Guest_CRUD", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "UPDATE");
                cmd.Parameters.AddWithValue("@guest_id", guest.GuestId);
                cmd.Parameters.AddWithValue("@first_name", guest.FirstName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@middle_name", string.IsNullOrWhiteSpace(guest.MiddleName) ? (object)DBNull.Value : guest.MiddleName);
                cmd.Parameters.AddWithValue("@last_name", guest.LastName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@email", guest.Email ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@phone_number", guest.PhoneNumber ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@address", guest.Address ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@age", guest.Age > 0 ? guest.Age : (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@date_of_birth", guest.DateOfBirth.HasValue ? guest.DateOfBirth.Value.Date : (object)DBNull.Value);

                cmd.ExecuteNonQuery();
                SaveGuestIdFields(conn, guest.GuestId, guest.IdType, guest.IdNumber);
                return true;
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
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("sp_Guest_CRUD", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "DELETE");
                cmd.Parameters.AddWithValue("@guest_id", guestId);

                conn.Open();
                cmd.ExecuteNonQuery();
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