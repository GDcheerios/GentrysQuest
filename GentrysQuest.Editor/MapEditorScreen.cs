using GentrysQuest.Editor.MapEditor;
using GentrysQuest.Game.Database;
using GentrysQuest.Game.Entity.Drawables;
using GentrysQuest.Game.Graphics;
using GentrysQuest.Game.Location;
using GentrysQuest.Game.Map;
using GentrysQuest.Game.Users;
using GentrysQuest.Game.Utils;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Input.Events;
using osu.Framework.Logging;
using osu.Framework.Screens;
using osuTK;
using osuTK.Input;

namespace GentrysQuest.Editor
{
    public partial class MapEditorScreen : Screen
    {
        private const float menu_height = 0.8f;
        private const float menu_width = 320;

        private bool ctrlHeld = false;
        private bool altHeld = false;
        private bool shiftHeld = false;
        private bool middleHeld = false;

        private Vector2 startClickPosition = Vector2.Zero;
        private Vector2 endClickPosition = Vector2.Zero;

        private bool moving = false;
        private bool sizing = false;
        private bool building = false;
        private bool testing = false;
        private Vector2 mousePosition = Vector2.Zero;

        private bool up;
        private bool down;
        private bool left;
        private bool right;

        private readonly MapHistoryManager historyManager;

        [Resolved]
        private Bindable<IUser> user { get; set; } = null!;

        [Resolved]
        private GqStorage storage { get; set; } = null!;

        [Resolved]
        private Camera gameCamera { get; set; } = null!;

        [Cached]
        private Bindable<Tools> selectedTool = new();

        [Cached]
        private readonly Bindable<MapObject?> selectedObject = new();

        /// <summary>
        /// Customization for when building
        /// </summary>
        [Cached]
        private MapObject mapObjectPreset = new();

        private readonly ObjectCursor cursor = new()
        {
            Size = Vector2.Zero,
            Position = Vector2.Zero,
            Scale = Vector2.Zero
        };

        private readonly Toolbar toolbar;
        private readonly Toolbox toolbox;
        private readonly MapObjectPropertiesMenu propertiesMenu;
        private readonly MapScene mapScene;
        private readonly MapScene testMapScene;

        private MapData mapData = new();

        public MapEditorScreen()
        {
            mapScene = new MapScene(true)
            {
                Name = "Edit Map Scene",
                RelativeSizeAxes = Axes.Both,
                RelativePositionAxes = Axes.Both
            };
            mapScene.LoadMap(mapData);

            testMapScene = new MapScene(true)
            {
                Name = "Test Map Scene",
                RelativeSizeAxes = Axes.Both,
                RelativePositionAxes = Axes.Both
            };

            toolbar = new Toolbar
            {
                RelativeSizeAxes = Axes.X,
                Size = new Vector2(1, 56),
                Anchor = Anchor.TopLeft,
                Origin = Anchor.TopLeft,
            };

            toolbox = new Toolbox
            {
                RelativeSizeAxes = Axes.Y,
                RelativePositionAxes = Axes.Both,
                Size = new Vector2(menu_width, menu_height),
                Anchor = Anchor.CentreLeft,
                Origin = Anchor.CentreLeft
            };

            propertiesMenu = new MapObjectPropertiesMenu
            {
                RelativeSizeAxes = Axes.Y,
                RelativePositionAxes = Axes.Both,
                Size = new Vector2(menu_width, menu_height),
                Position = new Vector2(1, 0),
                Anchor = Anchor.CentreRight,
                Origin = Anchor.CentreRight,
            };

            historyManager = new MapHistoryManager(mapScene);

            selectedObject.ValueChanged += value =>
            {
                if (value.NewValue != null)
                {
                    propertiesMenu.LoadObjectProperties(value.NewValue);
                    propertiesMenu.ShowProperties();
                    cursor.SelectObject(value.NewValue);
                }
                else
                {
                    cursor.DeselectObject();
                    propertiesMenu.HideProperties();
                }
            };
        }

        [BackgroundDependencyLoader]
        private void load(Bindable<IUser> user)
        {
            InternalChildren =
            [
                new GqBackground(),
                mapScene,
                testMapScene,
                toolbar,
                toolbox,
                propertiesMenu,
                cursor
            ];

            toolbar.TestButton.SetAction(() =>
            {
                switch (testing)
                {
                    case true:
                        testing = false;
                        toolbar.TestButton.SetText("Test");
                        toolbox.MoveToX(0, 200);
                        mapScene.LoadMap(mapData);
                        testMapScene.UnloadMap();
                        break;

                    case false:
                        saveMap();
                        testing = true;
                        toolbar.TestButton.SetText("Stop");

                        toolbox.MoveToX(-1, 200);
                        propertiesMenu.HideProperties();

                        testMapScene.LoadMap(mapData);
                        testMapScene.AddPlayer(new DrawablePlayableEntity(user.Value.EquippedCharacter));
                        mapScene.UnloadMap();
                        gameCamera.Subjects.Remove(mapScene.GetMap());

                        break;
                }
            });
        }

