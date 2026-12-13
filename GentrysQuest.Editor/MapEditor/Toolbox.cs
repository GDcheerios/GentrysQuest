using GentrysQuest.Game.Location;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osuTK;

namespace GentrysQuest.Editor.MapEditor
{
    public partial class Toolbox : CompositeDrawable
    {
        [Resolved]
        private MapObject mapObjectPreset { get; set; }

        private MapObjectPropertiesMenu mapProperties = new();

        [BackgroundDependencyLoader]
        private void load()
        {
            Masking = true;
            CornerExponent = 2;
            CornerRadius = 6;
            InternalChildren =
            [
                new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = Colour4.Gray
                },
                new FillFlowContainer
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Spacing = new Vector2(0, 5),
                    Direction = FillDirection.Vertical,
                    Children =
                    [
                        new Container
                        {
                            RelativeSizeAxes = Axes.X,
                            Size = new Vector2(1, 46),
                            Children =
                            [
                                new SpriteText
                                {
                                    Text = "Toolbox",
                                    Colour = Colour4.Black,
                                    Font = FontUsage.Default.With(size: 36),
                                    Anchor = Anchor.Centre,
                                    Origin = Anchor.Centre
                                },
                                new Box
                                {
                                    RelativeSizeAxes = Axes.X,
                                    Anchor = Anchor.BottomLeft,
                                    Origin = Anchor.BottomLeft,
                                    Size = new Vector2(1, 3),
                                    Colour = Colour4.Black
                                }
                            ]
                        },
                        new Container
                        {
                            RelativeSizeAxes = Axes.X,
                            Size = new Vector2(1, 156),
                            Child = new Container
                            {
                                RelativeSizeAxes = Axes.Both,
                                Size = new Vector2(0.85f, 1),
                                Anchor = Anchor.TopCentre,
                                Origin = Anchor.TopCentre,
                                Masking = true,
                                CornerExponent = 2,
                                CornerRadius = 6,
                                Children =
                                [
                                    new Box
                                    {
                                        RelativeSizeAxes = Axes.Both,
                                        Colour = Colour4.DarkGray
                                    },
                                    new GridContainer
                                    {
                                        RelativeSizeAxes = Axes.Both,
                                        Anchor = Anchor.Centre,
                                        Origin = Anchor.Centre,
                                        Height = 0.95f,
                                        RowDimensions =
                                        [
                                            new Dimension(GridSizeMode.AutoSize),
                                            new Dimension(GridSizeMode.AutoSize)
                                        ],
                                        Content = new Drawable[][]
                                        {
                                            new Drawable[]
                                            {
                                                new ToolboxButton { Tool = Tools.Select, Anchor = Anchor.Centre, Origin = Anchor.Centre },
                                                new ToolboxButton { Tool = Tools.Move, Anchor = Anchor.Centre, Origin = Anchor.Centre },
                                                new ToolboxButton { Tool = Tools.Resize, Anchor = Anchor.Centre, Origin = Anchor.Centre },
                                                null
                                            },
                                            new Drawable[]
                                            {
                                                new ToolboxButton { Tool = Tools.Build, Anchor = Anchor.Centre, Origin = Anchor.Centre },
                                                new ToolboxButton { Tool = Tools.Delete, Anchor = Anchor.Centre, Origin = Anchor.Centre },
                                                null, null
                                            }
                                        }
                                    }
                                ],
                            }
                        },
                        mapProperties = new MapObjectPropertiesMenu
                        {
                            RelativeSizeAxes = Axes.X,
                            Size = new Vector2(0.95f, 500)
                        }
                    ]
                }
            ];

            mapProperties.LoadObjectProperties(mapObjectPreset);
        }

        public bool ContainsPointer(Vector2 screenPosition) => ReceivePositionalInputAt(screenPosition);
    }
}
