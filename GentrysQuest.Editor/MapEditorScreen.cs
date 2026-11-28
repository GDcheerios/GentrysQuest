using GentrysQuest.Editor.MapEditor;
using GentrysQuest.Game.Graphics;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Screens;
using osuTK;

namespace GentrysQuest.Editor
{
    public partial class MapEditorScreen : Screen
    {
        private const float menu_height = 0.5f;
        private const float menu_width = 0.2f;

        private readonly AssetBrowser assetBrowser;
        private readonly MapObjectPropertiesMenu propertiesMenu;

        public MapEditorScreen()
        {
            assetBrowser = new AssetBrowser
            {
                RelativeSizeAxes = Axes.Both,
                RelativePositionAxes = Axes.Both,
                Size = new Vector2(menu_width, menu_height),
                Position = new Vector2(-1, 0),
                Anchor = Anchor.CentreLeft,
                Origin = Anchor.CentreLeft,
            };

            propertiesMenu = new MapObjectPropertiesMenu
            {
                RelativeSizeAxes = Axes.Both,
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
                assetBrowser,
                propertiesMenu
            ];
        }
    }
}
