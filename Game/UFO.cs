using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;

namespace Sprack
{
    public class UFO
    {
        public Rocket[] rockets = new Rocket[4];
        Random random = new Random();
        public double _x, _y;
        public Rectangle _rectangle;
        private int _spriteWidth, _spriteHeight;
        public Rectangle _drawRectangle;
        public enum State { aliveLeft, aliveRight, dead}
        public State CurrentState = State.dead;
        public void Spawn() 
        {
            _y = random.Next(75, 625);
            _x = 100;
        }
        public void Behaviour(Bullet[] bullets, double shipX, double shipY) 
        {
            if (shipX > _x) 
            {
                _x += 50;
            }
            Draw(shipX, shipY);
            _drawRectangle = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), 64, 64);
        }
        private void Shoot(double shipX, double shipY) 
        {
            Single rocketRotation = (Convert.ToSingle(_x - shipX / _y - shipY));
        }
        private void Die() { }
        private void Draw(double shipX, double shipY) 
        {
            if (shipX > _x) 
            {
                if (shipY < _y) 
                {
                    _drawRectangle = new Rectangle(33, 105, _spriteWidth, _spriteHeight );
                }
                else 
                {
                    _drawRectangle = new Rectangle(0, 105, _spriteWidth, _spriteHeight);
                }
            }
            else 
            {
                if (shipY < _y)
                {
                    _drawRectangle = new Rectangle(48, 105, _spriteWidth, _spriteHeight);
                }
                else
                {
                    _drawRectangle = new Rectangle(16, 105, _spriteWidth, _spriteHeight);
                }
            }
        }
    }
}
