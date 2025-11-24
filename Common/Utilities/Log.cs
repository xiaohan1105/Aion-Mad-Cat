using Common.Config;
using System;
using System.IO;

namespace Common.Utilities
{
    public class Log
    {
        static StreamWriter writer;

        public static void Initialize(string filename)
        {
            try
            {
                if (!Directory.Exists(@".\Log"))
                {
                    Directory.CreateDirectory(@".\Log");
                }
                writer = new StreamWriter(Path.Combine(@".\Log", filename), true);
            }
            catch (Exception e)
            {
                Console.WriteLine("Cannot initialize the Log!");
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
            }
        }

        static void AppendLog(string message)
        {
            if (writer == null) return;
            string result = DateTime.Now.ToString() + " " + message;
            lock (writer)
            {
                writer.WriteLine(result);
                writer.Flush();
            }
        }

        static object console_mutex = new object();

        static void OutputColor(string message, ConsoleColor clr, int cursorLeft = -1, int cursorTop = -1)
        {
            lock (console_mutex)
            {
                ConsoleColor old = Console.ForegroundColor;
                Console.ForegroundColor = clr;
                int oldCL = Console.CursorLeft;
                int oldCT = Console.CursorTop;
                if (cursorLeft != -1)
                    Console.CursorLeft = cursorLeft;
                if (cursorTop != -1)
                    Console.CursorTop = cursorTop;
                Console.WriteLine(DateTime.Now.ToString() + " " + message);
                Console.ForegroundColor = old;
                if (cursorLeft != -1)
                    Console.CursorLeft = oldCL;
                if (cursorTop != -1)
                    Console.CursorTop = oldCT;
            }
        }
        public static void Info(string message, int posX = -1, int posY = -1)
        {
            string result = "[INFO] " + message;
            AppendLog(result);
            OutputColor(result, ConsoleColor.Green, posY, posX);
        }

        public static void Hack(string message)
        {
            string result = "[HACK] " + message;
            AppendLog(result);
            OutputColor(result, ConsoleColor.Blue);
        }

        public static void Error(string message)
        {
            Error(null, message);
        }
        public static void Error(Exception e, string message = "")
        {
            Error(message, e);
        }
        public static void Error(string message, Exception e)
        {
            string result = "[ERROR] " + message;
            if (e != null)
                result += "\n" + e.Message + "\n" + e.StackTrace;
            AppendLog(result);
            OutputColor(result, ConsoleColor.Red);
        }

        public static void Warn(string message)
        {
            Warn(message, null);
        }

        public static void Warn(string message, Exception e)
        {
            string result = "[WARN] " + message;
            if (e != null)
                result += "\n" + e.Message + "\n" + e.StackTrace;
            AppendLog(result);
            OutputColor(result, ConsoleColor.Yellow);
        }

        public static void Debug(string message)
        {
            if (DebugConfig.Instance.Enabled)
            {
                string result = "[DEBUG] " + message;
                AppendLog(result);
                OutputColor(result, ConsoleColor.White);
            }
        }
        public static void Ai(string message)
        {
            if (DebugConfig.Instance.Enabled)
            {
                string result = "[AI] " + message;
                AppendLog(result);
                OutputColor(result, ConsoleColor.Cyan);
            }
        }

        public static void Chat(string message)
        {
            string result = "[CHAT] " + message;
            AppendLog(result);
            OutputColor(result, ConsoleColor.Cyan);
        }
    }
}
