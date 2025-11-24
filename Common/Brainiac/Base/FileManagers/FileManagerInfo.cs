using Brainiac.Design.FileManagers;
using Brainiac.Design.Nodes;
using System;

namespace Common.Brainiac.Base.FileManagers
{
    /// <summary>
    /// This class holds information about a file manager which can be used to load and save behaviours.
    /// </summary>
    public class FileManagerInfo
	{
		/// <summary>
		/// Returns a file manager which can be used to save or load a behaviour.
		/// </summary>
		/// <param name="filename">The name of the file we want to load or we want to save to.</param>
		/// <param name="node">The behaviour we want to load or save.</param>
		/// <returns>Returns the file manager which will be created.</returns>
		public FileManager Create(string filename, BehaviorNode node)
		{
			object[] prms = new object[2] { filename, node };
			return (FileManager)_type.InvokeMember(string.Empty, System.Reflection.BindingFlags.CreateInstance, null, null, prms);
		}

		/// <summary>
		/// Defines a file manager which can be used to load and save behaviours.
		/// </summary>
		/// <param name="filemanager">The tpe of the file manager which will be created by this info.</param>
		/// <param name="filter">The text displayed in the save dialogue when selecting the file format.</param>
		/// <param name="fileextension">The file extension used to identify which file manager can handle the given file.</param>
		public FileManagerInfo(Type filemanager, string filter, string fileextension)
		{
			_filter = filter;
			_fileExtension = fileextension.ToLowerInvariant();
			_type = filemanager;

			// the file extension must always start with a dot
			if (_fileExtension[0] != '.')
				_fileExtension = '.' + _fileExtension;
		}

		protected Type _type;

		/// <summary>
		/// The type of the file manager which will be created.
		/// </summary>
		public Type Type
		{
			get { return _type; }
		}

		protected string _filter;

		/// <summary>
		/// The displayed text in the save dialogue when selecting the file format.
		/// </summary>
		public string Filter
		{
			get { return _filter; }
		}

		protected string _fileExtension;

		/// <summary>
		/// The extension used to determine which file manager can handle the given file.
		/// </summary>
		public string FileExtension
		{
			get { return _fileExtension; }
		}
	}
}
