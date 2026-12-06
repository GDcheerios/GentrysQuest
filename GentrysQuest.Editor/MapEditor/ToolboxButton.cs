using GentrysQuest.Game.Graphics;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Effects;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osuTK;

namespace GentrysQuest.Editor.MapEditor
{
    public partial class ToolboxButton : GqButton
    {
        private const int button_size = 64;
        private const int corner_radius = 10;

        [Resolved]
        private Bindable<Tools> selectedTool { get; set; }

        public Tools Tool { get; init; } = Tools.Select;

        private IconUsage icon;
        private SpriteIcon spriteIcon;
        private SpriteText spriteText;

        [BackgroundDependencyLoader]
        private void load()
        {
            SetAction(() => selectedTool.Value = Tool);
            selectedTool.ValueChanged += tool =>
            {
                spriteIcon.Colour = tool.NewValue == Tool ? Colour4.White : Colour4.Black;
                spriteText.Colour = tool.NewValue == Tool ? Colour4.White : Colour4.Black;
            };

            switch (Tool)
            {
                case Tools.Move:
                    icon = FontAwesome.Solid.ArrowsAlt;
                    break;

                case Tools.Select:
                    icon = FontAwesome.Solid.MousePointer;
                    break;

                case Tools.Build:
                    icon = FontAwesome.Solid.Cube;
                    break;

                case Tools.Delete:
                    icon = FontAwesome.Solid.Trash;
                    break;

                case Tools.Resize:
                    icon = FontAwesome.Solid.Expand;
                    break;

                default:
                    icon = FontAwesome.Solid.QuestionCircle;
                    break;
            }

            selectedTool.ValueChanged += tool =>
            {
                if (selectedTool.Value == Tool) { }
            };

            Size = new Vector2(button_size);
            InternalChildren =
            [
                new Container
                {
                    Masking = true,
                    CornerExponent = 2,
                    CornerRadius = corner_radius,
                    RelativeSizeAxes = Axes.Both,
                    EdgeEffect = new EdgeEffectParameters
                    {
                        Type = EdgeEffectType.Shadow,
                        Offset = new Vector2(0, 1)
                    },
                    Children =
                    [
                        new Box
                        {
                            Colour = Colour4.Gray,
                            RelativeSizeAxes = Axes.Both,
                        },
                        spriteIcon = new SpriteIcon
                        {
                            RelativeSizeAxes = Axes.Both,
                            Size = new Vector2(0.5f),
                            Anchor = Anchor.Centre,
                            Origin = Anchor.Centre,
                            Colour = Colour4.Black,
                            Icon = icon
                        },
                        spriteText = new SpriteText
                        {
                            Text = Tool.ToString(),
                            Colour = Colour4.Black,
                            Font = FontUsage.Default.With(size: button_size / 4),
                            Anchor = Anchor.BottomCentre,
                            Origin = Anchor.BottomCentre,
                        }
                    ]
                }
            ];
        }
    }
}
