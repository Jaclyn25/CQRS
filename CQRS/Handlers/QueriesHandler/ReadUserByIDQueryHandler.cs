
namespace CQRS.Handlers.QueriesHandler
{
    public class ReadUserByIDQueryHandler : IRequestHandler<ReadUserByIDQuery, UserModel>
    {
        private readonly IUserServices _userServices;
        public ReadUserByIDQueryHandler(IUserServices userServices)
        {
            _userServices = userServices;
        }
        public async Task<UserModel> Handle(ReadUserByIDQuery request, CancellationToken cancellationToken)
        {
            return await Task.FromResult(_userServices.GetById(request.id));
        }
    }
}
