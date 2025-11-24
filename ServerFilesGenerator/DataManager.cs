using ServerFilesGenerator.FileFormats.Pak;
using ServerFilesGenerator.Models.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace ServerFilesGenerator
{
    public class DataManager
    {
        public static Dictionary<int, ClientStringTemplate> StringsById = new Dictionary<int, ClientStringTemplate>();
        public static Dictionary<string, ClientStringTemplate> StringsByName = new Dictionary<string, ClientStringTemplate>();
        public static DirManager DirManager;
        public static LoadFolderDelegate LoadFile;
        public static void Initialize()
        {
            foreach (var file in DirManager.GetFiles("client_strings_"))
            {
                DeserializeTemplate(new XmlSerializer(typeof(ClientStrings)), DirManager.OpenFile(file)).PostDeserialize(file);
            }
        }
        public static T GetTemplate<T>(string pattern) where T : IGameWorldTemplateFile
        {
            string path = DirManager.GetFiles(pattern).ElementAt(0);
            T template = (T)DeserializeTemplate(new XmlSerializer(typeof(T)), DirManager.OpenFile(path));
            template.PostDeserialize(path);
            return template;
        }
        public static IEnumerable<T> GetTemplates<T>(string pattern) where T : IGameWorldTemplateFile
        {
            List<T> templates = new List<T>();
            T tmp;
            foreach (var file in DirManager.GetFiles(pattern))
            {
                try
                {
                    tmp = (T)DeserializeTemplate(new XmlSerializer(typeof(T)), DirManager.OpenFile(file));
                    tmp.PostDeserialize(file);
                    templates.Add(tmp);
                }
                catch (Exception e)
                {
                    Debug.WriteLine(e);
                }
            }
            return templates;
        }
        static IGameWorldTemplateFile DeserializeTemplate(XmlSerializer ser, Stream stream)
        {
            return (IGameWorldTemplateFile)ser.Deserialize(stream);
        }
    }
    public abstract class IGameWorldTemplateFile
    {
        public abstract void PostDeserialize(string name);
        public abstract int Size { get; }
        public abstract string Name { get; }
    }
    public abstract class IPostDeserializeAwareTemplate
    {
        protected string Normalize(string str)
        {
            if (str == null)
                return null;
            return str.ToLower().Trim().Replace("\0", "");
        }

        public virtual void PostDeserialize()
        {
            //Normalize();
            if (GetRejectedElements() == null || GetOtherElements() == null)
                return;
            foreach (string rej in GetRejectedElements())
            {
                XmlElement elem = GetOtherElements().Find(el => el.Name == rej);
                if (elem != null) GetOtherElements().Remove(elem);
            }
        }
        protected abstract string[] GetRejectedElements();
        protected abstract List<XmlElement> GetOtherElements();
    }
}
