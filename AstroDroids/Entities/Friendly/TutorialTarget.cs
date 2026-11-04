using AstroDroids.Graphics;
using AstroDroids.Managers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AstroDroids.Entities.Friendly
{
    public class TutorialTarget : Enemy
    {
        Texture2D texture;

        public TutorialTarget() : base(Vector2.Zero, 10)
        {
            IsNeutral = true;
            CanSpawnFirepower = false;

            Score = 100;
            texture = TextureManager.Get("Tutorial/Target");

            AddCircleCollider(Vector2.Zero, 32f);
        }

        public override void Update(GameTime gameTime)
        {
            if (PathManager != null)
            {
                PathManager.Update(gameTime);
                Transform.Position = PathManager.Position;
            }
            else
            {

            }
        }

        public override void Draw(GameTime gameTime)
        {
            Screen.spriteBatch.Draw(texture, position: new Vector2(Transform.Position.X, Transform.Position.Y), null, Color.White, 0f, new Vector2(texture.Width / 2, texture.Height / 2), 1f, SpriteEffects.None, 0f);
        }

        public override void Push(Vector2 direction)
        {

        }

        public override void ApplySpawnData(IEnemySpawnData spawnData)
        {

        }
    }
}
