using Common.Utilities;
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Threading;
using System.Linq;

namespace Common.Tasks
{
    public class ClientManager
    {
        static AutoResetEvent waitressQueue = new AutoResetEvent(true);

        static bool noCheckDeadLock = false;

        private static bool enteredcriarea = false;
        private static HashSet<Thread> blockedThread = new HashSet<Thread>();
        internal static Dictionary<string, Thread> Threads = new Dictionary<string, Thread>();
        private static Thread currentBlocker;
        private static DateTime timestamp;

        public static bool Blocked
        {
            get
            {
                return (blockedThread.Contains(Thread.CurrentThread));
            }
        }

        public static void AddThread(Thread thread)
        {
            AddThread(thread.Name, thread);
        }

        public static void AddThread(string name, Thread thread)
        {
            if (!Threads.ContainsKey(name))
            {
                lock (Threads)
                {
                    try
                    {
                        Threads.Add(name, thread);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex);
                        Log.Debug("Threads count:" + Threads.Count);
                    }
                }
            }
        }

        public static void RemoveThread(string name)
        {
            if (Threads.ContainsKey(name))
            {
                lock (Threads)
                {
                    Threads.Remove(name);
                }
            }
        }

        public static Thread GetThread(string name)
        {
            if (Threads.ContainsKey(name))
            {
                lock (Threads)
                {
                    return Threads[name];
                }
            }
            else
                return null;
        }

        internal void checkCriticalArea()
        {
            while (true)
            {
                if (enteredcriarea)
                {
                    TimeSpan span = DateTime.Now - timestamp;
                    if (span.TotalSeconds > 10 && !noCheckDeadLock && !Debugger.IsAttached)
                    {
                        Log.Error("Deadlock detected");
                        Log.Error("Automatically unlocking....");
                        StackTrace running;
                        try
                        {
                            if (currentBlocker != null)
                            {
                                Log.Error("Call Stack of current blocking Thread:");
                                Log.Error("Thread name:" + getThreadName(currentBlocker));
                                if (currentBlocker.ThreadState != System.Threading.ThreadState.Running)
                                    Log.Warn("Unexpected thread state:" + currentBlocker.ThreadState.ToString());
                                //currentBlocker.Suspend();
                                //running = new StackTrace(currentBlocker, true);
                                //currentBlocker.Resume();
                                //foreach (StackFrame i in running.GetFrames())
                                //{
                                //    Log.Error("at " + i.GetMethod().ReflectedType.FullName + "." + i.GetMethod().Name + " " + i.GetFileName() + ":" + i.GetFileLineNumber());
                                //}
                            }
                        }
                        catch (Exception ex) { Log.Error(ex); }
                        Console.WriteLine();
                        Log.Error("Call Stack of all blocking Threads:");
                        Thread[] list = blockedThread.ToArray();
                        foreach (Thread j in list)
                        {
                            try
                            {
                                Log.Error("Thread name:" + getThreadName(j));
                                if (j.ThreadState != System.Threading.ThreadState.Running)
                                    Log.Warn("Unexpected thread state:" + j.ThreadState.ToString());
                                //j.Suspend();
                                //running = new StackTrace(j, true);
                                //j.Resume();
                                //foreach (StackFrame i in running.GetFrames())
                                //{
                                //    Log.Error("at " + i.GetMethod().ReflectedType.FullName + "." + i.GetMethod().Name + " " + i.GetFileName() + ":" + i.GetFileLineNumber());
                                //}
                            }
                            catch (Exception ex) { Log.Error(ex); }
                            Console.WriteLine();
                        }
                        Console.WriteLine();
                        Log.Error("Call Stack of all Threads:");
                        string[] keys = new string[Threads.Keys.Count];
                        Threads.Keys.CopyTo(keys, 0);
                        foreach (string k in keys)
                        {
                            try
                            {
                                Thread j = GetThread(k);
                                Log.Error("Thread name:" + k);
                                if (j.ThreadState != System.Threading.ThreadState.Running)
                                    Log.Warn("Unexpected thread state:" + j.ThreadState.ToString());
                                //j.Suspend();
                                //running = new StackTrace(j, true);
                                //j.Resume();
                                //foreach (StackFrame i in running.GetFrames())
                                //{
                                //    Log.Error("at " + i.GetMethod().ReflectedType.FullName + "." + i.GetMethod().Name + " " + i.GetFileName() + ":" + i.GetFileLineNumber());
                                //}
                            }
                            catch (Exception ex) { Log.Error(ex); }
                            Console.WriteLine();
                        }
                        LeaveCriticalArea(currentBlocker);
                    }
                }
                Thread.Sleep(10000);
            }
        }

        static string getThreadName(Thread thread)
        {
            foreach (string i in Threads.Keys)
            {
                if (thread == Threads[i])
                    return i;
            }
            return "";
        }

        public static void PrintAllThreads()
        {
            Log.Warn("Call Stack of all blocking Threads:");
            Thread[] list = blockedThread.ToArray();
            foreach (Thread j in list)
            {
                try
                {
                    Log.Warn("Thread name:" + getThreadName(j));
                    //j.Suspend();
                    //StackTrace running = new StackTrace(j, true);
                    //j.Resume();
                    //foreach (StackFrame i in running.GetFrames())
                    //{
                    //    Log.Warn("at " + i.GetMethod().ReflectedType.FullName + "." + i.GetMethod().Name + " " + i.GetFileName() + ":" + i.GetFileLineNumber());
                    //}
                }
                catch { }
                Console.WriteLine();
            }
            Log.Warn("Call Stack of all Threads:");
            string[] keys = new string[Threads.Keys.Count];
            Threads.Keys.CopyTo(keys, 0);
            foreach (string k in keys)
            {
                try
                {
                    Thread j = GetThread(k);
                    //j.Suspend();
                    //StackTrace running = new StackTrace(j, true);
                    //j.Resume();
                    //Log.Warn("Thread name:" + k);
                    //foreach (StackFrame i in running.GetFrames())
                    //{
                    //    Log.Warn("at " + i.GetMethod().ReflectedType.FullName + "." + i.GetMethod().Name + " " + i.GetFileName() + ":" + i.GetFileLineNumber());
                    //}
                }
                catch
                {

                }
                Console.WriteLine();
            }
        }

        public static void EnterCriticalArea()
        {
            if (blockedThread.Contains(Thread.CurrentThread))
            {
                Log.Debug("Current thread is already blocked, skip blocking to avoid deadlock!");
            }
            else
            {
                waitressQueue.WaitOne();
                timestamp = DateTime.Now;
                enteredcriarea = true;
                blockedThread.Add(Thread.CurrentThread);
                currentBlocker = Thread.CurrentThread;
            }
        }

        public static void LeaveCriticalArea()
        {
            LeaveCriticalArea(Thread.CurrentThread);
        }

        public static void LeaveCriticalArea(Thread blocker)
        {
            if (blockedThread.Contains(blocker) || blockedThread.Count != 0)
            {
                int sec = (DateTime.Now - timestamp).Seconds;
                if (sec > 5)
                {
                    Log.Debug(string.Format("Thread({0}) used unnormal time till unlock({1} sec)", blocker.Name, sec));
                }
                enteredcriarea = false;
                if (blockedThread.Contains(blocker))
                    blockedThread.Remove(blocker);
                //else
                //{
                //    if (blockedThread.Count > 0)
                //        blockedThread.RemoveAt(0);
                //}
                currentBlocker = null;
                timestamp = DateTime.Now;
                waitressQueue.Set();
            }
            else
            {
                Log.Debug("Current thread isn't blocked while trying unblock, skiping");
            }
        }
    }
}
