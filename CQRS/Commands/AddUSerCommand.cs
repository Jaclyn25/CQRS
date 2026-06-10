namespace CQRS.Commands
{
    public class AddUSerCommand :IRequest<UserModel>
    {
        public int id { get; set; }
        public string name { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public AddUSerCommand(int id, string name, string email)
        {
            this.id = id;
            this.name = name;
            this.email = email;
        }
    }
}
