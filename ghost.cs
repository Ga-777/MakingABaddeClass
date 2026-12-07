using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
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

        public Rectangle Rect
        {
            get { return _location; }
        }

        public ghost(List<Texture2D> textures, Rectangle location, SpriteEffects direction, float animationSpeed, float seconds)
        {
            _textures = textures;
            _index = 0;
            _speed = Vector2.Zero;
            _location = location;
            _direction = SpriteEffects.None;
            _animationSpeed = 0.2f;
            _seconds = 0;
        }
        public void Update(GameTime gametime,MouseState mouseState)
        {
            
            if (mouseState.X < _location.X)
            {
                _direction = SpriteEffects.FlipHorizontally;
                _speed.X = -1;
				
			}
            else if (mouseState.X > _location.X)
            {
                _direction = SpriteEffects.None;
                _speed.X = 1;
                
			}

            if (mouseState.Y < _location.Y)
			{
				_speed.Y = -1;
			}
			else if (mouseState.Y > _location.Y)
			{
				_speed.Y = 1;
			}



			if (mouseState.LeftButton == ButtonState.Released)
            {
                _speed = Vector2.Zero;
                _index = 0;
                _seconds = 0f;

            }
            else if (_speed != Vector2.Zero)
            {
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
                Color.White,
                0f,
                Vector2.Zero, 
                _direction,
                1f 
            );
        }
    }
}
