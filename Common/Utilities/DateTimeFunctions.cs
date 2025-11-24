using System;

namespace Common.Utilities
{
    public static class DateTimeFunctions
    {
        public static long ToUnixMill(this DateTime dateTime) => Utility.TimeToUnixMillisec(dateTime);
        public static int ToUnixSec(this DateTime dateTime) => Utility.TimeToUnixSec(dateTime);
    }
}
