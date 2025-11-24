using Brainiac.Design.Attributes;
using Brainiac.Design.FileManagers;
using Brainiac.Design.Nodes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Xml.Serialization;
using static GameEditor.Ai.Nodes.Node;

namespace AiCore.Brainiac.Nodes
{
    public class EventBehavior : StyledNode, BehaviorNode
    {
        private static Brush _theBackgroundBrush = new SolidBrush(Color.FromArgb(119, 147, 60));
        private static Brush _theDraggedBackgroundBrush = new SolidBrush(Color.FromArgb(99, 122, 50));

        protected ConnectorEvent _genericChildren;
        public ConnectorEvent GenericChildren
        {
            get { return _genericChildren; }
        }

        private bool _isModified = false;

        /// <summary>
        /// This flag determines if the behaviour was modified, so it can be saved when closing the editor.
        /// </summary>
        [XmlIgnore]
        public bool IsModified
        {
            get { return _isModified; }
        }

        protected FileManager _fileManager = null;

        /// <summary>
        /// The file manager the behaviour was saved with. Required so you can simply click save later on.
        /// </summary>
        [XmlIgnore]
        public FileManager FileManager
        {
            get { return _fileManager; }

            set
            {
                _fileManager = value;

                _isModified = _fileManager == null || _fileManager.Filename == string.Empty;

                //if (!_isModified)
                //	Label = Path.GetFileNameWithoutExtension(_fileManager.Filename);

                if (!_isModified && WasSaved != null)
                {
                    WasSaved(this);
                }
            }
        }

        /// <summary>
        /// The filename of the behaviour.
        /// </summary>
        [DesignerString("BehaviorFilename", "BehaviorFilenameDesc", "CategoryBasic", DesignerProperty.DisplayMode.NoDisplay, 0, DesignerProperty.DesignerFlags.ReadOnly | DesignerProperty.DesignerFlags.NoExport | DesignerProperty.DesignerFlags.NoSave)]
        [XmlIgnore]
        public string Filename
        {
            get { return _fileManager == null ? string.Empty : _fileManager.Filename; }
        }
        [XmlIgnore]
        public virtual string Name { get; set; }
        public EventBehavior(string label) : base(null, _theBackgroundBrush, _theDraggedBackgroundBrush, label, false, "BehaviorDesc")
        {
            _genericChildren = new ConnectorEvent(_children, "Try {0}", "GenericChildren Events");
        }

        public delegate void WasSavedEventDelegate(BehaviorNode node);

        /// <summary>
        /// Makes a filename relative to the filename of this behaviour. Used for referenced behaviours.
        /// </summary>
        /// <param name="filename">The filename which will become relative to this behaviour.</param>
        /// <returns>Returns the relative filename of the filename parameter.</returns>
        public string MakeRelative(string filename)
        {
            Uri root = new Uri(Path.GetDirectoryName(_fileManager.Filename) + '\\');
            Uri file = new Uri(Path.GetFullPath(filename));

            Uri relative = root.MakeRelativeUri(file);

            return Uri.UnescapeDataString(relative.OriginalString).Replace('/', '\\');
        }

        /// <summary>
        /// Makes a filename absolute which is relative to the filename of this behaviour. Used for referenced behaviours.
        /// </summary>
        /// <param name="filename">The filename which is relative and will become absolute.</param>
        /// <returns>Returns the sbolute filename of the filename parameter.</returns>
        public string MakeAbsolute(string filename)
        {
            Uri root = new Uri(Path.GetDirectoryName(_fileManager.Filename) + '\\');
            Uri file = new Uri(root, filename);

            return file.LocalPath;
        }

        protected int _modificationID = 0;

        public event Behavior.WasSavedEventDelegate WasSaved;

        /// <summary>
        /// The ID of the last modification. This allows the referenced behaviours to check if they still represent the latest version of the behaviour.
        /// </summary>
        public int ModificationID
        {
            get { return _modificationID; }
        }

        ConnectorMultiple BehaviorNode.GenericChildren => throw new NotImplementedException();

        /// <summary>
        /// Marks this behaviour as being modified.
        /// </summary>
        /// <param name="layoutChanged">If true causes the view to recalculate the layout.</param>
        public override void BehaviorWasModified()
        {
            _isModified = true;

            // update the modification ID
            _modificationID++;

            // call WasModified event
            DoWasModified();
        }

        /// <summary>
        /// Returns the relative filename and path of the behaviour.
        /// Used to show a unique behaviour name in the CheckForErrors dialogue.
        /// </summary>
        /// <param name="behaviorFolder">The root folder of the behaviour.</param>
        /// <returns>Returns a string with the relative path of this behaviour.</returns>
        public string GetPathLabel(string behaviorFolder)
        {
            string label = Label;
            if (FileManager != null && FileManager.Filename != string.Empty)
            {
                // cut away the behaviour folder
                label = FileManager.Filename.Substring(behaviorFolder.Length + 1);

                // remove the extension
                string ext = Path.GetExtension(label);
                label = label.Substring(0, label.Length - ext.Length);

                // replace ugly back-slashes with nicer forward-slashes
                label = label.Replace('\\', '/');
            }

            return label;
        }

        public override void CheckForErrors(BehaviorNode rootBehavior, List<ErrorCheck> result)
        {
            // check if the node has any children
            if (_genericChildren.ChildCount < 1)
                result.Add(new ErrorCheck(this, ErrorCheckLevel.Error, "BehaviorIsEmptyError"));

            base.CheckForErrors(rootBehavior, result);
        }
    }
}
