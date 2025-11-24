using Common.Utilities.Patterns;

namespace Common.Config
{
    public abstract class AConfig<T> : Singleton<T>, IConfig where T : new()
    {
        public abstract string FilePath { get; }
        public void SaveConfig()
        {
            Configuration.SaveConfigs(this);
        }
    }
    public interface IConfig
    {
        public string FilePath { get; }
    }
}
