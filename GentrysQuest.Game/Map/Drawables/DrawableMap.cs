using System.Collections.Generic;
using GentrysQuest.Game.Entity.Drawables;
using GentrysQuest.Game.Location;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Primitives;

namespace GentrysQuest.Game.Map.Drawables
{
    public sealed partial class DrawableMap : CompositeDrawable
    {
        public MapData Reference { get; private set; }
        public List<MapObject> Objects { get; private set; } = new();
        public List<DrawableEntity> Npcs { get; private set; } = new();
        protected override bool ComputeIsMaskedAway(RectangleF maskingBounds) => false;

        public DrawableMap()
        {
            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;
        }

        public void Load(MapData mapData)
        {
            Reference = mapData;
            foreach (MapObject existing in Objects.ToArray()) RemoveObject(existing);
            mapData.Npcs.Clear();

            foreach (var mapObject in mapData.Objects) AddObject(MapObject.CreateFromJson(mapObject.ToJson()));
            foreach (DrawableEntity entity in mapData.Npcs) AddNpc(entity);
        }

        public void AddObject(MapObject mapObject)
        {
            Objects.Add(mapObject);
            AddInternal(mapObject);
        }

        public void RemoveObject(MapObject mapObject)
        {
            Objects.Remove(mapObject);
            mapObject.Expire();
        }

        public void AddNpc(DrawableEntity entity)
        {
            Npcs.Add(entity);
            AddInternal(entity);
        }

        public void RemoveNpc(DrawableEntity entity)
        {
            Npcs.Remove(entity);
            entity?.Expire();
        }

        public void Unload()
        {
            foreach (MapObject mapObject in Objects.ToArray()) RemoveObject(mapObject);
            foreach (DrawableEntity entity in Npcs.ToArray()) RemoveNpc(entity);
        }
    }
}
