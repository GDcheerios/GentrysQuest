using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osuTK;

namespace GentrysQuest.Editor
{
    public partial class Toolbar : CompositeDrawable
    {
        [BackgroundDependencyLoader]
        private void load()
        {
            InternalChildren =
            [
                new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = Colour4.Gray
                },
                new FillFlowContainer
                {
                    Direction = FillDirection.Horizontal,
                    Anchor = Anchor.CentreLeft,
                    Origin = Anchor.CentreLeft,
                    AutoSizeAxes = Axes.Y,
                    Spacing = new Vector2(46, 0),
                    Children =
                    [
                        new SpriteText { Text = "File", Colour = Colour4.Black, Font = FontUsage.Default.With(size: 24), Margin = new MarginPadding { Left = 32 } },
                        new SpriteText { Text = "Edit", Colour = Colour4.Black, Font = FontUsage.Default.With(size: 24) },
                    ]
                }
            ];
        }
    }
}
