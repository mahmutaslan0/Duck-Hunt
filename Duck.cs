using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace duck_hunt
{
    public class Duck : GameObject
    {
        private float speed;
        private static Random rnd = new Random();

        private Texture2D[] frames;
        private int currentFrameIndex = 0;
        private float timer = 0f;
        private float interval = 0.25f;

        public Duck(Texture2D[] frames) : base(frames[0], Vector2.Zero)
        {
            this.frames = frames;

            if (frames.Length > 0)
            {
                this.Width = frames[0].Width * 3;
                this.Height = frames[0].Height * 3;
            }
            
            ResetDuck(); 
        }

        public void ResetDuck()
        {
            bool startLeft = rnd.Next(0, 2) == 0;
            int randomY = rnd.Next(50, 600);
            
            float baseSpeed = rnd.Next(5, 15);

            if (startLeft)
            {
                this.Position = new Vector2(-300, randomY);
                this.speed = baseSpeed; 
            }
            else
            {
                this.Position = new Vector2(2200, randomY);
                this.speed = -baseSpeed; 
            }
        }

        public void Update(GameTime gameTime)
        {
            this.Position.X += this.speed;

            if (this.Position.X > 2300 || this.Position.X < -400)
            {
                ResetDuck();
            }

            timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (timer > interval)
            {
                timer = 0f;
                currentFrameIndex++;
                
                if (currentFrameIndex >= frames.Length)
                {
                    currentFrameIndex = 0;
                }
            }
        }

        public void Hit()
        {
            ResetDuck();
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            Texture2D currentTexture = frames[currentFrameIndex];

            if (currentTexture != null)
            {
                SpriteEffects effect = this.speed > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                spriteBatch.Draw(currentTexture, this.Position, null, Color.White, 0f, Vector2.Zero, 3.0f, effect, 0f);
            }
        }
    }
}