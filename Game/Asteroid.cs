using System;
using Microsoft.Xna.Framework;

namespace Sprack.Game
{
    public class Asteroid : Sprite
    {
        public override Rectangle Shape => AstroidShape;

        private static readonly Rectangle AstroidShape =
            new Rectangle(0, 8, 16, 16);
        public override Rectangle HitBox =>
            new Rectangle(Convert.ToInt32(XPosition), Convert.ToInt32(YPosition), BoxHeight, BoxWidth);

        public override Vector2 RotationOrigin => RotationOriginSpin;

        private static readonly Vector2 RotationOriginSpin =
            new Vector2(4, 4);

        public Asteroid()
        {
            YPosition = -1000;
        }

        
        public State CurrentState;
        private const int BoxWidth = 64;
        private const int BoxHeight = 64;
        private int _tickSinceLastTeleport;
        private double _speed;
        private Single _rotation;

        private double _unitVectorX;
        private double _unitVectorY;
        private readonly Random _randomGenerator = new Random();
        public Explosion Explosion = new Explosion();
        public bool WasAlivePreviousFrame;

        public void Spawn(double shipX, double shipY) //To prevent the asteroids from spawning on top of or really close to the ship, the spawn method has to know where the ship is
        {                                             //TODO: Solve the problem mentioned above.
            CurrentState = State.alive;

            if (_randomGenerator.Next(0, 10) < 5)
            {
                XPosition = shipX + _randomGenerator.Next(100, 300);
            }
            else
            {
                XPosition = shipX - _randomGenerator.Next(100, 300);
            }
            YPosition = shipY + _randomGenerator.Next(100, 300);
            _rotation = Convert.ToSingle(_randomGenerator.NextDouble()) + _randomGenerator.Next(1, 6);
            _speed = Convert.ToDouble(_randomGenerator.NextDouble() + _randomGenerator.Next(1, 2));
            var xVector = Math.Sin(_rotation);
            var yVector = Math.Cos(_rotation);
            var magnitude = Math.Sqrt(xVector * xVector + yVector * yVector);
            _unitVectorX = xVector / magnitude;
            _unitVectorY = yVector / magnitude;
        }

        public void Behaviour(ref Bullet[] bullets)
        {
            if (WasAlivePreviousFrame && CurrentState == State.dead)
            {
                WasAlivePreviousFrame = false;
            }
            _tickSinceLastTeleport++;
            XPosition += _unitVectorX * _speed;
            YPosition -= _unitVectorY * _speed;
            CheckCollision(ref bullets);
            Explosion.Behaviour();
        }

        private void Explode()
        {
            Explosion.Start(XPosition, YPosition);
            Reset();
        }

        public void Reset()
        {
            CurrentState = State.dead;
            WasAlivePreviousFrame = true;
            XPosition = 0;
            YPosition = -1000;
        }

        private void CheckCollision(ref Bullet[] bullets)
        {
            foreach (Bullet bullet in bullets)
            {
                if (HitBox.Intersects(bullet.HitBox))
                {
                    bullet.PutToSleep();
                    Explode();
                }
            }

            if (CurrentState == State.alive)
            {
                if (_tickSinceLastTeleport > 60)
                {
                    if (XPosition < -46)
                    {
                        XPosition = 732;
                        _tickSinceLastTeleport = 0;
                    }
                    else if (XPosition > 746)
                    {
                        XPosition = -32;
                        _tickSinceLastTeleport = 0;
                    }
                    if (YPosition < -46)
                    {
                        YPosition = 732;
                        _tickSinceLastTeleport = 0;
                    }
                    else if (YPosition > 746)
                    {
                        YPosition = -32;
                        _tickSinceLastTeleport = 0;
                    }
                }
            }
        }
    }
}
