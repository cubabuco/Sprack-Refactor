using System;
using Microsoft.Xna.Framework;

namespace Sprack.Game
{
    public class Ufo : Sprite
    {
        private readonly Sprite _ship;
        public override Rectangle Shape => 
            Draw(_ship.XPosition, _ship.YPosition);
        public override Rectangle HitBox =>
            new Rectangle(Convert.ToInt32(XPosition), Convert.ToInt32(YPosition), 64, 64);

        public override Vector2 RotationOrigin => RotationOriginSpin;

        private static readonly Vector2 RotationOriginSpin =
            new Vector2(0, 4);

        public Ufo(Sprite ship)
        {
            XPosition = -100;
            YPosition = -100;
            _ship = ship;
            for (int i = 0; i < Rockets.Length; i++)
            {
                Rocket rocket = new Rocket();
                Rockets[i] = rocket;
            }
        }

        public Rocket[] Rockets = new Rocket[4];
        private readonly Random _random = new Random();
        private const double XAccelerationAmount = 0.05f;
        private double _xSpeed;
        private const int SpriteWidth = 16;
        private const int SpriteHeight = 16;


        public State CurrentState = State.dead;
        
        private int _ticksSinceTeleport;
        
        public void Spawn()
        {
            YPosition = _random.Next(75, 625);
            XPosition = -64;
            CurrentState = State.alive;
        }
        
        public void Behaviour(Bullet[] bullets, double shipX, double shipY)
        {
            Movement(shipX);
        }
        
        private Rectangle Draw(double shipX, double shipY)
        {
            if (shipX > XPosition + 8)
            {
                if (shipY < YPosition + 8)
                {
                    return new Rectangle(32, 105, SpriteWidth, SpriteHeight);
                }

                return new Rectangle(0, 105, SpriteWidth, SpriteHeight);
            }

            if (shipY < YPosition + 8)
            {
                return new Rectangle(48, 105, SpriteWidth, SpriteHeight);
            }

            return new Rectangle(16, 105, SpriteWidth, SpriteHeight);
        }
        
        private void Movement(double shipX)
        {
            if (shipX > XPosition)
            {
                if (_xSpeed < 3.5f)
                {
                    _xSpeed += XAccelerationAmount;
                }
            }
            else if (shipX < XPosition)
            {
                if (_xSpeed > -3.5f)
                {
                    _xSpeed -= XAccelerationAmount;
                }
            }
            XPosition += _xSpeed;
            Teleport();
            _ticksSinceTeleport++;
        }

        private void Teleport()
        {
            if (_ticksSinceTeleport > 60)
            {
                if (XPosition > 700)
                {
                    XPosition = -64;
                    _ticksSinceTeleport = 0;
                }
                else if (XPosition + 64 < 0)
                {
                    XPosition = 700;
                    _ticksSinceTeleport = 0;
                }
            }
        }
    }
}
