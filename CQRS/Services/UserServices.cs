namespace CQRS.Services
{
    public class UserServices : IUserServices
    {
        private static List<UserModel> _users = new List<UserModel>()
        {
            new UserModel() { id = 1, name = "John Doe", email = "jacqueline@gmail.com"},
            new UserModel() { id = 2, name = "Jacqueline", email = "jacqueline22@gmail.com"},
        };

        public UserModel Add(UserModel user) { 
            _users.Add(user);
            return user;
        }

        public void Delete(int id) => _users.RemoveAll(x => x.id == id);

        public List<UserModel> GetAll() => _users;

        public UserModel GetById(int id) => _users.FirstOrDefault(x => x.id == id)!;

        // التعديل هنا: خليناها ترجع UserModel
        public UserModel Update(UserModel user)
        {
            var existingUser = _users.FirstOrDefault(x => x.id == user.id);
            if (existingUser != null)
            {
                existingUser.name = user.name;
                existingUser.email = user.email;
            }
            return existingUser!;
        }
    }
}