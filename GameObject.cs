using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace duck_hunt
{
    public class GameObject
    {
        protected Texture2D texture;
        public Vector2 Position;
        public int Width { get; set; }
        public int Height { get; set; }

        public GameObject(Texture2D texture, Vector2 position)
        {
            this.texture = texture;
            this.Position = position;
            
            if (this.texture != null)
            {
                this.Width = this.texture.Width;
                this.Height = this.texture.Height;
            }
        }

        public virtual void Draw(SpriteBatch spriteBatch)
        {
            if (this.texture != null)
                spriteBatch.Draw(this.texture, this.Position, Color.White);
        }

        public Rectangle Bounds
        {
            get
            {
                return new Rectangle((int)this.Position.X, (int)this.Position.Y, this.Width, this.Height);
            }
        }
    }
}