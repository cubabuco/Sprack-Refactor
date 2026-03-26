using System;
using Microsoft.Xna.Framework;

namespace Sprack.Game
{
    //Bullets shot by the players spaceship.
    public class Bullet : Sprite
    {
        public override Rectangle Shape => BulletShape;

        private static readonly Rectangle BulletShape =
            new Rectangle(9, 0, 1, 3);
        public override Rectangle HitBox =>
            new Rectangle(Convert.ToInt32(XPosition), Convert.ToInt32(YPosition), 5, 5);

        public override Vector2 RotationOrigin => RotationOriginSpin;

        private static readonly Vector2 RotationOriginSpin =
            new Vector2(0, 1);

        private double _xVector;
        private double _yVector;
        private double _magnitude;
        private double _unitVectorX;
        private double _unitVectorY;
        private readonly double _baseSpeed = 15.0f;
        private double _currentSpeed;

        private State _current = State.dead;

        public void Behaviour()
        {
            if (_current == State.alive)
            {
                XPosition += _unitVectorX * _currentSpeed;
                YPosition -= _unitVectorY * _currentSpeed;
            }
            if (XPosition > 700 || XPosition < 0 && YPosition > 700 || YPosition < 0 && _current != State.dead)
            {
                PutToSleep();
            }
        }

        public void Shoot(Single shipRotation, ref double shipSpeed, double shipX, double shipY)
        {
            XPosition = shipX;
            YPosition = shipY;
            Rotation = shipRotation;
            _current = State.alive;
            _currentSpeed = shipSpeed + _baseSpeed;
            _xVector = Math.Sin(Rotation);
            _yVector = Math.Cos(Rotation);
            _magnitude = Math.Sqrt(_xVector * _xVector + _yVector * _yVector);
            _unitVectorX = _xVector / _magnitude;
            _unitVectorY = _yVector / _magnitude;
        }

        public void PutToSleep() //This method is called from the asteroid class if the asteroid detects its own rectangle and the bullets rectangle intersecting.
        {
            _current = State.dead;
            XPosition = -1000;
            YPosition = 0;
        }
    }
}