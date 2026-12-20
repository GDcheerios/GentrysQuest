using System;
using GentrysQuest.Game.Entity;
using JetBrains.Annotations;
using Newtonsoft.Json;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osuTK;

namespace GentrysQuest.Game.Map
{
    [JsonObject(MemberSerialization.OptIn)]
    public partial class MapObject : CompositeDrawable
    {
        public EventHandler OnTouchEvent { get; set; } = null;

        [JsonProperty]
        public int Health { get; set; } = 10000;

        [JsonProperty]
        public int Hardness { get; set; } = 1;

        [JsonProperty]
        public bool Filled { get; set; } = true;

        [JsonIgnore]
        public Colour4 FillColour { get; set; } = Colour4.White;

        [JsonProperty("FillColour")]
        private string fillColourHex
        {
            get => FillColour.ToHex();
            set => FillColour = Colour4.FromHex(value);
        }

        /// <summary>
        /// If the MapObject has collisions
        /// </summary>
        [JsonProperty]
        public bool CollisionEnabled { get; set; }

        /// <summary>
        /// If the MapObject reacts to touches.
        /// </summary>
        [JsonProperty]
        public bool Reactive { get; set; } = false;

        [JsonIgnore]
        [CanBeNull]
        public CollisonHitBox Collider { get; set; }

        [JsonIgnore]
        public IntersectingHitBox IntersectingHitBox { get; set; }

        [JsonProperty]
        public AffiliationType Affiliation = AffiliationType.None;

        [JsonProperty]
        public new Vector2 Position
        {
            get => base.Position;
            set => base.Position = value;
        }

        [JsonProperty]
        public new Vector2 Size
        {
            get => base.Size;
            set => base.Size = value;
        }

        [JsonProperty]
        public new Anchor Anchor
        {
            get => base.Anchor;
            set => base.Anchor = value;
        }

        [JsonProperty]
        public new Anchor Origin
        {
            get => base.Origin;
            set => base.Origin = value;
        }

        [JsonProperty]
        public new float Rotation
        {
            get => base.Rotation;
            set => base.Rotation = value;
        }

        [JsonIgnore]
        public new Colour4 Colour;

        [JsonProperty("Colour")]
        private string colourHex
        {
            get => FillColour.ToHex();
            set => FillColour = Colour4.FromHex(value);
        }

        [JsonProperty]
        public new string Name;

        [JsonProperty]
        public new float Alpha
        {
            get => base.Alpha;
            set => base.Alpha = value;
        }

        [JsonProperty]
        public new float Depth
        {
            get => base.Depth;
            set => base.Depth = value;
        }

        [JsonIgnore]
        private Box fill;

        [JsonIgnore]
        public Container Properties = new()
        {
            RelativeSizeAxes = Axes.Both,
        };

        [BackgroundDependencyLoader]
        private void load()
        {
            AddInternal(Properties);
            UpdateComponents();
        }

        public void UpdateComponents()
        {
            Properties.Clear();

            Properties.Add(new Container
            {
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                RelativeSizeAxes = Axes.X,
                Child = new SpriteText
                {
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                    Text = Name,
                    Font = FontUsage.Default.With(size: 28)
                }
            });

            if (CollisionEnabled)
            {
                Properties.Add(new SpriteIcon
                {
                    Anchor = Anchor.TopLeft,
                    Origin = Anchor.TopLeft,
                    Size = new Vector2(16),
                    Icon = FontAwesome.Solid.Stop
                });
            }

            if (Filled && fill == null)
            {
                AddInternal(fill = new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Depth = 1,
                });
            }
            else if (!Filled && fill != null)
            {
                RemoveInternal(fill, true);
                fill = null;
            }

            if (fill != null)
                fill.Colour = FillColour;

            if (IntersectingHitBox != null && (!Reactive || IntersectingHitBox.Affiliation != Affiliation))
            {
                HitBoxScene.Remove(IntersectingHitBox);
                RemoveInternal(IntersectingHitBox, true);
                IntersectingHitBox = null;
            }

            if (Collider != null && (!CollisionEnabled || Collider.Affiliation != Affiliation))
            {
                HitBoxScene.Remove(Collider);
                RemoveInternal(Collider, true);
                Collider = null;
            }

            if (Reactive && IntersectingHitBox == null)
                AddInternal(IntersectingHitBox = new IntersectingHitBox(this));

            if (CollisionEnabled && Collider == null)
                AddInternal(Collider = new CollisonHitBox(this));
        }

        public string ToJson() => JsonConvert.SerializeObject(this, Formatting.None);

        public void FromJson(string json)
        {
            JsonConvert.PopulateObject(json, this);
            UpdateComponents();
        }

        public static MapObject CreateFromJson(string json)
        {
            MapObject mapObject = new();
            mapObject.FromJson(json);
            return mapObject;
        }

        public MapObject Create() => CreateFromJson(ToJson());
    }
}
