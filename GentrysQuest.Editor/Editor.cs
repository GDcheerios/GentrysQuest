using GentrysQuest.Game;
using GentrysQuest.Game.Content.Characters;
using GentrysQuest.Game.Content.Weapons;
using GentrysQuest.Game.Graphics;
using GentrysQuest.Game.Users;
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
            GuestUser editorUser = new GuestUser();
            editorUser.Name = "Editor User";
            TestCharacter character = new TestCharacter(5);
            editorUser.EquippedCharacter = character;
            editorUser.AddItem(character);
            editorUser.AddItem(new Sword());
            user.Value = editorUser;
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
