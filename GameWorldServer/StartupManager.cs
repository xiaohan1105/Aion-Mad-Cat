using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities.Patterns;
using System.Collections.Generic;

namespace GameWorldServer
{
    [Startup(StartupType.Other)]
    public class StartupManager : Singleton<StartupManager>, IStartup
    {
        static HashSet<StartupHook> ms_startUpHooks = new HashSet<StartupHook>();

        public void AddStartUp(StartupHook startUp)
        {
            if (ms_startUpHooks != null)
            {
                ms_startUpHooks.Add(startUp);
            }
            else
            {
                startUp.OnStartup();
            }
        }

        public void Initialize()
        {
            foreach (var hook in ms_startUpHooks)
            {
                hook.OnStartup();
            }
            ms_startUpHooks.Clear();
            ms_startUpHooks = null;
        }
    }
    public interface StartupHook
    {
        public void OnStartup();
    }
}
