using GentrysQuest.Game;
using GentrysQuest.Game.Graphics;
using osu.Framework.Platform;
using osu.Framework.Screens;

namespace GentrysQuest.Editor
{
    public partial class Editor : GentrysQuestGameBase
    {
        private readonly ScreenStack screens = new();

        protected override void LoadComplete()
        {
            base.LoadComplete();
            Child = screens;
            screens.Push(new MapEditorScreen());
            Add(new GqCursorContainer());
        }

        public override void SetHost(GameHost host)
        {
            base.SetHost(host);
            host.Window.Title = "Gentry's Quest Editor";
        }
    }
}
