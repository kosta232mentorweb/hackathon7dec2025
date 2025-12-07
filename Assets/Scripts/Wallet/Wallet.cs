using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Core
{
    public class Wallet
    {
        public Account Money => _accounts[WalletName.Money];

        private readonly Dictionary<string, Account> _accounts;

        public Wallet(DiContainer container)
        {
            _accounts = new Dictionary<string, Account>
            {
                [WalletName.Money] = container.Instantiate<MoneyAccount>(new object[] { WalletName.Money }),
            };
        }

        public UniTask Initialize()
        {
            return UniTask.WhenAll(
                Money.Initialize());
        }
    }
}