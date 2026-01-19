using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace duck_hunt
{
    public class CrossHair : GameObject
    {
        public CrossHair(Texture2D texture) : base(texture, Vector2.Zero)
        {
        }

        public void Update()
        {
            MouseState mouse = Mouse.GetState();
            this.Position = new Vector2(mouse.X - (this.Width / 2), mouse.Y - (this.Height / 2));
        }
    }
}