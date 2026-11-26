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

        public Rectangle Rect
        {
            get { return _location; }
        }

        public ghost(List<Texture2D> textures, Rectangle location, SpriteEffects direction)
        {
            _textures = textures;
            _index = 0;
            _speed = Vector2.Zero;
            _location = location;
            _direction = SpriteEffects.None;
        }
        public void Update(MouseState mouseState)
        {
            if (mouseState.X < _location.X)
            {
                _direction = SpriteEffects.FlipHorizontally;
            }
            else if (mouseState.X > _location.X)
            {
                _direction = SpriteEffects.None;
            }
        }
        public void draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(
                _textures[0],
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
