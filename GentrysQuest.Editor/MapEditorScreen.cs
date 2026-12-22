using GentrysQuest.Editor.MapEditor;
using GentrysQuest.Game.Content.Characters;
using GentrysQuest.Game.Database;
using GentrysQuest.Game.Entity.Drawables;
using GentrysQuest.Game.Graphics;
using GentrysQuest.Game.Map;
using GentrysQuest.Game.Users;
using GentrysQuest.Game.Utils;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Input.Events;
using osu.Framework.Logging;
using osu.Framework.Screens;
using osuTK;
using osuTK.Input;

namespace GentrysQuest.Editor
{
    public partial class MapEditorScreen : Screen
    {
        // sizes
        private const float menu_height = 0.8f;
        private const float menu_width = 320;

        // limits
        /// <summary>
        /// The minimum size of the selection box before it is considered valid.
        /// </summary>
        private Vector2 selectionThreshold = new Vector2(5);

        /// <summary>
        /// The minimum size of the build box before it is considered valid.
        /// Can also be used for grid
        /// </summary>
        private Bindable<Vector2> buildThreshold = new(new Vector2(5));

        private bool ctrlHeld = false;
        private bool altHeld = false;
        private bool shiftHeld = false;
        private bool middleHeld = false;

        private Vector2 startClickPosition = Vector2.Zero;
        private Vector2 endClickPosition = Vector2.Zero;

        private bool selecting = false;
        private bool moving = false;
        private bool sizing = false;
        private bool building = false;
        private bool testing = false;
        private Vector2 mousePosition = Vector2.Zero;

        private bool up;
        private bool down;
        private bool left;
        private bool right;

        /// <summary>
        /// Determines how long until reaching the next step while moving with directional input.
        /// </summary>
        private double moveTime = 100;
        private double sizeTime = 10;

        private double lastSizeTime = 0;
        private double lastMoveTime = 0;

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
        private readonly SelectionBox selectionBox;
        private readonly Grid grid;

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

            testMapScene = new MapScene(false)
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

            selectionBox = new SelectionBox();

            historyManager = new MapHistoryManager(mapScene);

            grid = new Grid();

            buildThreshold.ValueChanged += value => grid.SetSize(value.NewValue);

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
                grid,
                mapScene,
                testMapScene,
                toolbar,
                toolbox,
                propertiesMenu,
                selectionBox,
                highlights,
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
                        gameCamera.MaxZoom = float.MaxValue;
                        gameCamera.MinZoom = 0.1f;
                        break;

                    case false:
                        saveMap();
                        selection.Clear();
                        refreshSelection();
                        testing = true;
                        toolbar.TestButton.SetText("Stop");

                        toolbox.MoveToX(-1, 200);
                        propertiesMenu.HideProperties();

                        gameCamera.MaxZoom = 1;
                        gameCamera.MinZoom = 1f / 2f;

                        testMapScene.LoadMap(mapData);
                        testMapScene.AddPlayer(new DrawablePlayableEntity(new TestCharacter(5)));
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
            mapData.Objects = mapScene.GetMap().Objects.ConvertAll(obj => MapObject.CreateFromJson(obj.ToJson()));
        }

