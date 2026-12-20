using GentrysQuest.Game.Entity;
using GentrysQuest.Game.Graphics;
using GentrysQuest.Game.Map;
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

        private readonly BasicDropdown<string> affiliation = new()
        {
            Items = Enum.GetNames<AffiliationType>(),
            RelativeSizeAxes = Axes.X,
        };

        private MapObject[] targets = [];
        private readonly SpriteText heading = new();
        private readonly SpriteText colourLabel = new();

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
                                heading,
                                new SpriteText { Text = "Name" },
                                objectNameDrawable,
                                filled,
                                colourLabel,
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
                if (targets.Length == 0) return;
                objectNameDrawable.PlaceholderText = "Map Object";
                edit(obj => obj.Name = change.NewValue);
            });
            bindInteger(health, (obj, value) => obj.Health = value);
            bindInteger(hardness, (obj, value) => obj.Hardness = value);
            fillColour.Current.BindValueChanged(change =>
            {
                if (targets.Length == 0) return;
                colourLabel.Text = "Fill color";
                edit(obj => obj.FillColour = change.NewValue);
            });
            bindFlag(filled, "Filled", (obj, value) => obj.Filled = value);
            bindFlag(collision, "Collision enabled", (obj, value) => obj.CollisionEnabled = value);
            bindFlag(reactive, "Reactive", (obj, value) => obj.Reactive = value);
            affiliation.Current.BindValueChanged(change =>
            {
                if (Enum.TryParse<AffiliationType>(change.NewValue, out var value))
                    edit(obj => obj.Affiliation = value);
            });
        }

        private void edit(Action<MapObject> apply)
        {
            foreach (var obj in targets)
            {
                apply(obj);
                obj.UpdateComponents();
            }
        }

        private void bindFlag(BasicCheckbox box, string label, Action<MapObject, bool> apply)
        {
            box.Current.BindValueChanged(change =>
            {
                if (targets.Length == 0) return;
                box.LabelText = label;
                edit(obj => apply(obj, change.NewValue));
            });
        }

        private void bindInteger(GqTextBox textBox, Action<MapObject, int> apply)
        {
            textBox.Current.BindValueChanged(change =>
            {
                if (targets.Length == 0) return;
                bool valid = int.TryParse(change.NewValue, out int value);
                textBox.Colour = valid ? Colour4.White : Colour4.Salmon;
                if (!valid) return;
                textBox.PlaceholderText = string.Empty;
                edit(obj => apply(obj, value));
            });
        }

        public bool ContainsPointer(Vector2 screenPosition) =>
            targets.Length > 0 && ReceivePositionalInputAt(screenPosition);

        public void HideProperties()
        {
            targets = [];
            this.MoveToX(1, transitionDuration);
        }

        public void ShowProperties() => this.MoveToX(0, transitionDuration);

        public void LoadObjectProperties(params MapObject[] objects)
        {
            if (objects.Length == 0)
            {
                HideProperties();
                return;
            }

            targets = [];
            var first = objects[0];
            heading.Text = objects.Length > 1 ? $"{objects.Length} objects selected" : "Object properties";

            void loadText(GqTextBox box, Func<MapObject, string> read, string placeholder = "")
            {
                string value = read(first);
                bool mixed = objects.Any(obj => read(obj) != value);
                box.PlaceholderText = mixed ? "Mixed" : placeholder;
                box.Text = mixed ? string.Empty : value;
                box.Colour = Colour4.White;
            }

            void loadFlag(BasicCheckbox box, string label, Func<MapObject, bool> read)
            {
                bool mixed = objects.Any(obj => read(obj) != read(first));
                box.Current.Value = !mixed && read(first);
                box.LabelText = mixed ? $"{label} (mixed)" : label;
            }

            loadText(objectNameDrawable, obj => obj.Name ?? string.Empty, "Map Object");
            loadText(health, obj => obj.Health.ToString());
            loadText(hardness, obj => obj.Hardness.ToString());
            loadFlag(filled, "Filled", obj => obj.Filled);
            loadFlag(collision, "Collision enabled", obj => obj.CollisionEnabled);
            loadFlag(reactive, "Reactive", obj => obj.Reactive);
            fillColour.Current.Value = first.FillColour;
            colourLabel.Text = objects.Any(obj => !obj.FillColour.Equals(first.FillColour))
                ? "Fill color (mixed)" : "Fill color";
            bool mixedTeam = objects.Any(obj => obj.Affiliation != first.Affiliation);
            string[] teams = Enum.GetNames<AffiliationType>();
            affiliation.Items = mixedTeam ? teams.Prepend("Mixed") : teams;
            affiliation.Current.Value = mixedTeam ? "Mixed" : first.Affiliation.ToString();
            targets = objects;
        }
    }
}
