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

        public Camera()
        {
            Focus.ValueChanged += focus =>
            {
                Subjects.ForEach(subject => subject.MoveTo(-focus.NewValue));
            };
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
            Focus.BindTo(subject.FollowPosition);
        }

        public void SetFocus() => FocusPoint = Focus.Value;

        public void SetZoom(float zoom, float duration = 0, Easing easing = Easing.None)
        {
            Zoom = Math.Max(zoom, 0.1f);
            Subjects.ForEach(subject => subject.ScaleTo(Zoom, duration, easing));
        }

        public void ZoomIn(float zoom = 0.1f, float duration = 0, Easing easing = Easing.None)
        {
            SetZoom(Zoom + zoom, duration, easing);
        }

        public void ZoomOut(float zoom = 0.1f, float duration = 0, Easing easing = Easing.None)
        {
            SetZoom(Zoom - zoom, duration, easing);
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            Name = "Camera";
        }
    }
}
