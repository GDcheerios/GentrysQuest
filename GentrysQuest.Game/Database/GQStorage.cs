using System.IO;
using GentrysQuest.Game.Map;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Platform;

namespace GentrysQuest.Game.Database
{
    public partial class GqStorage : Component
    {
        [Resolved]
        private Storage storage { get; set; }

        private Storage mapStorage;

        [BackgroundDependencyLoader]
        private void load()
        {
            mapStorage = storage.GetStorageForDirectory("maps");
        }

        public string StreamReadToJson(Stream stream)
        {
            using StreamReader reader = new StreamReader(stream);

            return reader.ReadToEnd();
        }

        public MapData LoadMap(string fileMap)
        {
            using Stream stream = mapStorage.GetStream(fileMap);
            return MapData.LoadJson(StreamReadToJson(stream));
        }

        public void SaveMap(string fileMap, MapData mapData)
        {
            using Stream stream = mapStorage.GetStream(fileMap, FileAccess.Write);
            using StreamWriter writer = new StreamWriter(stream);
            writer.Write(mapData.ToJson());
        }
    }
}
