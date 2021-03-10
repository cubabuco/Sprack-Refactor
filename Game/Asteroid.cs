using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using Sprack;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework; 

namespace Sprack
{
    public class Asteroid
    {
        public double _x = 0;
        public double _y = -100000;
        public enum State {dead, alive, hit  };
        public State _currentState;
        private int _width = 64;
        private int _height = 64;
        public Rectangle _collisionBox;
        public double _speed;
        private Single _rotation;
        public Single _spinning;        //Used to create the effect of the asteroid spinning, in the draw method.
        private float _spinningSpeed;   
        public Vector2 _rotationOrigin = new Vector2(8, 8);
        private double _unitVectorX;
        private double _unitVectorY;
        private Random randomGenerator = new Random();
        public void Spawn() 
        {
            _currentState = State.alive;
            _x = randomGenerator.Next(100, 900);
            _y = randomGenerator.Next(100, 900);
            _rotation = Convert.ToSingle(randomGenerator.NextDouble()) + randomGenerator.Next(1, 6);
            _speed = Convert.ToDouble(randomGenerator.NextDouble() + randomGenerator.Next(0, 2));
            double xVector;
            double yVector;
            double magnitude;
            xVector = Math.Sin(_rotation);
            yVector = Math.Cos(_rotation);
            magnitude = Math.Sqrt(xVector * xVector + yVector * yVector);
            _unitVectorX = xVector / magnitude;
            _unitVectorY = yVector / magnitude;
            if (randomGenerator.Next(0, 10)>= 5) 
            {
                _spinningSpeed = Convert.ToSingle((randomGenerator.NextDouble() / 100)*(-1));
            }
            else
            {
                _spinningSpeed = Convert.ToSingle(randomGenerator.NextDouble() / 100);
            }
        }
        public void Behaviour(ref Bullet[] bullets) 
        {
            _collisionBox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), _height, _width);
            _spinning += _spinningSpeed;
            _x = _x + (_unitVectorX * _speed);
            _y = _y - (_unitVectorY * _speed);
            CheckCollision(ref bullets);
        }        
        private void Explode() 
        {
            //TODO: Make dthe asteorid teleport in two smaller asteroids, add to player score, and make snow particles.
            Reset();
        }
        private void Reset() 
        {
            _currentState = State.dead;
            _x = 0;
            _y = -1000;
            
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
    }
}
