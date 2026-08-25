using ToDoApp.Core.Interface;
using ToDoApp.Core.Model;

namespace ToDoApp.Repository
{
    public class UserRepository : IUserRepository
    {
        private string _fileRepositoryName = "Users.csv";
        private List<UserInfo> _userList = new();
        public UserRepository()
        {
            this._userList = ReadTaskRecordFromFile();
        }
        public void AddNewUser(UserInfo newUser)
        {
            _userList.Add(newUser);
            AppendTaskRecordInFile(newUser);
            _userList = ReadTaskRecordFromFile();
        }

        public UserInfo? GetUserByName(string name)
        {
            return this._userList.Find(user => user.Name == name);
        }


        public List<UserInfo> GetAllUser()
        {   
            return this.ReadTaskRecordFromFile();
        }

        private void AppendTaskRecordInFile(UserInfo newUser)
        {
            string recordLine = $"{newUser.UserId},{newUser.Name},{newUser.Email},{newUser.Password}\n";
            File.AppendAllText(this._fileRepositoryName, recordLine);
        }

        private List<UserInfo> ReadTaskRecordFromFile()
        {
            List<UserInfo> taskList = new List<UserInfo>();
            if (!File.Exists(this._fileRepositoryName))
            {
                return taskList;
            }

            string[] lines = File.ReadAllLines(this._fileRepositoryName);
            string[] context;
            if (lines.Count() <= 0)
            {
                return taskList;
            }
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                context = line.Split(",");

                Guid.TryParse(context[0], out Guid userId);
                string name = context[1];
                string email = context[2];
                string password = context[3];
                UserInfo user = new UserInfo(userId, name, email, password);
                taskList.Add(user);
            }

            return taskList;
        }
    }
}
