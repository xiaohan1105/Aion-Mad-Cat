using Brainiac.Design;
using Brainiac.Design.Attributes;
using System;
using System.Windows.Forms;

namespace GameEditor
{
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            DesignerBoolean.DesignerType = typeof(DesignerBooleanEditor);
            DesignerByte.DesignerType = typeof(DesignerNumberEditor);
            DesignerEnum.DesignerType = typeof(DesignerEnumEditor);
            DesignerNulleableByte.DesignerType = typeof(DesignerNullableNumberEditor);
            DesignerNulleableInteger.DesignerType = typeof(DesignerNullableNumberEditor);
            DesignerNulleableShort.DesignerType = typeof(DesignerNullableNumberEditor);
            DesignerFloat.DesignerType = typeof(DesignerNumberEditor);
            DesignerInteger.DesignerType = typeof(DesignerNumberEditor);
            DesignerShort.DesignerType = typeof(DesignerNumberEditor);
            DesignerUShort.DesignerType = typeof(DesignerNumberEditor);
            DesignerString.DesignerType = typeof(DesignerStringEditor);

            Application.SetHighDpiMode(HighDpiMode.DpiUnaware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainWindow());

            //using (var levelViewer = new LevelViewer()) levelViewer.Run();
        }
    }
}