        private void saveMap()
        {
            // TODO: Save map json

            // fix this
            mapData.Objects = [.. mapScene.GetMap().Objects];
        }

        private MapObject? getObjectAt(Vector2 pos)
        {
            foreach (MapObject mapObject in mapScene.GetMap().Objects)
            {
                Vector2 topLeft = mapObject.ToScreenSpace(Vector2.Zero);
                Vector2 bottomRight = mapObject.ToScreenSpace(mapObject.DrawSize);

                if (
                    pos.X >= topLeft.X && pos.X <= bottomRight.X &&
                    pos.Y >= topLeft.Y && pos.Y <= bottomRight.Y
                ) return mapObject;
            }

            return null;
        }

        private MapObject startMapObject(Vector2 mousePos)
        {
            MapObject obj = mapObjectPreset.Create();
            obj.Position = mapScene.GetMap().ToLocalSpace(mousePos);
            mapScene.GetMap().AddObject(obj);
            selectedObject.Value = obj;
            Logger.Log("Object created");
            return obj;
        }

        protected override bool OnKeyDown(KeyDownEvent e)
        {
            if (propertiesMenu.IsEditingName)
                return base.OnKeyDown(e);

            switch (e.Key)
            {
                case Key.ControlLeft:
                case Key.ControlRight:
                    ctrlHeld = true;
                    break;

                case Key.AltLeft:
                case Key.AltRight:
                    altHeld = true;
                    break;

                case Key.ShiftLeft:
                case Key.ShiftRight:
                    shiftHeld = true;
                    break;

                case Key.Escape:
                    selectedTool.Value = Tools.None;
                    selectedObject.Value = null;
                    break;

                case Key.Delete:
                    if (selectedObject.Value != null)
                    {
                        historyManager.AddHistory(selectedObject.Value, HistoryType.Delete);
                        mapScene.GetMap().RemoveObject(selectedObject.Value);
                        selectedObject.Value = null;
                    }

                    break;

                case Key.Z:
                    if (ctrlHeld) historyManager.Undo();
                    break;

                case Key.Y:
                    if (ctrlHeld) historyManager.Redo();
                    break;

                case Key.Up:
                    up = true;
                    break;

                case Key.Down:
                    down = true;
                    break;

                case Key.Right:
                    right = true;
                    break;

                case Key.Left:
                    left = true;
                    break;
            }

            selectedTool.Value = e.Key switch
            {
                Key.M => Tools.Move,
                Key.S => Tools.Select,
                Key.B => Tools.Build,
                Key.D => Tools.Delete,
                Key.R => Tools.Resize,

                _ => selectedTool.Value
            };

            return base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyUpEvent e)
        {
            base.OnKeyUp(e);

            switch (e.Key)
            {
                case Key.ControlLeft:
                case Key.ControlRight:
                    ctrlHeld = false;
                    break;

                case Key.AltLeft:
                case Key.AltRight:
                    altHeld = false;
                    break;

                case Key.ShiftLeft:
                case Key.ShiftRight:
                    shiftHeld = false;
                    break;

                case Key.Up:
                    up = false;
                    break;

                case Key.Down:
                    down = false;
                    break;

                case Key.Right:
                    right = false;
                    break;

                case Key.Left:
                    left = false;
                    break;
            }
        }

        protected override bool OnScroll(ScrollEvent e)
        {
            if (e.ScrollDelta.Y > 0)
                gameCamera.ZoomIn();
            else
                gameCamera.ZoomOut();

            return base.OnScroll(e);
        }

        protected override bool OnClick(ClickEvent e)
        {
            Vector2 mousePos = e.ScreenSpaceMousePosition;
            if (propertiesMenu.ContainsPointer(mousePos))
                return true;

            switch (selectedTool.Value)
            {
                case Tools.Select:
                    selectedObject.Value = getObjectAt(mousePos);
                    Logger.Log("Object selected");
                    break;

                case Tools.Build:

                    break;

                case Tools.None:
                    break;

                case Tools.Delete:

                    break;
            }

            return base.OnClick(e);
        }

