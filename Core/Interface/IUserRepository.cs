using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.Core.Model;

namespace ToDoApp.Core.Interface
{
    public interface IUserRepository
    {
        public void AddNewUser(UserInfo newUser);

        public UserInfo? GetUserByName(string name);

        public List<UserInfo> GetAllUser();

    }
}
