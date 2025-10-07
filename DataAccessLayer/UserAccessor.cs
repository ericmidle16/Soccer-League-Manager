using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class UserAccessor : IUserAccessor
    {
        public List<string> SelectRolesByUserID(int userID)
        {
            List<string> roles = new List<string>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_roles_by_userid", conn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", SqlDbType.Int);
            cmd.Parameters["@UserID"].Value = userID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    roles.Add(reader.GetString(1));
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return roles;
        }

        public List<User> SelectAllUsers()
        {
            List<User> users = new List<User>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_users", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    User u = new User();
                    u.UserID = r.GetInt32(0);
                    u.GivenName = r.GetString(1);
                    u.FamilyName = r.GetString(2);
                    u.DOB = r.GetDateTime(3);
                    u.Email = r.GetString(4);
                    u.PasswordHash = r.GetString(5);
                    u.Active = r.GetBoolean(5);

                    users.Add(u);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return users;
        }

        public UserVM SelectUserByEmail(string email)
        {
            UserVM user = null;

            var conn = DBConnection.GetConnection();

            var cmd = new SqlCommand("sp_select_user_by_email", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 250);

            cmd.Parameters["@Email"].Value = email;

            try
            {
                conn.Open();

                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    user = new UserVM()
                    {
                        UserID = reader.GetInt32(0),
                        GivenName = reader.GetString(1),
                        FamilyName = reader.GetString(2),
                        DOB = reader.GetDateTime(3),
                        Email = reader.GetString(4),
                        PasswordHash = reader.GetString(5),
                        Active = reader.GetBoolean(6)
                    };
                }
                else
                {
                    throw new ArgumentException("Employee record not found.");
                }
            }
            catch (Exception)
            {
                throw;
            }
            return user;
        }

        public int SelectUserCountByEmailAndPasswordHash(string email, string passwordHash)
        {
            int count = 0;
            
            var conn = DBConnection.GetConnection();

           
            var cmd = new SqlCommand("sp_authenticate_user", conn);

            
            cmd.CommandType = CommandType.StoredProcedure;

            
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 250);
            cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 100);

            
            cmd.Parameters["@Email"].Value = email;
            cmd.Parameters["@PasswordHash"].Value = passwordHash;

           
            try
            {
                
                conn.Open();
                var result = cmd.ExecuteScalar();
                count = Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return count;
        }
    }
}
