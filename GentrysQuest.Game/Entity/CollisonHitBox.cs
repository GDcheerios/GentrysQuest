using GentrysQuest.Game.Entity.Drawables;
using GentrysQuest.Game.Map;
using osu.Framework.Allocation;
using osuTK;

namespace GentrysQuest.Game.Entity
{
    public partial class CollisonHitBox : HitBox
    {
        public CollisonHitBox(DrawableEntity parent)
            : base(parent)
        {
            Size = new Vector2(0.3f);
        }

        public CollisonHitBox(MapObject parent)
            : base(parent)
        {
            Size = new Vector2(1);
        }

        [BackgroundDependencyLoader]
        private void load() => Alpha = 0;
    }
}
