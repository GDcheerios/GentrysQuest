using GentrysQuest.Game.Map;
using osu.Framework.Allocation;
using osuTK;

namespace GentrysQuest.Game.Entity
{
    /// <summary>
    /// Map objects need a HitBox to determine if something is inside.
    /// </summary>
    public partial class IntersectingHitBox : HitBox
    {
        public IntersectingHitBox(MapObject parent)
            : base(parent)
        {
            Size = Vector2.One;
        }

        [BackgroundDependencyLoader]
        private void load() => Alpha = 0;
    }
}
