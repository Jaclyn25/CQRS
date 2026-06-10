using CQRS.Models;

namespace CQRS.Interfaces
{
    public interface IWalletServices
    {
        WalletModel CreateWallet(int userId, string currency);
        WalletModel Deposit(int walletId, decimal amount);
        WalletModel Withdraw(int walletId, decimal amount);
        WalletModel GetWallet(int walletId);
        bool Transfer(int fromWalletId, int toWalletId, decimal amount);
        List<TransactionModel> GetTransactions(int walletId);
    }
}
