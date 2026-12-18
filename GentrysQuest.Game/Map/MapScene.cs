using System.Collections.Generic;
using System.Linq;
using GentrysQuest.Game.Entity;
using GentrysQuest.Game.Entity.Drawables;
using GentrysQuest.Game.Graphics;
using GentrysQuest.Game.Graphics.TextStyles;
using GentrysQuest.Game.Map.Drawables;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Logging;
using osuTK;

namespace GentrysQuest.Game.Map
{
    /// <summary>
    /// A scene that handles map navigation and gameplay.
    /// </summary>
    public partial class MapScene : Container
    {
        private DrawablePlayableEntity player;
        private readonly List<DrawableEnemyEntity> enemies = [];
        private readonly List<Projectile> projectiles = new();

        private readonly DrawableMap map = new();
        private LocationText locationText;

        [Resolved]
        private Camera gameCamera { get; set; }

        /// <summary>
        /// Determines if in the editor for extra behaviors and permissions.
        /// </summary>
        private readonly bool editMode;

        public MapScene(bool editMode = false) => this.editMode = editMode;

        public void MoveCamera(Vector2 position, double duration = 0, float zoom = 1, Easing easing = Easing.None)
        {
            map.MoveTo(position, duration, easing);
            map.ScaleTo(map.Scale * zoom, duration, easing);
            // enemies.ForEach(e =>
            // {
            //     e.Position += -direction * value;
            //     e.FocusedPosition += -direction * value;
            // });
            // projectiles.ForEach(p => p.Position += -direction * value);
        }

        public void AddPlayer(DrawablePlayableEntity player)
        {
            this.player = player;

            AddInternal(player);
            gameCamera.SetCameraSubject(player);
        }

        public DrawablePlayableEntity GetPlayer() => player;

        public void RemovePlayer(DrawablePlayableEntity player)
        {
            player?.Expire();
            this.player = null;
        }

        public void AddEnemy(DrawableEnemyEntity enemyEntity)
        {
            enemies.Add(enemyEntity);
            AddInternal(enemyEntity);
            if (player != null) enemyEntity.FollowEntity(player);
            enemyEntity.GetBase().OnDeath += () => RemoveEnemy(enemyEntity);
        }

        public void RemoveEnemy(DrawableEnemyEntity enemyEntity)
        {
            enemies.Remove(enemyEntity);
            enemyEntity?.Expire();
        }

        private void removeNpc(DrawableEntity npc) => map.RemoveNpc(npc);
        public void RemoveNpc(DrawableEntity npc) => removeNpc(npc);
        public void RemoveNpc(int index) => removeNpc(map.Npcs[index]);
        public DrawableEntity GetNpc(int index) => map.Npcs[index];
        public DrawableEntity GetNpc(string name) => map.Npcs.FirstOrDefault(n => n.GetBase().Name == name);

        /// <summary>
        /// Load a map
        /// </summary>
        public void LoadMap(MapData mapDataInfo)
        {
            Logger.Log($"Loading map {mapDataInfo.Objects.Count}");
            map.Load(mapDataInfo);

            if (!editMode)
            {
                foreach (MapObject mapObject in map.Objects)
                    mapObject.Properties.Hide();
            }

            Scheduler.Add(_ =>
            {
                AddInternal(locationText = new LocationText(mapDataInfo.Name));
                gameCamera.Subjects.Add(map);
            }, 1);
        }

        public void UnloadMap()
        {
            foreach (DrawableEnemyEntity enemy in enemies.ToList())
                RemoveEnemy(enemy);

            foreach (Projectile projectile in projectiles.ToList())
            {
                RemoveInternal(projectile, true);
                removeProjectile(projectile);
            }

            map.Unload();

            if (locationText != null) RemoveInternal(locationText, true);
            if (player != null) RemovePlayer(player);

            locationText = null;

            Scheduler.Add(_ => gameCamera.Subjects.Remove(map), 1);
        }

        public DrawableMap GetMap() => map;

        private void removeProjectile(Projectile projectile) => projectiles.Remove(projectile);

        [BackgroundDependencyLoader]
        private void load()
        {
            RelativeSizeAxes = Axes.Both;
            AddInternal(map);
        }

        protected override void Update()
        {
            base.Update();

            if (player != null)
            {
                foreach (Projectile projectile in player.QueuedProjectiles.ToList())
                {
                    projectile.ShootFrom(player);
                    player.QueuedProjectiles.Remove(projectile);
                    projectiles.Add(projectile);
                    AddInternal(projectile);
                    Scheduler.AddDelayed(() =>
                    {
                        projectile.Expire();
                        HitBoxScene.Remove(projectile.HitBox);
                        removeProjectile(projectile);
                    }, projectile.Lifetime);
                }
            }

            foreach (DrawableEnemyEntity enemy in enemies)
            {
                // transferParticles(enemy);

                foreach (Projectile projectile in enemy.QueuedProjectiles.ToList())
                {
                    projectile.ShootFrom(enemy);
                    projectiles.Add(projectile);
                    AddInternal(projectile);
                    enemy.QueuedProjectiles.Remove(projectile);
                    Scheduler.AddDelayed(() =>
                    {
                        projectile.Expire();
                        HitBoxScene.Remove(projectile.HitBox);
                        removeProjectile(projectile);
                    }, projectile.Lifetime);
                }
            }
        }
    }
}
