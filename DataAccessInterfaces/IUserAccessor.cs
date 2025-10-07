/// <summary>
/// Creator: Eric Idle
/// Created: 2025/04/16
/// 
/// The interface for User Accessors
/// 
/// </summary>
///
/// <remarks>
/// Updater Name
/// Updated: yyyy/mm/dd
/// </remarks>
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInterfaces
{
    public interface IUserAccessor
    {
        List<User> SelectAllUsers();
        int SelectUserCountByEmailAndPasswordHash(string email, string passwordHash);
        List<string> SelectRolesByUserID(int userID);
        UserVM SelectUserByEmail(string email);

    }
}
