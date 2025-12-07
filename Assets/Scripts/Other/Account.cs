using System.Collections.Generic;
using CustomPlugins.Package.Extensions;
using Cysharp.Threading.Tasks;
using UnityEngine.Scripting;

namespace Core
{
    [Preserve]
    public abstract partial class Account
    {
        public NotifiedProperty<long> Balance { get; private set; }
        public string Key { get; }
        
        protected Account(string key)
        {
            Key = key;
        }

        public UniTask Initialize()
        {
            Balance = new NotifiedProperty<long> { Value = 0 };
            return ResolveDefaultValue();
        }

        public UniTask Add(long amount, KeyValuePair<string, object> metaData)
        {
            Balance.Value += amount;
            return UniTask.CompletedTask;
        }

        public UniTask Sub(long amount, KeyValuePair<string, object> metaData) =>
            Add(amount * -1, metaData);

        public UniTask Set(long amount, KeyValuePair<string, object> metaData) =>
            Add(amount - Balance.Value, metaData);

        public void Update(long updated, long previous)
        {
            var currentValue = Balance.Value;
            Balance.Value = updated;
        }

        protected abstract UniTask ResolveDefaultValue();
    }
}