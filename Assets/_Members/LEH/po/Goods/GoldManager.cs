namespace _Members.LEH.po.Goods
{
        public static class GoldManager
        {
                public static int Gold { get; private set; }

                public static void AddGold(int amount)
                {
                        Gold += amount;
                }

                public static bool CanSpendGold(int amount)
                {
                        return Gold >= amount;
                }

                public static void SpendGold(int amount)
                {
                        Gold -= amount;
                }
        }
}