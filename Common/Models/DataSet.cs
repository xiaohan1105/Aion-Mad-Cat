using Common.Utilities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace Common.Models
{
    public class DataSet<T> where T : ITemplate
    {
        #region Variables
        protected static DirectoryInfo m_directory = new DirectoryInfo("Data\\Templates\\");

        protected ConcurrentDictionary<string, T> m_dataByName;
        protected ConcurrentDictionary<int, T> m_dataById;
        #endregion
        #region Properties
        public IEnumerable<T> Values => m_dataByName.Values;
        public IEnumerable<int> Ids => m_dataById.Keys;
        public IEnumerable<string> Names => m_dataByName.Keys;
        public int Count => m_dataByName.Count;
        #endregion
        public DataSet()
        {
            m_dataByName = new ConcurrentDictionary<string, T>();
            m_dataById = new ConcurrentDictionary<int, T>();
        }
        public T GetData(string name) => name != null ? m_dataByName.ContainsKey(name) ? m_dataByName[name] : default : default;
        public T GetData(int id) => m_dataById.ContainsKey(id) ? m_dataById[id] : default;
        public T this[string name] => GetData(name);
        public T this[int id] => GetData(id);
        public bool Contains(string name) => name != null ? m_dataByName.ContainsKey(name) : false;
        public bool Contains(int id) => m_dataById.ContainsKey(id);
        public void Initialize(string fileName, Type templateType)
        {
            foreach (var file in m_directory.GetFiles(fileName, SearchOption.AllDirectories))
            {
                InitData(DeserializeTemplateXML(file.FullName, templateType));
            }
        }
        protected virtual void InitData(ITemplateFile<T> templateFile)
        {
            var templates = templateFile.Templates;
            foreach (var template in templates)
            {
                if (!m_dataByName.ContainsKey(template.Name))
                    m_dataByName.TryAdd(template.Name, template);
                if (!m_dataById.ContainsKey(template.Id))
                    m_dataById.TryAdd(template.Id, template);
            }
        }
        protected static ITemplateFile<T> DeserializeTemplateXML(string filePath, Type destinationType)
        {
            ITemplateFile<T> file = null;
            try
            {
                file = DeserializeTemplate(new XmlSerializer(destinationType), File.OpenRead(filePath));
                file.PostDeserialize(Path.GetFileNameWithoutExtension(filePath));
                Log.Info("-> Loaded " + Path.GetFileName(filePath) + "\t\t" + file.Size);
            }
            catch (Exception e)
            {
                Log.Error("Error with: " + filePath + " e: " + e.Message);
                throw new Exception("Error with: " + filePath + " e: " + e.Message);
            }
            return file;
        }
        protected static ITemplateFile<T> DeserializeTemplate(XmlSerializer ser, Stream stream)
        {
            return (ITemplateFile<T>)ser.Deserialize(stream);
        }
    }
    public interface ITemplateFile<T> where T : ITemplate
    {
        void PostDeserialize(string fileName);
        int Size { get; }
        List<T> Templates { get; }
    }
    public interface ITemplate
    {
        int Id { get; }
        string Name { get; }
    }
}
