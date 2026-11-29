using osu.Framework.Platform;
using osu.Framework.Screens;

namespace GentrysQuest.Editor
{
    public partial class Editor : osu.Framework.Game
    {
        private ScreenStack screens = new();

        protected override void LoadComplete()
        {
            base.LoadComplete();
            Child = screens;
            screens.Push(new MapEditorScreen());
        }

        public override void SetHost(GameHost host)
        {
            base.SetHost(host);
            host.Window.Title = "Gentry's Quest Editor";
        }
    }
}
