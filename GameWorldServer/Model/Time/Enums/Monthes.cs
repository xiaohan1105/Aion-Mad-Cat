namespace GameWorldServer.Model.Time.Enums
{
    public enum Monthes
    {
        January,
        February,
        March,
        April,
        May,
        June,
        July,
        August,
        September,
        October,
        November,
        December
    }
    public static class MontherFunctions
    {
        public static int GetDays(this Monthes monthes)
        {
            switch (monthes)
            {
                case Monthes.January:
                case Monthes.March:
                case Monthes.May:
                case Monthes.July:
                case Monthes.August:
                case Monthes.October:
                case Monthes.December:
                    return 31;
                case Monthes.February:
                    return 28;
                case Monthes.April:
                case Monthes.June:
                case Monthes.September:
                case Monthes.November:
                    return 30;
            }
            return 0;
        }
    }
}
