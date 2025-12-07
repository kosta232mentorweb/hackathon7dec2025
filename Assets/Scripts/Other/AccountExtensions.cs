namespace Core
{
    public partial class Account
    {
        public static bool operator <(Account account, int other) => account?.Balance.Value < other;
        public static bool operator >(Account account, int other) => account?.Balance.Value > other;
        public static bool operator >=(Account account, int other) => account?.Balance.Value >= other;
        public static bool operator <=(Account account, int other) => account?.Balance.Value <= other;
    }
}