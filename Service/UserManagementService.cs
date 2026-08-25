using ToDoApp.Core.Model;
using ToDoApp.Core.Interface;
using ToDoApp.Repository;

namespace ToDoApp.Service
{
    public class UserManagementService : IUserManagementService
    {
        private readonly IUserRepository _userRepository;
        public UserManagementService(IUserRepository userRepository)
        {
            this._userRepository = userRepository;
        }

        public void AddNewUser(string username, string email, string password)
        {
            UserInfo newUser = new UserInfo(Guid.NewGuid(), username, email, password);
            _userRepository.AddNewUser(newUser);
        }

        public UserInfo? Login(string name, string password)
        {
            UserInfo? newUser = this._userRepository.GetUserByName(name);
            if (newUser == null)
            {
                return null;
            }

            if (newUser.Password == password)
            {
                return newUser;
            }

            return null;

        }
    }
}
