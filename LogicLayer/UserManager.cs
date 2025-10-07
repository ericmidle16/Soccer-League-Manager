using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class UserManager : IUserManager
    {
        private IUserAccessor _userAccessor;

        public UserManager()
        {
            _userAccessor = new UserAccessor();
        }
        public UserManager(IUserAccessor userAccessor)
        {
            _userAccessor = userAccessor;
        }

        public List<User> GetAllUsers()
        {
            List<User> users = null;

            try
            {
                users = _userAccessor.SelectAllUsers();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Data no available", ex);
            }
            return users;
        }

        public bool AuthenticateUser(string email, string password)
        {
            bool result = false;

            password = HashSHA256(password);
            result = (1 == _userAccessor.SelectUserCountByEmailAndPasswordHash(email, password));

            return result;
        }

        public List<String> GetRolesForUser(int userID)
        {
            List<string> roles = null;

            try
            {
                roles = _userAccessor.SelectRolesByUserID(userID);

                if (roles.Count == 0)
                {
                    throw new Exception("No roles were retrieved from the database.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("No roles were found.", ex);
            }

            return roles;
        }

        public string HashSHA256(string password)
        {
            if (password == "" || password == null)
            {
                throw new ArgumentException("Missing Input.");
            }

            // begin with what you need to return
            string hashValue = null;

            // cryptographic algorithms run on bits and bytes, so make a byte array
            byte[] data;

            // create a hash provider object
            using (SHA256 sha256provider = SHA256.Create())
            {
                // hash the input
                data = sha256provider.ComputeHash(Encoding.UTF8.GetBytes(password));
            }

            // build a string from the result
            var s = new StringBuilder();

            // loop through the bytes to make a string of hex characters
            for (int i = 0; i < data.Length; i++)
            {
                s.Append(data[i].ToString("x2"));
            }

            // convert the result
            hashValue = s.ToString().ToLower();

            // return once on the last line of the method
            return hashValue;
        }

        public User RetrieveUserByEmail(string email)
        {
            User user = null;

            try
            {
                user = _userAccessor.SelectUserByEmail(email);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Login Failed", ex);
            }
            return user;
        }

        public UserVM LoginUser(string email, string password)
        {
            UserVM userVM = null;

            try
            {
                if (AuthenticateUser(email, password))
                {
                    userVM = (UserVM)RetrieveUserByEmail(email);
                    if (userVM != null)
                    {
                        userVM.Roles = GetRolesForUser(userVM.UserID);
                    }
                }
            }
            catch (Exception)
            {
                throw;  // exception would already be wrapped by logic functions
            }

            return userVM;
        }
    }
}
