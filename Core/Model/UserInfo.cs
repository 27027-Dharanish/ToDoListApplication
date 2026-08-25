using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoApp.Core.Model
{
    public class UserInfo
    {
        public UserInfo (Guid userId, string username,string email, string password)
        {
            UserId = userId;
            Name = username;
            Email = email;
            Password = password;
        }

        public Guid UserId { get; set; }
        public string Name { get; set; }    

        public string? Email { get; set; }

        public string? Password { get; set; }
    }
}
