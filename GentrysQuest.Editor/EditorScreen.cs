using GentrysQuest.Game.Graphics;
using osu.Framework.Allocation;
using osu.Framework.Graphics.Containers;

namespace GentrysQuest.Editor
{
    public partial class EditorScreen : CompositeDrawable
    {
        private readonly MainGqButton mapEditorButton;

        private MapEditorScreen? mapEditor;

        public EditorScreen()
        {
            mapEditorButton = new MainGqButton("Map Editor")
            {
                Action = loadMapEditor,
            };
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            InternalChildren =
            [
                new FillFlowContainer
                {
                    Direction = FillDirection.Vertical,
                    Children =
                    [
                        mapEditorButton
                    ]
                }
            ];
        }

        private void loadMapEditor() => LoadComponentAsync(mapEditor = new MapEditorScreen(), AddInternal);
    }
}
