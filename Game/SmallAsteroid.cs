using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Sprack;

namespace Sprack
{
    class SmallAsteroid
    {
        private double _x;
        private double _y;
        private double _speed;
        private Single _rotation;
        public Vector2 _rotationOrigin = new Vector2(4, 4);
        public Single _spinning;
        private float _spinningSpeed;
        private int _width;
        private int _height;
        public Rectangle _collisionBox;
        private double _unitVectorX;
        private double _unitVectorY;
        private Random randomGenerator = new Random();
        public void Spawn(double x, double y) 
        {
            _x = x;
            _y = y;
            _rotation = Convert.ToSingle(randomGenerator.NextDouble()) + randomGenerator.Next(1, 6);
            _speed = Convert.ToDouble(randomGenerator.NextDouble() + randomGenerator.Next(2, 6));
            double xVector;
            double yVector;
            double magnitude;
            xVector = Math.Sin(_rotation);
            yVector = Math.Cos(_rotation);
            magnitude = Math.Sqrt(xVector * xVector + yVector * yVector);
            _unitVectorX = xVector / magnitude;
            _unitVectorY = yVector / magnitude;
            if (randomGenerator.Next(0, 10) >= 5)
            {
                _spinningSpeed = Convert.ToSingle((randomGenerator.NextDouble() / 100) * (-1));
            }
            else
            {
                _spinningSpeed = Convert.ToSingle(randomGenerator.NextDouble() / 100);
            }
        }
        public void Behaviour(ref Bullet[] bullets) 
        {
            _collisionBox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), _width, _height);

        }
        private void CheckCollision(ref Bullet[] bullets) 
        {
            foreach (Bullet bullet in bullets)
            {
                if (_collisionBox.Intersects(bullet._bulletBox))
                {
                    bullet.PutToSleep();
                    Explode();
                }
            }
        }
        private void Explode() 
        {
            //Teleport in snow particles that spin and travel in random directions before disappearing.
            //And teleport this asteroid of screen and add to the players score.
        }

    }
}
