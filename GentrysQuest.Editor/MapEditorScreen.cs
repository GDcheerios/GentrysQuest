using GentrysQuest.Editor.MapEditor;
using GentrysQuest.Game.Graphics;
using GentrysQuest.Game.Location;
using JetBrains.Annotations;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Input.Events;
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

        [Cached]
        private Bindable<Tools> selectedTool = new();

        private Bindable<MapObject?> selectedObject = new();

        private readonly Toolbar toolbar;
        private readonly Toolbox toolbox;
        private readonly MapObjectPropertiesMenu propertiesMenu;
        private readonly MapScene mapScene;

        private readonly Bindable<Vector2> focusPosition = new();

        public MapEditorScreen()
        {
            mapScene = new MapScene(true)
            {
                RelativeSizeAxes = Axes.Both,
                RelativePositionAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre
            };

            toolbar = new Toolbar
            {
                RelativeSizeAxes = Axes.X,
                Size = new Vector2(1, 36),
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
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            InternalChildren =
            [
                new GqBackground(),
                mapScene,
                toolbar,
                toolbox,
                propertiesMenu
            ];

            mapScene.FocusCamera(focusPosition);
        }

        protected override bool OnKeyDown(KeyDownEvent e)
        {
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
            }
        }
    }
}
