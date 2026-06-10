

namespace CQRS.Handlers.CommandsHandler
{
    public class AddUSerCommandHandler : IRequestHandler<AddUSerCommand, UserModel>
    {
        private readonly IUserServices _userServices;
        public AddUSerCommandHandler(IUserServices userServices)
        {
            _userServices = userServices;
        }
        public async Task<UserModel> Handle(AddUSerCommand request, CancellationToken cancellationToken)
        {
            var oModel = new UserModel
            {
                id = request.id,
                name = request.name,
                email = request.email
            };
            return await Task.FromResult(_userServices.Add(oModel));
        }
    }
}
