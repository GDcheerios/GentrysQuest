using GentrysQuest.Game.Location;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osuTK;

namespace GentrysQuest.Editor.MapEditor
{
    public partial class ObjectCursor : CompositeDrawable
    {
        private const int edge_short = 6;
        private const int edge_long = 20;
        private const float padding = 25f;
        private const float transition_time = 100f;
        private const Easing easing = Easing.Out;

        [BackgroundDependencyLoader]
        private void load()
        {
            InternalChildren =
            [
                // top left vertical
                new Box
                {
                    Anchor = Anchor.TopLeft,
                    Origin = Anchor.TopLeft,
                    Colour = Colour4.Black,
                    Size = new Vector2(edge_long, edge_short)
                },
                // top left horizontal
                new Box
                {
                    Anchor = Anchor.TopLeft,
                    Origin = Anchor.TopLeft,
                    Colour = Colour4.Black,
                    Size = new Vector2(edge_short, edge_long)
                },
                // top right vertical
                new Box
                {
                    Anchor = Anchor.TopRight,
                    Origin = Anchor.TopRight,
                    Colour = Colour4.Black,
                    Size = new Vector2(edge_short, edge_long)
                },
                // top right horizontal
                new Box
                {
                    Anchor = Anchor.TopRight,
                    Origin = Anchor.TopRight,
                    Colour = Colour4.Black,
                    Size = new Vector2(edge_long, edge_short)
                },
                // bottom right vertical
                new Box
                {
                    Anchor = Anchor.BottomRight,
                    Origin = Anchor.BottomRight,
                    Colour = Colour4.Black,
                    Size = new Vector2(edge_short, edge_long)
                },
                // bottom right horizontal
                new Box
                {
                    Anchor = Anchor.BottomRight,
                    Origin = Anchor.BottomRight,
                    Colour = Colour4.Black,
                    Size = new Vector2(edge_long, edge_short)
                },
                // bottom left vertical
                new Box
                {
                    Anchor = Anchor.BottomLeft,
                    Origin = Anchor.BottomLeft,
                    Colour = Colour4.Black,
                    Size = new Vector2(edge_short, edge_long)
                },
                // bottom left horizontal
                new Box
                {
                    Anchor = Anchor.BottomLeft,
                    Origin = Anchor.BottomLeft,
                    Colour = Colour4.Black,
                    Size = new Vector2(edge_long, edge_short)
                }
            ];
        }

        public void SelectObject(MapObject obj)
        {
            Show();

            Vector2 topLeft = Parent!.ToLocalSpace(obj.ToScreenSpace(Vector2.Zero));
            Vector2 bottomRight = Parent!.ToLocalSpace(obj.ToScreenSpace(obj.DrawSize));
            Vector2 localSize = bottomRight - topLeft;

            Vector2 paddedSize = localSize + new Vector2(padding);
            Vector2 centeredPos = topLeft - (paddedSize - localSize) / 2f;

            this.MoveTo(centeredPos, transition_time, easing);
            this.ResizeTo(paddedSize, transition_time, easing);
            this.ScaleTo(Vector2.One, transition_time, easing);
        }

        public void DeselectObject() => Hide();
    }
}
