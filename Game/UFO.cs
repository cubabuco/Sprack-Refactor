using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using Microsoft.Xna.Framework;

namespace Sprack
{
    public class UFO
    {
        public UFO() 
        {
            for (int i = 0; i < 4; i++) 
            {
                Rocket rocket = new Rocket();
                rockets[i] = rocket;
            }
        }
        public Rocket[] rockets = new Rocket[4];
        Random random = new Random();
        public double _x = -100, _y = -100;
        private double _xAccelerationAmount = 0.05f;
        private double _xSpeed;
        public Rectangle _rectangle;
        private int _spriteWidth = 16, _spriteHeight = 16;
        public Rectangle _drawRectangle;
        public enum State { aliveLeft, aliveRight, dead}
        public State CurrentState = State.dead;
        private int frame = 0;
        private int ticksSinceTeleport;
        public void Spawn() 
        {
            _y = random.Next(75, 625);
            _x = -64;           
            CurrentState = State.aliveLeft;
        }
        public void Behaviour(Bullet[] bullets, double shipX, double shipY) 
        {
            frame++;
            Movement(shipX);
            Draw(shipX, shipY);
            _rectangle = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), 64, 64);
            
        }
        private void Shoot(double shipX, double shipY) 
        {
            Single rocketRotation = (Convert.ToSingle(_x - shipX / _y - shipY));
        }
        private void Die() 
        {
            CurrentState = State.dead;
        }
        private void Draw(double shipX, double shipY) 
        {
            if (shipX > _x + 8) 
            {
                if (shipY < _y + 8 ) 
                {
                    _drawRectangle = new Rectangle(32, 105, _spriteWidth, _spriteHeight );
                }
                else 
                {
                    _drawRectangle = new Rectangle(0, 105, _spriteWidth, _spriteHeight);
                }
            }
            else 
            {
                if (shipY < _y + 8)
                {
                    _drawRectangle = new Rectangle(48, 105, _spriteWidth, _spriteHeight);
                }
                else
                {
                    _drawRectangle = new Rectangle(16, 105, _spriteWidth, _spriteHeight);
                }
            }           
        }
        private void Movement(double shipX) 
        {
            if (shipX > _x) 
            {
                if (_xSpeed < 3.5f) 
                {
                    _xSpeed += _xAccelerationAmount;
                }
            }
            else if (shipX < _x) 
            {
                if (_xSpeed > -3.5f) 
                {
                    _xSpeed -= _xAccelerationAmount;
                }
            }
            _x += _xSpeed;
            Teleport();
            ticksSinceTeleport++;            
        }
        private void Teleport() 
        {
            if (ticksSinceTeleport > 60) 
            {
                if (_x > 700)
                {
                    _x = -64;
                    ticksSinceTeleport = 0;
                }
                else if (_x + 64 < 0)
                {
                    _x = 700;
                    ticksSinceTeleport = 0;
                }

            }
        }
    }
}
