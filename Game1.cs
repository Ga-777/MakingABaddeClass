using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
//By Gavin.A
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

        float animationSpeed;
        float seconds;

        Random random;

        List<ghost> ghosts;

        Rectangle marioRect;

		Texture2D marioTexture;

        SoundEffectInstance houseMusic;

        bool isBooVisible = true;


      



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
            random = new Random();
            ghosts = new List<ghost>();

            base.Initialize();
            for (int i = 0; i < 20; i++)
            {
                int x = random.Next(800);
                int y = random.Next(600);

                int randomSize = random.Next(20, 60); 
                int randomSpeed = random.Next(1, 5);
                



					Rectangle ghostrect = new Rectangle(x, y, randomSize, randomSize);

                ghosts.Add(new ghost(ghostTextures, ghostrect, SpriteEffects.None, animationSpeed, seconds, randomSpeed));
				ghost1 = (new ghost(ghostTextures, new Rectangle(100, 100, 40, 40), SpriteEffects.None, animationSpeed, seconds, randomSpeed));


			}
            
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            titleBackground = Content.Load<Texture2D>("background/haunted-title");
            houseBackground = Content.Load<Texture2D>("background/haunted-background");
            endBackground = Content.Load<Texture2D>("background/haunted-end-screen");

			houseMusic = Content.Load<SoundEffect>("music/28. Haunted House").CreateInstance();

			// Initialize the List<Texture2D> and add the texture
			ghostTextures = new List<Texture2D>
                {
                    Content.Load<Texture2D>("boo/boo-stopped"),
                    Content.Load<Texture2D>("boo/boo-move-1"),
                    Content.Load<Texture2D>("boo/boo-move-2"),
                    Content.Load<Texture2D>("boo/boo-move-3"),
                    Content.Load<Texture2D>("boo/boo-move-4"),
                    Content.Load<Texture2D>("boo/boo-move-5"),
                    Content.Load<Texture2D>("boo/boo-move-6"),
                    Content.Load<Texture2D>("boo/boo-move-7"),
                    Content.Load<Texture2D>("boo/boo-move-8")
                    
                };
			marioTexture = Content.Load<Texture2D>("mario/mario");
		}

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
			
			mouseState = Mouse.GetState();
			ghost1.Update(gameTime, mouseState);
			marioRect = new Rectangle(mouseState.X, mouseState.Y, marioTexture.Width, marioTexture.Height);
			if (screen == Screen.Title)
            {
                if (Keyboard.GetState().IsKeyDown(Keys.Enter))
                {
                    screen = Screen.House;
                }
            }
            else if (screen == Screen.House)
            {
                ghost1.Update(gameTime, mouseState);
                if (ghost1.Rect.Contains(mouseState.Position))
                {
                    screen = Screen.End;
                }
				foreach (ghost g in ghosts)
				{
					g.Update(gameTime, mouseState);
					if (g.Rect.Contains(mouseState.Position))
					{
						screen = Screen.End;
					}
				}
			}
            

            if (screen == Screen.End)
			{
				IsMouseVisible = true;
				if (Keyboard.GetState().IsKeyDown(Keys.Enter))
				{
					screen = Screen.Title;
				}
			}
			else
			{
				IsMouseVisible = false;
			}
            if (screen == Screen.House)
			{
				if (houseMusic.State != SoundState.Playing)
				{
					houseMusic.Play();
				}
			}
			else
			{
				if (houseMusic.State == SoundState.Playing)
				{
					houseMusic.Stop();
				}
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
				_spriteBatch.Draw(marioTexture, marioRect, Color.White);
			}
            else if (screen == Screen.House)
            {
                _spriteBatch.Draw(houseBackground, window, Color.White);

                _spriteBatch.Draw(marioTexture, marioRect, Color.White);

				ghost1.draw(_spriteBatch);
				foreach (ghost g in ghosts)
				{
					g.draw(_spriteBatch);
				}

			}
            else
            {
                _spriteBatch.Draw(endBackground, window, Color.White);
            }
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
