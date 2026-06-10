using CQRS.Models;
using MediatR;

namespace CQRS.Commands
{
    public class UpdateUserCommand : IRequest<UserModel>
    {
        public UserModel UserModel { get; set; }
        public UpdateUserCommand(UserModel user)
        {
            UserModel = user;
        }
    }
}
