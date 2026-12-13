using System;
using System.Collections.Generic;
using GentrysQuest.Game.Entity.Drawables;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osuTK;

namespace GentrysQuest.Game.Graphics
{
    public partial class Camera : Component
    {
        /// <summary>
        /// The subjects in this camera's "focus".
        /// </summary>
        public List<Drawable> Subjects = [];

        /// <summary>
        /// The zoom level of the camera.
        /// </summary>
        public float Zoom { get; private set; } = 1;

        /// <summary>Fractional change per step. 0.1 increases zoom by 10%.</summary>
        public float ZoomStep
        {
            get => zoomStep;
            set => zoomStep = float.IsFinite(value) && value >= 0 ? value : throw new ArgumentOutOfRangeException(nameof(value));
        }

        private float zoomStep = 0.1f;
        private float minZoom = 0.1f;
        private float maxZoom = float.MaxValue;

        public float MinZoom
        {
            get => minZoom;
            set
            {
                if (!(value > 0 && value <= maxZoom))
                    throw new ArgumentOutOfRangeException(nameof(value));

                minZoom = value;
                if (Zoom < value || currentZoom.Value < value)
                    SetZoom(Zoom);
            }
        }

        public float MaxZoom
        {
            get => maxZoom;
            set
            {
                if (!float.IsFinite(value) || !(value >= minZoom))
                    throw new ArgumentOutOfRangeException(nameof(value));

                maxZoom = value;
                if (Zoom > value || currentZoom.Value > value)
                    SetZoom(Zoom);
            }
        }

        /// <summary>
        /// The location of the camera.
        /// </summary>
        public Bindable<Vector2> Focus = new(Vector2.Zero);

        /// <summary>
        /// A point in time to handle movement.
        /// </summary>
        /// <returns></returns>
        public Vector2 FocusPoint = Vector2.Zero;

        private DrawableEntity? cameraSubject;
        private readonly Bindable<float> currentZoom = new(1);

        public Camera()
        {
            Focus.ValueChanged += _ => updatePositions();
            currentZoom.ValueChanged += zoom =>
            {
                foreach (var subject in Subjects)
                    subject.Scale = new Vector2(zoom.NewValue);

                updatePositions();
            };
        }

        private void updatePositions()
        {
            var offset = -Focus.Value * currentZoom.Value;
            foreach (var subject in Subjects)
                subject.Position = offset;
        }

        public void Move(Vector2 pos, float duration = 0, Easing easing = Easing.None)
        {
            this.TransformBindableTo(Focus, pos, duration, easing);
        }

        public void Shift(Vector2 delta) => Move(FocusPoint - delta);

        public void SetCameraSubject(DrawableEntity subject)
        {
            if (cameraSubject != null)
            {
                cameraSubject.IsCameraSubject = false;
                Focus.UnbindFrom(cameraSubject.FollowPosition);
            }

            if (subject.IsCameraSubject)
                return;

            subject.IsCameraSubject = true;
            cameraSubject = subject;
            Focus.BindTo(subject.FollowPosition);
        }

        public void SetFocus() => FocusPoint = Focus.Value;

        public void SetZoom(float zoom, float duration = 0, Easing easing = Easing.None)
        {
            Zoom = Math.Clamp(zoom, MinZoom, MaxZoom);
            this.TransformBindableTo(currentZoom, Zoom, duration, easing);
            cameraSubject?.ScaleTo(Zoom, duration, easing);
        }

        public void ZoomIn(float? zoom = null, float duration = 0, Easing easing = Easing.None)
        {
            SetZoom(Zoom * (1 + (zoom ?? ZoomStep)), duration, easing);
        }

        public void ZoomOut(float? zoom = null, float duration = 0, Easing easing = Easing.None)
        {
            SetZoom(Zoom / (1 + (zoom ?? ZoomStep)), duration, easing);
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            Name = "Camera";
        }
    }
}
