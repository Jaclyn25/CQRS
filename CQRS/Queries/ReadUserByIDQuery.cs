namespace CQRS.Queries
{
    public class ReadUserByIDQuery:IRequest<UserModel>
    {
        public int id { get; set; }
        public ReadUserByIDQuery(int id)
        {
                this.id = id;
        }
    }
}
