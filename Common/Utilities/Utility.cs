using System;
using System.Collections.Generic;
using System.IO;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace Common.Utilities
{
    public class Utility
    {
        private static DateTime sm_unixTime = new DateTime(1970, 1, 1);
        public static SHA1 SHA;

        public static Random Random = new Random();
        private static string[] _dateTimeFormats = new string[] {
            @"yyyy-MM-dd\THHmm", // 2010-12-31T2359
        };
        public static string EncodePassword(string username, string password)
        {
            if (SHA == null) SHA = new SHA1Managed();
            return ToHexString(SHA.ComputeHash(Encoding.UTF8.GetBytes(username.ToUpper() + ":" + password)), false);
        }

        public static string ToHexString(MemoryStream stream, bool withSpaces)
        {
            string result = "";
            long position = stream.Position;
            while (stream.Position < stream.Length)
            {
                int b = stream.ReadByte();
                result += string.Format("{0:X2}", b);
                if (withSpaces) result += " ";
            }
            stream.Position = position;
            return result;
        }

        public static string ToHexString(byte[] data, bool withSpaces)
        {
            string result = "";
            foreach (byte b in data)
            {
                result += string.Format("{0:X2}", b);
                if (withSpaces) result += " ";
            }
            return result;
        }

        public static byte[] IPAddressToByteArray(string address)
        {
            byte[] result = new byte[4];
            try
            {
                string[] data = address.Split('.');
                for (int i = 0; i < 4; i++)
                {
                    result[i] = byte.Parse(data[i]);
                }
            }
            catch (Exception e)
            {
                Log.Error("Malformed IP Address '" + address + "'", e);
            }
            return result;
        }

        public static string IntToIPAddress(int address)
        {
            return $"{(address & 0xFF)}.{((address >> 8) & 0xFF)}.{((address >> 16) & 0xFF)}.{(address >> 24)}";
        }

        public static int TimeToUnixSec(DateTime time)
        {
            return (int)(time - sm_unixTime).TotalSeconds;
        }
        public static long TimeToUnixMillisec(DateTime time)
        {
            return (long)(time - sm_unixTime).TotalMilliseconds;
        }

        public static int CurrentUnixSec => (int)DateTimeOffset.Now.ToUnixTimeSeconds();
        public static long CurrentUnixMillisec => DateTimeOffset.Now.ToUnixTimeMilliseconds();
        public static bool ProbabilityInterval(int minInter, int maxInter, int maxValue = 100)
        {
            int random = Random.Next(maxValue);
            return random >= minInter && random <= maxInter;
        }
        public static bool Probability(int value, int max = 100, int min = 0)
        {
            int random = Random.Next(min, max);
            return random <= value;
        }
        public static int GetRandom(int max, int min = 0) => Random.Next(min, max);
        public static string ConvertCharacterName(string name)
        {
            if(name != null && name.Length > 0)
                return name[0].ToString().ToUpper() + name.Substring(1).ToLower().Trim();
            return name;
        }
        public static string[] DateTimeFormats
        {
            get { return _dateTimeFormats; }
            set { _dateTimeFormats = value; }
        }
        public static string Normalize(string str)
        {
            if (str == null)
                return null;
            return str.ToLower().Trim().Replace("\0", "");
        }
    }
}
