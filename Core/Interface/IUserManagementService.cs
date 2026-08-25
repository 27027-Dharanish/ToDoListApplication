using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.Core.Model;

namespace ToDoApp.Core.Interface
{
    public interface IUserManagementService
    {
        public void AddNewUser(string username, string email, string password);
        public UserInfo? Login(string name, string password);
    }
}