        protected override bool OnMouseDown(MouseDownEvent e)
        {
            if (propertiesMenu.ContainsPointer(e.ScreenSpaceMousePosition))
                return true;

            startClickPosition = mousePosition;

            if (e.Button == MouseButton.Middle)
            {
                middleHeld = true;
                gameCamera.SetFocus();
                Logger.Log("Middle pressed");
            }

            switch (selectedTool.Value)
            {
                case Tools.None:
                    break;

                case Tools.Move:
                    selectedObject.Value = getObjectAt(mousePosition);
                    moving = true;
                    break;

                case Tools.Select:
                    break;

                case Tools.Build:
                    if (middleHeld) break;

                    building = true;
                    startMapObject(startClickPosition);
                    break;

                case Tools.Delete:
                    break;

                case Tools.Resize:
                    break;
            }

            return base.OnMouseDown(e);
        }

        protected override bool OnMouseMove(MouseMoveEvent e)
        {
            mousePosition = e.ScreenSpaceMousePosition;
            double distance = MathBase.GetDistance(e.LastMousePosition, e.MousePosition);
            Vector2 direction = MathBase.GetDirection(e.LastMousePosition, e.MousePosition);

            if (!testing)
            {
                switch (selectedTool.Value)
                {
                    case Tools.None:
                        break;

                    case Tools.Move:
                        if (selectedObject.Value != null && moving)
                        {
                            selectedObject.Value.Position = mapScene.GetMap().ToLocalSpace(mousePosition);
                        }

                        break;

                    case Tools.Select:
                        MapObject? mapObject = getObjectAt(mousePosition);
                        if (mapObject != null && mapObject != selectedObject.Value) mapObject.FlashColour(Colour4.White, 0.1f);
                        break;

                    case Tools.Build:
                        if (building && selectedObject.Value != null)
                        {
                            var map = mapScene.GetMap();
                            Vector2 localStart = map.ToLocalSpace(startClickPosition);
                            Vector2 localCurrent = map.ToLocalSpace(mousePosition);

                            selectedObject.Value.Position = new Vector2(
                                Math.Min(localStart.X, localCurrent.X),
                                Math.Min(localStart.Y, localCurrent.Y)
                            );

                            selectedObject.Value.Size = new Vector2(
                                Math.Abs(localCurrent.X - localStart.X),
                                Math.Abs(localCurrent.Y - localStart.Y)
                            );

                            cursor.SelectObject(selectedObject.Value);
                        }

                        break;

                    case Tools.Delete:
                        break;

                    case Tools.Resize:
                        break;
                }
            }

            if (middleHeld)
            {
                Vector2 delta = startClickPosition - mousePosition;
                gameCamera.Shift(-delta);
            }

            return base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseUpEvent e)
        {
            endClickPosition = mousePosition;

            if (e.Button == MouseButton.Middle)
            {
                middleHeld = false;
                Logger.Log("Middle released");
            }

            switch (selectedTool.Value)
            {
                case Tools.None:
                    if (middleHeld) break;

                    break;

                case Tools.Move:
                    if (middleHeld) break;

                    moving = false;
                    break;

                case Tools.Select:
                    if (middleHeld) break;

                    break;

                case Tools.Build:
                    if (middleHeld) break;

                    if (building && selectedObject.Value != null)
                    {
                        var map = mapScene.GetMap();
                        Vector2 localStart = map.ToLocalSpace(startClickPosition);
                        Vector2 localCurrent = map.ToLocalSpace(mousePosition);

                        selectedObject.Value.Position = new Vector2(
                            Math.Min(localStart.X, localCurrent.X),
                            Math.Min(localStart.Y, localCurrent.Y)
                        );

                        selectedObject.Value.Size = new Vector2(
                            Math.Abs(localCurrent.X - localStart.X),
                            Math.Abs(localCurrent.Y - localStart.Y)
                        );

                        historyManager.AddHistory(selectedObject.Value, HistoryType.Create);
                    }

                    building = false;
                    break;

                case Tools.Delete:
                    if (middleHeld) break;

                    if (propertiesMenu.ContainsPointer(e.ScreenSpaceMousePosition))
                        break;

                    selectedObject.Value = getObjectAt(endClickPosition);

                    if (selectedObject.Value != null)
                    {
                        historyManager.AddHistory(selectedObject.Value, HistoryType.Delete);
                        mapScene.GetMap().RemoveObject(selectedObject.Value);
                        Logger.Log("Object deleted");
                    }

                    selectedObject.Value = null;
                    break;

                case Tools.Resize:
                    if (middleHeld) break;

                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }

            base.OnMouseUp(e);
        }

        protected override void Update()
        {
            base.Update();
            if (selectedObject.Value != null) cursor.SelectObject(selectedObject.Value);
        }
    }
}
