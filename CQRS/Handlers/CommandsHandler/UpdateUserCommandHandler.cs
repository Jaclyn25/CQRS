using CQRS.Commands;
using CQRS.Interfaces;
using CQRS.Models;
using MediatR;

namespace CQRS.Handlers.CommandsHandler
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserModel>
    {
        private readonly IUserServices _userServices;
        public UpdateUserCommandHandler(IUserServices userServices)
        {
            _userServices = userServices;
        }
        public async Task<UserModel> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            // 1. تنفيذ التعديل
            var updatedUser = _userServices.Update(request.UserModel);

            // 2. إرجاع النتيجة مباشرة
            return await Task.FromResult(updatedUser);
        }
    }
}
