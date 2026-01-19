using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace duck_hunt
{
    enum GameState { Menu, Playing, GameOver, Win }

    public class DuckGame : Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        
        GameState currentState = GameState.Menu;
        
        Texture2D bgTexture;
        Texture2D duck1, duck2, duck3;
        Texture2D crossTexture;
        Texture2D startBtnTexture, exitBtnTexture;

        Rectangle startBtnRect, exitBtnRect;

        SoundEffect shotSound;
        
        List<Duck> ducks = new List<Duck>();
        CrossHair crosshair; 
        
        int score = 0;
        int ammo = 80; 
        MouseState oldMouse;

        public DuckGame()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;
            
            graphics.PreferredBackBufferWidth = 1920;
            graphics.PreferredBackBufferHeight = 1080;
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            
            bgTexture = Content.Load<Texture2D>("BackGround");
            
            duck1 = Content.Load<Texture2D>("kus_1");
            duck2 = Content.Load<Texture2D>("kus_2");
            duck3 = Content.Load<Texture2D>("kus_3");
            Texture2D[] duckFrames = { duck1, duck2, duck3 };

            crossTexture = Content.Load<Texture2D>("cross");
            shotSound = Content.Load<SoundEffect>("shot");
            startBtnTexture = Content.Load<Texture2D>("startbutton");
            exitBtnTexture = Content.Load<Texture2D>("exitbutton");

            int screenW = 1920;
            int scaleDivisor = 4;

            int sW = startBtnTexture.Width / scaleDivisor;
            int sH = startBtnTexture.Height / scaleDivisor;
            startBtnRect = new Rectangle((screenW - sW) / 2, 400, sW, sH);

            int eW = exitBtnTexture.Width / scaleDivisor;
            int eH = exitBtnTexture.Height / scaleDivisor;
            exitBtnRect = new Rectangle((screenW - eW) / 2, 600, eW, eH);

            crosshair = new CrossHair(crossTexture);
            
            for (int i = 0; i < 3; i++)
            {
                ducks.Add(new Duck(duckFrames));
            }
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape)) Exit();
            
            MouseState mouse = Mouse.GetState();
            crosshair.Update();

            if (currentState == GameState.Menu)
            {
                Window.Title = "DUCK HUNT | MENU";

                if (mouse.LeftButton == ButtonState.Pressed && oldMouse.LeftButton == ButtonState.Released)
                {
                    if (startBtnRect.Contains(mouse.Position))
                    {
                        currentState = GameState.Playing;
                    }
                    if (exitBtnRect.Contains(mouse.Position))
                    {
                        Exit();
                    }
                }
            }
            else if (currentState == GameState.Playing)
            {
                Window.Title = $"DUCK HUNT | Score: {score} | Ammo: {ammo} | Hedef: 600";

                if (score >= 600) currentState = GameState.Win;
                else if (ammo <= 0) currentState = GameState.GameOver;

                foreach (var duck in ducks)
                {
                    duck.Update(gameTime);
                }

                if (mouse.LeftButton == ButtonState.Pressed && oldMouse.LeftButton == ButtonState.Released)
                {
                    if (ammo > 0)
                    {
                        ammo--;
                        shotSound.Play(); 
                        
                        foreach (var duck in ducks)
                        {
                            if (duck.Bounds.Intersects(crosshair.Bounds))
                            {
                                duck.Hit(); 
                                score += 10; 
                                break; 
                            }
                        }
                    }
                }
            }
            else
            {
                if (currentState == GameState.Win)
                    Window.Title = "TEBRIKLER! KAZANDINIZ! - CIKMAK ICIN ESC BASIN";
                else
                    Window.Title = "OYUN BITTI (MERMI TUKENDI) - CIKMAK ICIN ESC BASIN";
            }

            oldMouse = mouse;
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            spriteBatch.Begin();

            if (bgTexture != null)
                spriteBatch.Draw(bgTexture, new Rectangle(0, 0, 1920, 1080), Color.White);

            if (currentState == GameState.Menu)
            {
                spriteBatch.Draw(startBtnTexture, startBtnRect, Color.White);
                spriteBatch.Draw(exitBtnTexture, exitBtnRect, Color.White);
            }
            else if (currentState == GameState.Playing)
            {
                foreach (var duck in ducks)
                {
                    duck.Draw(spriteBatch);
                }
            }

            crosshair.Draw(spriteBatch);

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}