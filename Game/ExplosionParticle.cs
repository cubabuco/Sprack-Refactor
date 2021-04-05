using System;
using System.Collections.Generic;
using System.Text;
using Sprack;
using Microsoft.Xna.Framework;

namespace Sprack
{
    public class ExplosionParticle
    {
        public Rectangle _collisionBox = new Rectangle();
        private double _x;
        private double _y;
        private double _xVector;
        private double _yVector;
        private double _magnitude;
        private double _unitVectorX;
        private double _unitVectorY;
        private double _speed;
        public Vector2 _rotationOrigin = new Vector2(6,6);
        public Single _rotation;
        private enum State {awake, sleeping }
        private State _currentState;        
        public ExplosionParticle(ref float newRotation) 
        {
            _rotation = newRotation;
            _xVector = Math.Sin(_rotation);
            _yVector = Math.Cos(_rotation);
        }
        public void Behaviour() 
        {
            if (_currentState == State.awake) 
            {
                _magnitude = Math.Sqrt(_xVector * _xVector + _yVector * _yVector);
                _unitVectorX = _xVector / _magnitude;
                _unitVectorY = _yVector / _magnitude;
                _x = _x + (_unitVectorX * _speed);
                _y = _y - (_unitVectorY * _speed);
            }
            else if (_currentState == State.sleeping) 
            {
                
            }
            if (_x > 700 || _y > 700 || _x < 0 || _y > 700) 
            {
                _currentState = State.sleeping;
            }
            _collisionBox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), 12, 12);
        }
        public void Spawn(int sourceX, int sourceY, double sourceSpeed)
        {
            _x = sourceX;
            _y = sourceY;
            _speed = sourceSpeed;
            _currentState = State.awake;
        }

    }
}
