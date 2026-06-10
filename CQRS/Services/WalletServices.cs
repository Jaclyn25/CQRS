using CQRS.Interfaces;
using CQRS.Models;

namespace CQRS.Services
{
    public class WalletServices : IWalletServices
    {
        private static List<WalletModel> _wallets = new List<WalletModel>()
        {
            new WalletModel() { Id = 1, UserId = 1, Balance = 1000m, Currency = "USD" },
            new WalletModel() { Id = 2, UserId = 2, Balance = 500m, Currency = "USD" }
        };
        private static List<TransactionModel> _transactions = new List<TransactionModel>();
        private static int _nextWalletId = 3;
        private static int _nextTransactionId = 1;

        public WalletModel CreateWallet(int userId, string currency)
        {
            var wallet = new WalletModel
            {
                Id = _nextWalletId++,
                UserId = userId,
                Balance = 0m,
                Currency = currency
            };
            _wallets.Add(wallet);
            return wallet;
        }

        public WalletModel Deposit(int walletId, decimal amount)
        {
            var wallet = _wallets.FirstOrDefault(w => w.Id == walletId);
            if (wallet != null && amount > 0)
            {
                wallet.Balance += amount;
                _transactions.Add(new TransactionModel { Id = _nextTransactionId++, WalletId = walletId, Type = "Deposit", Amount = amount, Date = DateTime.UtcNow });
            }
            return wallet!;
        }

        public WalletModel GetWallet(int walletId)
        {
            return _wallets.FirstOrDefault(w => w.Id == walletId)!;
        }

        public WalletModel Withdraw(int walletId, decimal amount)
        {
            var wallet = _wallets.FirstOrDefault(w => w.Id == walletId);
            if (wallet != null && amount > 0 && wallet.Balance >= amount)
            {
                wallet.Balance -= amount;
                _transactions.Add(new TransactionModel { Id = _nextTransactionId++, WalletId = walletId, Type = "Withdraw", Amount = amount, Date = DateTime.UtcNow });
            }
            return wallet!;
        }

        public bool Transfer(int fromWalletId, int toWalletId, decimal amount)
        {
            var fromWallet = _wallets.FirstOrDefault(w => w.Id == fromWalletId);
            var toWallet = _wallets.FirstOrDefault(w => w.Id == toWalletId);

            if (fromWallet != null && toWallet != null && amount > 0 && fromWallet.Balance >= amount)
            {
                fromWallet.Balance -= amount;
                toWallet.Balance += amount;

                _transactions.Add(new TransactionModel { Id = _nextTransactionId++, WalletId = fromWalletId, Type = "TransferOut", Amount = amount, Date = DateTime.UtcNow });
                _transactions.Add(new TransactionModel { Id = _nextTransactionId++, WalletId = toWalletId, Type = "TransferIn", Amount = amount, Date = DateTime.UtcNow });
                return true;
            }
            return false;
        }

        public List<TransactionModel> GetTransactions(int walletId)
        {
            return _transactions.Where(t => t.WalletId == walletId).OrderByDescending(t => t.Date).ToList();
        }
    }
}
