using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SharpDX.Direct3D9;
using Sprack;

namespace Sprack
{
    //Bullets shot by the players spaceship.
    public class Bullet
    {        
        public double _x;
        public double _y;
        private double _xVector;
        private double _yVector;
        private double _magnitude;
        private double _unitVectorX;
        private double _unitVectorY;
        private readonly double _baseSpeed = 15.0f;
        private double _currentSpeed;
        public Single _rotation;
        public Vector2 _rotationOrigin = new Vector2(0, 1);
        public Rectangle _bulletBox = new Rectangle();
        private enum State { sleep, woke }
        State _Current = State.sleep;
        public void Behaviour()
        {
            if (_Current == State.woke)
            {
                _x = _x + (_unitVectorX * _currentSpeed);
                _y = _y - (_unitVectorY * _currentSpeed);
                _bulletBox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), 5, 5);
            }
            if (_x > 1000 || _x < 0 && _y > 1000 || _y < 0 && _Current != State.sleep)
            {
                PutToSleep();
            }
        }
        public void Shoot(ref Single shipRotation, ref double shipSpeed, ref double shipX, ref double shipY)
        {
            _x = shipX;
            _y = shipY;
            _rotation = shipRotation;
            _Current = State.woke;
            _currentSpeed = shipSpeed + _baseSpeed;
            _xVector = Math.Sin(_rotation);
            _yVector = Math.Cos(_rotation);
            _magnitude = Math.Sqrt(_xVector * _xVector + _yVector * _yVector);
            _unitVectorX = _xVector / _magnitude;
            _unitVectorY = _yVector / _magnitude;
        }
        public void PutToSleep() //This method is called from the asteroid class if the asteroid detects its own rectangle and the bullets rectangle intesecting.
        {
            _Current = State.sleep;
            _x = -1000;
            _y = 0;
            _bulletBox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), 5, 5);
        }
        
    }
}
