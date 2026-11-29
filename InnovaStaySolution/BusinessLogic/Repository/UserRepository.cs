using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Model;

namespace BusinessLogic.Repository
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository()
            : this("Server=(localdb)\\MSSQLLocalDB;Database=InnovaStayDB;Trusted_Connection=True;TrustServerCertificate=True;")
        {
        }

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public AuthResult Authenticate(string username, string password)
        {
            var result = new AuthResult();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("spAuthenticateUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@PasswordHash", password);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            result.UserID = HasColumn(reader, "UserID") && reader["UserID"] != DBNull.Value
                                ? Convert.ToInt32(reader["UserID"])
                                : (HasColumn(reader, "Id") && reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0);

                            result.FullName = HasColumn(reader, "FullName") && reader["FullName"] != DBNull.Value
                                ? reader["FullName"].ToString()!
                                : username;

                            result.Status = HasColumn(reader, "AuthStatus") && reader["AuthStatus"] != DBNull.Value
                                ? reader["AuthStatus"].ToString()!
                                : "INVALID";

                            result.Role = HasColumn(reader, "Role") && reader["Role"] != DBNull.Value
                                ? reader["Role"].ToString()!
                                : string.Empty;

                            result.AttemptsLeft = HasColumn(reader, "AttemptsLeft") && reader["AttemptsLeft"] != DBNull.Value
                                ? Convert.ToInt32(reader["AttemptsLeft"])
                                : 0;
                        }
                    }
                }
            }

            return result;
        }

        public List<UserModel> GetAllUsersWithProfiles()
        {
            var users = new List<UserModel>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("spGetAllUsersWithProfiles", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bool isLocked = false;
                            if (HasColumn(reader, "IsLocked") && reader["IsLocked"] != DBNull.Value)
                            {
                                isLocked = Convert.ToBoolean(reader["IsLocked"]);
                            }
                            else if (HasColumn(reader, "Status") && reader["Status"] != DBNull.Value)
                            {
                                isLocked = string.Equals(reader["Status"].ToString(), "Locked", StringComparison.OrdinalIgnoreCase);
                            }

                            users.Add(new UserModel
                            {
                                UserID = HasColumn(reader, "UserID") && reader["UserID"] != DBNull.Value
                                    ? Convert.ToInt32(reader["UserID"])
                                    : (HasColumn(reader, "Id") && reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0),
                                Username = HasColumn(reader, "Username") && reader["Username"] != DBNull.Value
                                    ? reader["Username"].ToString()!
                                    : string.Empty,
                                FullName = HasColumn(reader, "FullName") && reader["FullName"] != DBNull.Value
                                    ? reader["FullName"].ToString()!
                                    : string.Empty,
                                Role = HasColumn(reader, "Role") && reader["Role"] != DBNull.Value
                                    ? reader["Role"].ToString()!
                                    : string.Empty,
                                IsLocked = isLocked
                            });
                        }
                    }
                }
            }

            return users;
        }

        public (bool IsSuccess, string ErrorMessage) AddUser(UserModel user, string password)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("spAddUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", user.Username ?? string.Empty);
                    cmd.Parameters.AddWithValue("@PasswordHash", password);
                    cmd.Parameters.AddWithValue("@FullName", user.FullName ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Role", user.Role ?? string.Empty);
                    cmd.Parameters.AddWithValue("@IsLocked", user.IsLocked);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool IsSuccess, string ErrorMessage) UpdateUser(UserModel user, string? newPassword)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("spUpdateUserWithProfile", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", user.UserID);
                    cmd.Parameters.AddWithValue("@Username", user.Username ?? string.Empty);
                    cmd.Parameters.AddWithValue("@FullName", user.FullName ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Role", user.Role ?? string.Empty);
                    cmd.Parameters.AddWithValue("@IsLocked", user.IsLocked);
                    cmd.Parameters.AddWithValue("@PasswordHash", (object?)newPassword ?? DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool IsSuccess, string ErrorMessage) DeleteUser(int userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("spDeleteUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        private static bool HasColumn(SqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (string.Equals(reader.GetName(i), columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}