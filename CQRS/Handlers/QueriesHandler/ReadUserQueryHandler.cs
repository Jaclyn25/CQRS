namespace CQRS.Handlers.QueriesHandler
{
    public class ReadUserQueryHandler : IRequestHandler<ReadUserQuery, List<UserModel>>
    {
        private readonly IUserServices _userServices;
        public ReadUserQueryHandler(IUserServices userServices)
        {
            _userServices = userServices;
        }
        public async Task<List<UserModel>> Handle(ReadUserQuery request, CancellationToken cancellationToken)
        {
            return await Task.FromResult(_userServices.GetAll());
        }
    }
}
