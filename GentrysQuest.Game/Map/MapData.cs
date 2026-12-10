using System.Collections.Generic;
using GentrysQuest.Game.Entity.Drawables;
using GentrysQuest.Game.Location;
using Newtonsoft.Json;

namespace GentrysQuest.Game.Map
{
    public class MapData
    {
        public string Name { get; protected set; }
        public List<DrawableEntity> Npcs = [];
        public List<MapObject> Objects = [];

        public string ToJson() => JsonConvert.SerializeObject(this);

        public static MapData LoadJson(string json) => JsonConvert.DeserializeObject<MapData>(json);
    }
}
