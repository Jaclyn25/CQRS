namespace CQRS.Interfaces
{
    public interface IUserServices
    {
        public UserModel Add(UserModel user);
        public UserModel Update(UserModel user);
        public void Delete(int id);
        public UserModel GetById(int id);
        public List<UserModel> GetAll();
    }

}
