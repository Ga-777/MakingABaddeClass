using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace MakingABaddeClass
{
    enum Screen
    {
        Title,
        House,
        End
    }
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Screen screen;
        Rectangle window;

        ghost ghost1;

        List<Texture2D> ghostTextures; 

        Texture2D titleBackground, houseBackground, endBackground;

        MouseState mouseState;
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 500;
            _graphics.ApplyChanges();

            base.Initialize();

            ghost1 = new ghost(ghostTextures, new Rectangle(150, 250, 40, 40), SpriteEffects.None); 
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            titleBackground = Content.Load<Texture2D>("background/haunted-title");
            houseBackground = Content.Load<Texture2D>("background/haunted-background");
            endBackground = Content.Load<Texture2D>("background/haunted-end-screen");

            // Initialize the List<Texture2D> and add the texture
            ghostTextures = new List<Texture2D>
                {
                    Content.Load<Texture2D>("boo/boo-move-1")
                };
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            mouseState = Mouse.GetState();
            ghost1.Update(mouseState);
            if (Keyboard.GetState().IsKeyDown(Keys.Enter))
            {
                screen = Screen.House;
            }
            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();
            if (screen == Screen.Title)
            {
                _spriteBatch.Draw(titleBackground, window, Color.White);
            }
            if (screen == Screen.House)
            {
                _spriteBatch.Draw(houseBackground, window, Color.White);
                ghost1.draw(_spriteBatch);
            }
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
