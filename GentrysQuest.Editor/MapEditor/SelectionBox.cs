using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osuTK.Graphics;

namespace GentrysQuest.Editor.MapEditor
{
    public partial class SelectionBox : CompositeDrawable
    {
        [BackgroundDependencyLoader]
        private void load()
        {
            InternalChildren =
            [
                new Container
                {
                    Masking = true,
                    RelativeSizeAxes = Axes.Both,
                    BorderColour = Color4.White,
                    BorderThickness = 4,
                    Colour = new Colour4(1, 1, 1, 0.5f),
                    Child = new Box
                    {
                        RelativeSizeAxes = Axes.Both,
                        Colour = new Colour4(0.5f, 0.5f, 0.5f, 0.5f)
                    }
                }
            ];
        }
    }
}
