using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osuTK;


namespace GentrysQuest.Editor.MapEditor
{
    public partial class ObjectCursor : CompositeDrawable
    {
        private const int edge_short = 20;
        private const int edge_long = 60;


        public ObjectCursor()
        {
        }


        [BackgroundDependencyLoader]
        private void load()
        {
            InternalChildren =
            [
                // top left vertical
                new Box{
                    Anchor=Anchor.TopLeft,
                    Origin=Anchor.TopLeft,
                    Size=new Vector2(edge_long, edge_short)
                },
                // top left horizontal
                new Box{
                    Anchor=Anchor.TopLeft,
                    Origin=Anchor.TopLeft,
                    Size=new Vector2(edge_short, edge_long)
                },
                // top right vertical
                new Box{
                    Anchor=Anchor.TopRight,
                    Origin=Anchor.TopRight,
                    Size=new Vector2(edge_short, edge_long)
                },
                // top right horizontal
                new Box{
                    Anchor=Anchor.TopRight,
                    Origin=Anchor.TopRight,
                    Size=new Vector2(edge_long, edge_short)
                },
                // bottom right vertical
                new Box{
                    Anchor=Anchor.BottomRight,
                    Origin=Anchor.BottomRight,
                    Size=new Vector2(edge_short, edge_long)
                },
                // bottom right horizontal
                new Box{
                    Anchor=Anchor.BottomRight,
                    Origin=Anchor.BottomRight,
                    Size=new Vector2(edge_long, edge_short)
                },
                // bottom left vertical
                new Box{
                    Anchor=Anchor.BottomLeft,
                    Origin=Anchor.BottomLeft,
                    Size=new Vector2(edge_short, edge_long)
                },
                // bottom left horizontal
                new Box{
                    Anchor=Anchor.BottomLeft,
                    Origin=Anchor.BottomLeft,
                    Size=new Vector2(edge_long, edge_short)
                }
            ];
        }
    }
}
