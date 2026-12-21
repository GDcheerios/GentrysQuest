using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Logging;
using osuTK;
using osuTK.Graphics;

namespace GentrysQuest.Editor.MapEditor
{
    public partial class Grid :  CompositeDrawable
    {

        public Grid()
        {
            RelativeSizeAxes = Axes.Both;
            Masking = true;
        }

        public void SetSize(Vector2 size)
        {
            ClearInternal(true);

            int width = (int)DrawSize.X;
            int height = (int)DrawSize.Y;

            int rows = (int)(height / size.Y);
            int columns = (int)(width / size.X);

            Logger.Log($"size: {size}/{DrawSize} rows: {rows}, columns: {columns}");

            for (int i = 0; i < rows; i++)
            {
                AddInternal(new Box{
                    RelativeSizeAxes = Axes.X,
                    Colour = Colour4.Black,
                    Size = Vector2.One,
                    Alpha = 0.5f,
                    Y = i * size.Y
                });
            }

            for (int i = 0; i < columns; i++)
            {
                AddInternal(new Box{
                    RelativeSizeAxes = Axes.Y,
                    Colour = Colour4.Black,
                    Size = Vector2.One,
                    Alpha = 0.5f,
                    X = i * size.X
                });
            }
        }
    }
}
