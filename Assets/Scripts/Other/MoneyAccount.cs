using Cysharp.Threading.Tasks;

namespace Core
{
    public class MoneyAccount : Account
    {
        public MoneyAccount(string key) : base(key)
        {
        }

        protected override UniTask ResolveDefaultValue()
        {
            Balance.Value = 0;
            return UniTask.CompletedTask;
        }
    }
}