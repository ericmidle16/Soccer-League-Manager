using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public interface IUserManager
    {
        public List<User> GetAllUsers();
        public string HashSHA256(string password);
        public bool AuthenticateUser(string email, string password);
        public User RetrieveUserByEmail(string email);
        public List<String> GetRolesForUser(int userId);
        public UserVM LoginUser(string email, string password);
    }
}
