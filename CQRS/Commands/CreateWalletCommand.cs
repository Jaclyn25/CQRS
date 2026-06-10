using CQRS.Models;
using MediatR;

namespace CQRS.Commands
{
    public class CreateWalletCommand : IRequest<WalletModel>
    {
        public int UserId { get; set; }
        public string Currency { get; set; }

        public CreateWalletCommand(int userId, string currency)
        {
            UserId = userId;
            Currency = currency;
        }
    }
}
