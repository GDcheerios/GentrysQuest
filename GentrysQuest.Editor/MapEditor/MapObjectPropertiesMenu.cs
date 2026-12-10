using GentrysQuest.Game.Entity;
using GentrysQuest.Game.Graphics;
using GentrysQuest.Game.Location;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.UserInterface;
using osuTK;

namespace GentrysQuest.Editor.MapEditor
{
    public partial class MapObjectPropertiesMenu : CompositeDrawable
    {
        private const float transitionDuration = 100f;

        private readonly GqTextBox objectNameDrawable = new() { PlaceholderText = "Map Object" };
        private readonly GqTextBox health = new();
        private readonly GqTextBox hardness = new();

        private readonly BasicColourPicker fillColour = new()
        {
            Width = 240,
            Scale = new Vector2(0.6f),
        };

        private readonly BasicCheckbox filled = new() { LabelText = "Filled" };
        private readonly BasicCheckbox collision = new() { LabelText = "Collision enabled" };
        private readonly BasicCheckbox reactive = new() { LabelText = "Reactive" };

        private readonly BasicDropdown<AffiliationType> affiliation = new()
        {
            Items = Enum.GetValues<AffiliationType>(),
            RelativeSizeAxes = Axes.X,
        };

        private MapObject? selectedMapObject;

        public bool IsEditingName
        {
            get
            {
                if (GetContainingInputManager()?.FocusedDrawable is not TextBox textBox)
                    return false;

                for (Drawable? parent = textBox.Parent; parent != null; parent = parent.Parent)
                {
                    if (parent == this)
                        return true;
                }

                return false;
            }
        }

        public MapObjectPropertiesMenu()
        {
            foreach (GqTextBox textBox in new[] { objectNameDrawable, health, hardness })
            {
                textBox.RelativeSizeAxes = Axes.X;
                textBox.Height = 40;
            }

            InternalChild = new Container
            {
                RelativeSizeAxes = Axes.Both,
                Masking = true,
                CornerExponent = 2,
                CornerRadius = 5,
                Children =
                [
                    new Box
                    {
                        RelativeSizeAxes = Axes.Both,
                        Colour = Colour4.Gray,
                    },
                    new BasicScrollContainer
                    {
                        RelativeSizeAxes = Axes.Both,
                        Child = new FillFlowContainer
                        {
                            RelativeSizeAxes = Axes.X,
                            AutoSizeAxes = Axes.Y,
                            Direction = FillDirection.Vertical,
                            Padding = new MarginPadding(10),
                            Spacing = new Vector2(0, 8),
                            Children =
                            [
                                new SpriteText { Text = "Name" },
                                objectNameDrawable,
                                filled,
                                new SpriteText { Text = "Fill color" },
                                fillColour,
                                new SpriteText { Text = "Health" },
                                health,
                                new SpriteText { Text = "Hardness" },
                                hardness,
                                collision,
                                reactive,
                                new SpriteText { Text = "Affiliation" },
                                affiliation,
                            ],
                        },
                    },
                ],
            };

            objectNameDrawable.Current.BindValueChanged(change =>
            {
                if (selectedMapObject != null)
                    selectedMapObject.Name = change.NewValue;
            });
            bindInteger(health, (obj, value) => obj.Health = value);
            bindInteger(hardness, (obj, value) => obj.Hardness = value);
            fillColour.Current.BindValueChanged(change =>
            {
                if (selectedMapObject != null)
                    selectedMapObject.FillColour = change.NewValue;
            });
            filled.Current.BindValueChanged(change =>
            {
                if (selectedMapObject != null)
                    selectedMapObject.Filled = change.NewValue;
            });
            collision.Current.BindValueChanged(change =>
            {
                if (selectedMapObject != null)
                    selectedMapObject.CollisionEnabled = change.NewValue;
            });
            reactive.Current.BindValueChanged(change =>
            {
                if (selectedMapObject != null)
                    selectedMapObject.Reactive = change.NewValue;
            });
            affiliation.Current.BindValueChanged(change =>
            {
                if (selectedMapObject != null)
                    selectedMapObject.Affiliation = change.NewValue;
            });
        }

        private void bindInteger(GqTextBox textBox, Action<MapObject, int> apply)
        {
            textBox.Current.BindValueChanged(change =>
            {
                bool valid = int.TryParse(change.NewValue, out int value);
                textBox.Colour = valid ? Colour4.White : Colour4.Salmon;
                if (valid && selectedMapObject != null)
                    apply(selectedMapObject, value);
            });
        }

        public bool ContainsPointer(Vector2 screenPosition) =>
            selectedMapObject != null && ReceivePositionalInputAt(screenPosition);

        public void HideProperties()
        {
            selectedMapObject = null;
            this.MoveToX(1, transitionDuration);
        }

        public void ShowProperties() => this.MoveToX(0, transitionDuration);

        public void LoadObjectProperties(MapObject mapObject)
        {
            selectedMapObject = null;
            objectNameDrawable.Text = mapObject.Name ?? string.Empty;
            health.Text = mapObject.Health.ToString();
            hardness.Text = mapObject.Hardness.ToString();
            filled.Current.Value = mapObject.Filled;
            fillColour.Current.Value = mapObject.FillColour;
            collision.Current.Value = mapObject.CollisionEnabled;
            reactive.Current.Value = mapObject.Reactive;
            affiliation.Current.Value = mapObject.Affiliation;
            selectedMapObject = mapObject;
        }
    }
}
