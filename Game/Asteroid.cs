using System;
using System.Collections.Generic;
using System.Text;
using Sprack;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework; 

namespace Sprack
{
    class Asteroid
    {
        public double _x;
        public double _y;
        private enum size {small, big };
        size _currentSize;
        private int _width;
        private int _height;
        public Rectangle collisonBox;
        public double _speed;
        public Single _rotation;
        public Vector2 _rotationOrigin;
        private double _unitVectorX;
        private double _unitVectorY;
        private Random randomGenerator;
        public void Spawn() 
        {
            newSpeed(_speed);
            double xVector;
            double yVector;
            double magnitude;
            xVector = Math.Sin(_rotation);
            yVector = Math.Cos(_rotation);
            magnitude = Math.Sqrt(xVector * xVector + yVector * yVector);
            _unitVectorX = xVector / magnitude;
            _unitVectorY = yVector / magnitude;
            if (_currentSize == size.big) 
            {
                _height = 64;
                _width = 64;
            }
            else if(_currentSize == size.small) 
            {
                _height = 40;
                _width = 40;
            }
        }
        public void Behaviour(ref Bullet[] bullets) 
        {
            collisonBox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), _height, _width);
            _x = _x + (_unitVectorX * _speed);
            _y = _y - (_unitVectorY * _speed);
            foreach (Bullet bullet in bullets) 
            {
                if (collisonBox.Intersects(bullet._bulletBox)) 
                {
                    bullet.PutToSleep();
                    Explode();
                }
            }
        }
        private double newSpeed(double _speed) 
        {
            int firstDigit = randomGenerator.Next(1, 7);
            double secondDigit = randomGenerator.NextDouble();
            _speed = secondDigit + firstDigit;
            return _speed;
        }
        private void Explode() 
        {
            //Todo, make explosion logic.
            //Should i make a new class for small asteroids or make this class spawn two identical smaller asteroids when it explodes. If the latter, how? (Does this class need to have an array containing itself, as its own member? ; No it cant that would make create a paradox, loop, recrusion thingy. duh)
        }
    }
}
