using System;
using System.Collections.Generic;
using GentrysQuest.Game.Entity;
using GentrysQuest.Game.Entity.Drawables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Primitives;
using osuTK;

namespace GentrysQuest.Game.Location.Drawables
{
    public sealed partial class DrawableMap : CompositeDrawable
    {
        public Map Reference { get; private set; }
        public List<MapObject> Objects { get; private set; }
        public List<DrawableEntity> Npcs { get; private set; } = new();

        public Action<Vector2> OnMove { get; set; }

        protected override bool ComputeIsMaskedAway(RectangleF maskingBounds) => false;

        public DrawableMap()
        {
            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;
        }

        public void RemoveNpc(DrawableEntity entity)
        {
            Npcs.Remove(entity);
            entity?.Expire();
        }

        public void Move(Vector2 vector)
        {
            OnMove?.Invoke(vector);
            Position += vector;
        }

        public void Load(Map map)
        {
            Reference = map;
            Reference.SetDrawable(this);
            Objects = new();
            map.Objects.Clear();
            map.Npcs.Clear();

            map.Load();

            foreach (var mapObject in map.Objects)
            {
                AddObject(mapObject);
            }

            foreach (DrawableEntity entity in map.Npcs)
            {
                Npcs.Add(entity);
                AddInternal(entity);
            }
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

        public void Unload()
        {
            foreach (MapObject mapObject in Objects)
            {
                HitBoxScene.Remove(mapObject.Collider);
                mapObject.Expire();
            }

            foreach (DrawableEntity entity in Npcs)
            {
                HitBoxScene.Remove(entity.HitBox);
                entity.Expire();
            }

            Objects.Clear();
            Npcs.Clear();
            Reference?.Objects.Clear();
            Reference?.Npcs.Clear();
        }
    }
}
