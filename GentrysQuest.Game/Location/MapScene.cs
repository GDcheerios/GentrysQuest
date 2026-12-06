using System.Collections.Generic;
using System.Linq;
using GentrysQuest.Game.Entity;
using GentrysQuest.Game.Entity.Drawables;
using GentrysQuest.Game.Graphics.TextStyles;
using GentrysQuest.Game.Location.Drawables;
using GentrysQuest.Game.Utils;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osuTK;

namespace GentrysQuest.Game.Location
{
    public partial class MapScene : Container
    {
        private DrawablePlayableEntity player;
        private readonly List<DrawableEnemyEntity> enemies = [];
        private readonly List<Projectile> projectiles = new();

        private readonly DrawableMap map = new();
        private LocationText locationText;

        private readonly Bindable<Vector2> cameraLocation = new();

        /// <summary>
        /// Determines if in the editor for extra behaviors and permissions.
        /// </summary>
        private readonly bool editMode;

        public MapScene(bool editMode = false)
        {
            this.editMode = editMode;
            cameraLocation.ValueChanged += e => { moveCamera(e.OldValue - e.NewValue, 1); };
        }

        private void moveCamera(Vector2 direction, double speed)
        {
            var value = (float)(GameClock.FrameTime * speed);
            map.Move(-direction * value);
            // enemies.ForEach(e =>
            // {
            //     e.Position += -direction * value;
            //     e.FocusedPosition += -direction * value;
            // });
            // projectiles.ForEach(p => p.Position += -direction * value);
        }

        public void FocusCamera(Bindable<Vector2> cameraFocus) => cameraLocation.BindTo(cameraFocus);

        public void AddPlayer(DrawablePlayableEntity player)
        {
            this.player = player;

            foreach (DrawableEnemyEntity enemy in enemies) enemy.FollowEntity(player);
            AddInternal(player);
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

        public Vector2 GetSpawnPoint() => -map.Reference.SpawnPoint;

        /// <summary>
        /// Load a map
        /// </summary>
        public void LoadMap(Map mapInfo)
        {
            // TODO: load from json
            map.Load(mapInfo);
            map.Position = GetSpawnPoint();

            Scheduler.Add(_ => AddInternal(locationText = new LocationText(mapInfo.Name)), 1);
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
