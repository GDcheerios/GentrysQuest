using System;
using GentrysQuest.Game.Entity;
using JetBrains.Annotations;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;

namespace GentrysQuest.Game.Location
{
    public partial class MapObject : CompositeDrawable
    {
        public EventHandler OnTouchEvent { get; set; } = null;
        public int Health { get; set; } = 10000;
        public int Hardness { get; set; } = 1;
        public bool Filled { get; set; } = true;

        /// <summary>
        /// If the MapObject has collisions
        /// </summary>
        public bool CollisionEnabled { get; set; }

        /// <summary>
        /// If the MapObject reacts to touches.
        /// </summary>
        public bool Reactive { get; set; } = false;

        [CanBeNull]
        public CollisonHitBox Collider { get; set; }

        public IntersectingHitBox IntersectingHitBox { get; set; }

        public AffiliationType Affiliation = AffiliationType.None;

        [BackgroundDependencyLoader]
        private void load()
        {
            if (Filled)
            {
                AddInternal(new Box
                {
                    RelativeSizeAxes = Axes.Both,
                });
            }

            if (Reactive) AddInternal(IntersectingHitBox = new IntersectingHitBox(this));
            if (CollisionEnabled) AddInternal(Collider = new CollisonHitBox(this));
        }
    }
}
