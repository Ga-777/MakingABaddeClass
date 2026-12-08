using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;





namespace MakingABaddeClass
{
    public class ghost
    {
        private Rectangle _location;
        private Vector2 _speed;
        private List<Texture2D> _textures;
        private int _index;
        private SpriteEffects _direction;

        private float _animationSpeed;
        private float _seconds;

        private int _randomSpeed;

        private float _opacity;

		public Rectangle Rect
        {
            get { return _location; }
        }

        public ghost(List<Texture2D> textures, Rectangle location, SpriteEffects direction, float animationSpeed, float seconds, int randomSpeed)
        {
            _textures = textures;
            _index = 0;
            _speed = Vector2.Zero;
            _location = location;
            _direction = SpriteEffects.None;
            _animationSpeed = 0.2f;
            _seconds = 0;
            _randomSpeed = randomSpeed;
			_opacity = 1f; // Default opacity to 1

		}
        public void Update(GameTime gametime,MouseState mouseState)
        {
			


			if (mouseState.X < _location.X)
            {
                _direction = SpriteEffects.FlipHorizontally;
                _speed.X = -_randomSpeed;
				
			}
            else if (mouseState.X > _location.X)
            {
                _direction = SpriteEffects.None;
                _speed.X = _randomSpeed;
                
			}

            if (mouseState.Y < _location.Y)
			{
				_speed.Y = -_randomSpeed;
			}
			else if (mouseState.Y > _location.Y)
			{
				_speed.Y = _randomSpeed;
			}



			if (mouseState.LeftButton == ButtonState.Released)
            {
                _speed = Vector2.Zero;
                _index = 0;
                _seconds = 0f;
                _opacity = 0.3f;

            }
            else if (_speed != Vector2.Zero)
            {
				_opacity = 1f;
				_seconds += (float)gametime.ElapsedGameTime.TotalSeconds;
                if (_seconds > _animationSpeed)
                {
                    _seconds = 0f;
                    _index++;
                    if (_index >= _textures.Count)
                    {
                        _index = 1;
                    }
                
                
                
                }
            
            
            
            }
                _location.Offset(_speed);






        }
        public void draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(
                _textures[_index],
                _location,
                null,
                Color.White * _opacity,
                0f,
                Vector2.Zero, 
                _direction,
                1f 
            );
        }
    }
}
