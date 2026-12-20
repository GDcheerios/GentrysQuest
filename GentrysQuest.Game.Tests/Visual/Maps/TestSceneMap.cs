using GentrysQuest.Game.Content.Maps;
using GentrysQuest.Game.Location;
using GentrysQuest.Game.Screens;

namespace GentrysQuest.Game.Tests.Visual.Maps
{
    public partial class TestSceneMap : GentrysQuestTestScene
    {
        private Map.MapData mapData = new GentrysClassroom();
        private GameplayScreen gameplayScreen = new GameplayScreen();

        public TestSceneMap()
        {
            TestName = "MapTest";
        }
    }
}