        private void updateSelectionBox(Vector2 position)
        {
            Vector2 start = ToLocalSpace(startClickPosition);
            Vector2 end = ToLocalSpace(position);
            selectionBox.Position = Vector2.ComponentMin(start, end);
            selectionBox.Size = Vector2.ComponentMax(start, end) - selectionBox.Position;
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
            selection.Clear();
            selection.Add(obj);
            refreshSelection();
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
                    moving = selecting = false;
                    selectionBox.Size = Vector2.Zero;
                    selection.Clear();
                    refreshSelection();
                    break;

                case Key.Delete:
                    foreach (var obj in selection)
                    {
                        historyManager.AddHistory(obj, HistoryType.Delete);
                        mapScene.GetMap().RemoveObject(obj);
                    }

                    selection.Clear();
                    refreshSelection();
                    break;

                case Key.Z:
                    if (ctrlHeld)
                    {
                        historyManager.Undo();
                        selection.RemoveAll(obj => !mapScene.GetMap().Objects.Contains(obj));
                        refreshSelection();
                    }

                    break;

                case Key.Y:
                    if (ctrlHeld)
                    {
                        historyManager.Redo();
                        selection.RemoveAll(obj => !mapScene.GetMap().Objects.Contains(obj));
                        refreshSelection();
                    }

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

        private readonly List<MapObject> selection = new();
        private readonly Container<ObjectCursor> highlights = new() { RelativeSizeAxes = Axes.Both };
        private Vector2 lastDragPosition;

        private void refreshSelection()
        {
            selectedObject.Value = selection.Count == 1 ? selection[0] : null;
            highlights.Clear();

            if (selection.Count == 0)
                propertiesMenu.HideProperties();
            else if (selection.Count > 1)
            {
                propertiesMenu.LoadObjectProperties(selection.ToArray());
                propertiesMenu.ShowProperties();
                foreach (var obj in selection)
                    highlights.Add(new ObjectCursor());
            }
        }

        private void selectAt(Vector2 position, bool preserveGroup)
        {
            var hit = getObjectAt(position);
            if (preserveGroup && !ctrlHeld && hit != null && selection.Contains(hit)) return;
            if (!ctrlHeld) selection.Clear();
            if (hit != null && !selection.Remove(hit)) selection.Add(hit);
            refreshSelection();
        }

        private void moveSelection(Vector2 position)
        {
            Vector2 current = mapScene.GetMap().ToLocalSpace(position);
            Vector2 delta = current - lastDragPosition;
            foreach (var obj in selection) obj.Position += delta;
            lastDragPosition = current;
        }

        protected override bool OnMouseDown(MouseDownEvent e)
        {
            if (propertiesMenu.ContainsPointer(e.ScreenSpaceMousePosition)
                || toolbox.ContainsPointer(e.ScreenSpaceMousePosition)
                || toolbar.ContainsPointer(e.ScreenSpaceMousePosition)
               )
                return true;

            mousePosition = e.ScreenSpaceMousePosition;
            startClickPosition = mousePosition;

            if (e.Button == MouseButton.Middle)
            {
                middleHeld = true;
                gameCamera.SetFocus();
                return true;
            }

            switch (selectedTool.Value)
            {
                case Tools.None:
                    break;

                case Tools.Move:
                    selectAt(mousePosition, true);
                    moving = getObjectAt(mousePosition) is { } target && selection.Contains(target);
                    lastDragPosition = mapScene.GetMap().ToLocalSpace(mousePosition);
                    break;

                case Tools.Select:
                    if (!ctrlHeld && getObjectAt(mousePosition) is { } hit && selection.Contains(hit))
                    {
                        moving = true;
                        lastDragPosition = mapScene.GetMap().ToLocalSpace(mousePosition);
                        break;
                    }

                    selecting = true;
                    selectionBox.Position = ToLocalSpace(startClickPosition);
                    selectionBox.Size = Vector2.Zero;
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
                        if (moving) moveSelection(mousePosition);
                        break;

                    case Tools.Select:
                        if (middleHeld) break;

                        if (moving) moveSelection(mousePosition);
                        else if (selecting) updateSelectionBox(mousePosition);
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
                Vector2 delta = (startClickPosition - mousePosition) / gameCamera.Zoom;
                gameCamera.Shift(-delta);
            }

            return base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseUpEvent e)
        {
            endClickPosition = e.ScreenSpaceMousePosition;

            if (e.Button == MouseButton.Middle)
            {
                middleHeld = false;
                base.OnMouseUp(e);
                return;
            }

            switch (selectedTool.Value)
            {
                case Tools.None:
                    if (middleHeld) break;

                    break;

                case Tools.Move:
                    if (middleHeld) break;

                    if (moving) moveSelection(endClickPosition);
                    moving = false;
                    break;

                case Tools.Select:
                    if (moving)
                    {
                        moveSelection(endClickPosition);
                        moving = false;
                        break;
                    }

                    if (!selecting || middleHeld) break;

                    selecting = false;

                    updateSelectionBox(endClickPosition);

                    if (selectionBox.Size.X >= selectionThreshold.X && selectionBox.Size.Y >= selectionThreshold.Y)
                    {
                        if (!ctrlHeld) selection.Clear();
                        Vector2 min = Vector2.ComponentMin(startClickPosition, endClickPosition);
                        Vector2 max = Vector2.ComponentMax(startClickPosition, endClickPosition);

                        foreach (MapObject obj in mapScene.GetMap().Objects)
                        {
                            var bounds = obj.ScreenSpaceDrawQuad.AABBFloat;
                            if (!(bounds.Left >= min.X) || !(bounds.Top >= min.Y) ||
                                !(bounds.Right <= max.X) || !(bounds.Bottom <= max.Y)) continue;

                            if (!selection.Contains(obj))
                                selection.Add(obj);
                        }

                        refreshSelection();
                    }
                    else selectAt(endClickPosition, false);

                    selectionBox.Size = Vector2.Zero;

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

                        if (selectedObject.Value.Size.X < buildThreshold.Value.X) selectedObject.Value.Width = buildThreshold.Value.X;
                        if (selectedObject.Value.Size.Y < buildThreshold.Value.Y) selectedObject.Value.Height = buildThreshold.Value.Y;

                        historyManager.AddHistory(selectedObject.Value, HistoryType.Create);
                    }

                    building = false;
                    break;

                case Tools.Delete:
                    if (middleHeld) break;

                    if (propertiesMenu.ContainsPointer(e.ScreenSpaceMousePosition)
                        || toolbox.ContainsPointer(e.ScreenSpaceMousePosition)
                        || toolbar.ContainsPointer(e.ScreenSpaceMousePosition)
                       )
                        break;

                    selection.Clear();
                    refreshSelection();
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
            double currentTime = GameClock.CurrentTime;
            double frameTime = GameClock.FrameTime;

            for (int i = 0; i < highlights.Count; i++) highlights[i].SelectObject(selection[i]);
            if (selectedObject.Value != null) cursor.SelectObject(selectedObject.Value);

            if (selectedTool.Value == Tools.Build){
                MapObject mapObject;
                if (selectedObject.Value != null){
                    mapObject = selectedObject.Value;
                    buildThreshold.Value = mapObject.Size;
                    if (up){
                        if (shiftHeld && currentTime - lastSizeTime >= sizeTime) {
                            buildThreshold.Value += new Vector2(0, 1);
                            mapObject.Height = buildThreshold.Value.Y;
                            lastSizeTime = currentTime;
                        }
                        if (!shiftHeld && currentTime - lastMoveTime >= moveTime) {
                            mapObject.Y -= buildThreshold.Value.Y;
                            lastMoveTime = currentTime;
                        }
                    }
                    if (down){
                        if (shiftHeld && currentTime - lastSizeTime >= sizeTime) {
                            buildThreshold.Value -= new Vector2(0, 1);
                            mapObject.Height = buildThreshold.Value.Y;
                            lastSizeTime = currentTime;
                        }
                            if (!shiftHeld && currentTime - lastMoveTime >= moveTime) {
                            mapObject.Y += buildThreshold.Value.Y;
                            lastMoveTime = currentTime;
                        }
                    }
                    if (right){
                        if (shiftHeld && currentTime - lastSizeTime >= sizeTime) {
                            buildThreshold.Value += new Vector2(1, 0);
                            mapObject.Width = buildThreshold.Value.X;
                            lastSizeTime = currentTime;
                        }
                        if (!shiftHeld && currentTime - lastMoveTime >= moveTime) {
                            mapObject.X += buildThreshold.Value.X;
                            lastMoveTime = currentTime;
                        }
                    }
                    if (left){
                        if (shiftHeld && currentTime - lastSizeTime >= sizeTime) {
                            buildThreshold.Value -= new Vector2(1, 0);
                            mapObject.Width = buildThreshold.Value.X;
                            lastSizeTime = currentTime;
                        }
                        if (!shiftHeld && currentTime - lastMoveTime >= moveTime) {
                            mapObject.X -= buildThreshold.Value.X;
                            lastMoveTime = currentTime;
                        }
                    }

                    if (buildThreshold.Value.X < 5){
                        mapObject.Width = 5;
                        buildThreshold.Value = new Vector2(5, buildThreshold.Value.Y);
                    }
                    if (buildThreshold.Value.Y < 5){
                        mapObject.Height = 5;
                        buildThreshold.Value = new Vector2(buildThreshold.Value.X, 5);
                    }
                }
            }
        }
    }
}
