using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using GeoLevelEditorCore.Static;
using GuiTextBlockLoadDialog = GeoLevelEditorCore.HelperSuiteExtension.GUI.GuiTextBlockLoadDialog;
using GeoLevelEditorCore.GUI;
using GeoLevelEditorCore.GUI.Renderer;
using GeoLevelEditorCore.HelperSuiteExtension.GUIHelper;
using GeoLevelEditorCore.GUI.Helper;
using GeoLevelEditorCore.HelperSuiteExtension.GUI;
using NavEngineCore.NavMesh;

namespace GeoLevelEditorCore.Logic
{
    public class GuiLogicSample
    {
        private static GuiLogicSample instance = null;
        private static readonly object padlock = new object();
        public static GuiLogicSample Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new GuiLogicSample();
                    }
                    return instance;
                }
            }
        }

        private GUICanvas screenCanvas;

        private GUIList baseList;

        private GUIStyle defaultStyle;

        private GUIContentLoaderModelViewer _guiContentLoader;

        private GUITextBlockButtonLoad saveButton;
        private GUITextBlockButtonLoad generateNavMeshButton;

        private int _oldNodeId = 0;
        private GUITextBlockToggle _collPhyToggle;
        private GUITextBlockToggle _collMatToggle;
        private GUITextBlockToggle _collSkiToggle;
        private GUITextBlockToggle _collWalToggle;
        private GUITextBlockToggle _collDooToggle;
        private GUITextBlockToggle _collEveToggle;
        private GUITextBlockToggle _collMovToggle;

        public GUITextBlock SelectedText { get; private set; }

        public void Initialize(MainLogic mainLogic)
        {
            defaultStyle = new GUIStyle(
                dimensionsStyle: new Vector2(450, 25),
                textFontStyle: GUIRenderer.MonospaceFont,
                blockColorStyle: Color.Gray,
                textColorStyle: Color.White,
                sliderColorStyle: Color.Black,
                guiAlignmentStyle: GUIStyle.GUIAlignment.None,
                textAlignmentStyle: GUIStyle.TextAlignment.Left,
                textButtonAlignmentStyle: GUIStyle.TextAlignment.Center,
                textBorderStyle: new Vector2(10,1),
                parentDimensionsStyle: new Vector2(ViewerSettings.g_ScreenWidth, ViewerSettings.g_ScreenHeight));

            screenCanvas = new GUICanvas(Vector2.Zero, new Vector2(ViewerSettings.g_ScreenWidth, ViewerSettings.g_ScreenHeight));

            // MAIN LIST ON THE RIGHT
            baseList = new GuiListToggleScroll(new Vector2(-20,0), new Vector2(450, 30), 0, GUIStyle.GUIAlignment.TopRight, screenCanvas.Dimensions);
            screenCanvas.AddElement(baseList);
            

            baseList.AddElement(new GUITextBlockToggle(defaultStyle, "Debug info")
            {
                ToggleField = typeof(ViewerSettings).GetField("ui_debug"),
                Toggle = (bool)typeof(ViewerSettings).GetField("ui_debug").GetValue(null)
            });
            
            baseList.AddElement(new GUITextBlockToggle(defaultStyle, "Show terrain")
            {
                ToggleField = typeof(ViewerSettings).GetField("ShowTerrain"),
                Toggle = (bool)typeof(ViewerSettings).GetField("ShowTerrain").GetValue(null),
            });
            baseList.AddElement(new GUITextBlockToggle(defaultStyle, "Show zones")
            {
                ToggleField = typeof(ViewerSettings).GetField("ShowZones"),
                Toggle = (bool)typeof(ViewerSettings).GetField("ShowZones").GetValue(null),
            });
            baseList.AddElement(new GUITextBlockToggle(defaultStyle, "Show nav mesh")
            {
                ToggleField = typeof(ViewerSettings).GetField("ShowNavMesh"),
                Toggle = (bool)typeof(ViewerSettings).GetField("ShowNavMesh").GetValue(null),
            });
            baseList.AddElement(new GUITextBlockToggle(defaultStyle, "Show mesh")
            {
                ToggleField = typeof(ViewerSettings).GetField("ShowMesh"),
                Toggle = (bool)typeof(ViewerSettings).GetField("ShowMesh").GetValue(null),
            });
            baseList.AddElement(new GUITextBlockToggle(defaultStyle, "Show deleted")
            {
                ToggleField = typeof(ViewerSettings).GetField("ShowDeleted"),
                Toggle = (bool)typeof(ViewerSettings).GetField("ShowDeleted").GetValue(null),
            });
            baseList.AddElement(new GUITextBlockToggle(defaultStyle, "Show names")
            {
                ToggleField = typeof(ViewerSettings).GetField("ShowNames"),
                Toggle = (bool)typeof(ViewerSettings).GetField("ShowNames").GetValue(null),
            });
            baseList.AddElement(SelectedText = new GUITextBlock(defaultStyle, "No selected object"));

            //Main model loader and other loaders
            GuiTextBlockLoadDialog modelLoader;
            baseList.AddElement(modelLoader = new GuiTextBlockLoadDialog(defaultStyle, "Level:", _guiContentLoader));
            mainLogic.modelLoader = modelLoader;

            baseList.AddElement(saveButton = new GUITextBlockButtonLoad(defaultStyle, "Save level", "Saving..."));
            saveButton.SetButtonMethod(TaskManager.Instance, "SaveMapGeo");

            baseList.AddElement(generateNavMeshButton = new GUITextBlockButtonLoad(defaultStyle, "Generate nav mesh", "Generating..."));
            generateNavMeshButton.SetButtonMethod(TaskManager.Instance, "GenerateNavmesh");

            baseList.AddElement(new GUITextBlock(Vector2.Zero, new Vector2(450, 25), "Node details", GUIRenderer.MonospaceFont, Color.DimGray, Color.White, GUIStyle.TextAlignment.Center));
            GuiListToggle detailsList = new GuiListToggle(Vector2.Zero, new Vector2(450, 30), 0, GUIStyle.GUIAlignment.None, screenCanvas.Dimensions);
            {
                detailsList.AddElement(new GUITextBlock(defaultStyle, "Collison info"));
                detailsList.AddElement(_collPhyToggle = new GUITextBlockToggle(defaultStyle, "Physical collision")
                {
                    Toggle = false
                });
                detailsList.AddElement(_collMatToggle = new GUITextBlockToggle(defaultStyle, "Mesh material with skills")
                {
                    Toggle = false
                });
                detailsList.AddElement(_collSkiToggle = new GUITextBlockToggle(defaultStyle, "Skill obstacles")
                {
                    Toggle = false
                });
                detailsList.AddElement(_collWalToggle = new GUITextBlockToggle(defaultStyle, "Walk / NoWalk obstacles")
                {
                    Toggle = false
                });
                detailsList.AddElement(_collDooToggle = new GUITextBlockToggle(defaultStyle, "Door")
                {
                    Toggle = false
                });
                detailsList.AddElement(_collEveToggle = new GUITextBlockToggle(defaultStyle, "Appear on event only")
                {
                    Toggle = false
                });
                detailsList.AddElement(_collMovToggle = new GUITextBlockToggle(defaultStyle, "Moveable (no def)")
                {
                    Toggle = false
                });
            }
            detailsList.IsToggled = true;
            baseList.AddElement(detailsList);

            baseList.AddElement(new GUITextBlock(Vector2.Zero, new Vector2(450, 25), "Navmesh settings", GUIRenderer.MonospaceFont, Color.DimGray, Color.White, GUIStyle.TextAlignment.Center));

            GuiListToggle settingsList = new GuiListToggle(Vector2.Zero, new Vector2(450, 30), 0, GUIStyle.GUIAlignment.None, screenCanvas.Dimensions);
            {
                settingsList.AddElement(new GUITextBlockToggle(defaultStyle, "Show navmesh grid")
                {
                    ToggleField = typeof(ViewerSettings).GetField("ShowNavMeshGrid"),
                    Toggle = (bool)typeof(ViewerSettings).GetField("ShowNavMeshGrid").GetValue(null),
                });
                settingsList.AddElement(new GuiSliderIntText(defaultStyle, 16, 1024, 16, "Tile size: ")
                {
                    SliderObject = ViewerStats.BuildSettings,
                    SliderField = typeof(NavMeshBuildSettings).GetField("TileSize"),
                    SliderValue = (int)typeof(NavMeshBuildSettings).GetField("TileSize").GetValue(ViewerStats.BuildSettings)
                });
                settingsList.AddElement(new GuiSliderFloatText(defaultStyle, 0.1f, 100f, 2, "Cell size: ")
                {
                    SliderObject = ViewerStats.BuildSettings,
                    SliderField = typeof(NavMeshBuildSettings).GetField("CellSize"),
                    SliderValue = (float)typeof(NavMeshBuildSettings).GetField("CellSize").GetValue(ViewerStats.BuildSettings)
                });
                settingsList.AddElement(new GuiSliderFloatText(defaultStyle, 0.1f, 100f, 2, "Cell height: ")
                {
                    SliderObject = ViewerStats.BuildSettings,
                    SliderField = typeof(NavMeshBuildSettings).GetField("CellHeight"),
                    SliderValue = (float)typeof(NavMeshBuildSettings).GetField("CellHeight").GetValue(ViewerStats.BuildSettings)
                });
            }
            settingsList.IsToggled = false;
            baseList.AddElement(settingsList);

            baseList.AddElement(new GUITextBlock(Vector2.Zero, new Vector2(450, 25), "Default Values", GUIRenderer.MonospaceFont, Color.DimGray, Color.White, GUIStyle.TextAlignment.Center));
            GuiListToggle colorList = new GuiListToggle(Vector2.Zero, new Vector2(450, 30), 0, GUIStyle.GUIAlignment.None, screenCanvas.Dimensions);
            {
                colorList.AddElement(new GUIColorPicker(defaultStyle)
                {
                    ReferenceField = typeof(ViewerSettings).GetField("bgColor"),
                    ReferenceObject = (Color) typeof(ViewerSettings).GetField("bgColor").GetValue(null)
                });
            }
            colorList.IsToggled = false;
            baseList.AddElement(colorList);

            UpdateResolution();
        }

        public void Load(ContentManager content)
        {
            _guiContentLoader = new GUIContentLoaderModelViewer();
        }

        public void UpdateResolution()
        {
            screenCanvas.Dimensions = new Vector2(ViewerSettings.g_ScreenWidth, ViewerSettings.g_ScreenHeight);
            screenCanvas.ParentResized(screenCanvas.Dimensions);

            GUIControl.UpdateResolution(ViewerSettings.g_ScreenWidth, ViewerSettings.g_ScreenHeight);
        }

        public void Update(GameTime gameTime)
        {
            GUIControl.Update();
            if (ViewerSettings.ui_DrawUI)
            {
                if (ViewerStats.SelectedNode != null && _oldNodeId != ViewerStats.SelectedNode.Id)
                {
                    _collPhyToggle.SetProperty(ViewerStats.SelectedNode, "IsPhysical");
                    _collMatToggle.SetProperty(ViewerStats.SelectedNode, "IsMaterial");
                    _collSkiToggle.SetProperty(ViewerStats.SelectedNode, "IsSkill");
                    _collWalToggle.SetProperty(ViewerStats.SelectedNode, "IsWalkable");
                    _collDooToggle.SetProperty(ViewerStats.SelectedNode, "IsDoor");
                    _collEveToggle.SetProperty(ViewerStats.SelectedNode, "IsEvent");
                    _collMovToggle.SetProperty(ViewerStats.SelectedNode, "IsMoveable");
                }
                screenCanvas.Update(gameTime, Input.GetMousePosition().ToVector2(), Vector2.Zero);
            }
        }

        public GUICanvas getCanvas()
        {
            return screenCanvas;
        }

    }
}
