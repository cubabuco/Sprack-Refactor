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
        }
        public void Behaviour() 
        {
            collisonBox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), _height, _width);
            _x = _x + (_unitVectorX * _speed);
            _y = _y - (_unitVectorY * _speed);
        }
        private double newSpeed(double _speed) 
        {
            int firstDigit = randomGenerator.Next(1, 7);
            double secondDigit = randomGenerator.NextDouble();
            _speed = secondDigit + firstDigit;
            return _speed;
        }
    }
}
