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
        private int _boxWidth = 64;
        private int _boxHeight = 64;
        public Rectangle _collisionBox;
        private int _tickSinceLastTeleport;
        public double _speed;
        private Single _rotation;
        public Single _spinning;        //Used to create the effect of the asteroid spinning, in the draw method.
        private float _spinningSpeed;   
        public Vector2 _rotationOrigin = new Vector2(4, 4 );
        private double _unitVectorX;
        private double _unitVectorY;
        private Random randomGenerator = new Random();
        public Explosion _explosion = new Explosion();
        public bool _wasAlivePreviousFrame;
        public void Spawn(double shipX, double shipY) //To prevent the asteroids from spawning on top of or really close to the ship, the spawn method has to know where the ship is
        {                                             //TODO: Solve the problem mentioned above.
            _currentState = State.alive;
            
            if (randomGenerator.Next(0, 10) < 5) 
            {
                _x = shipX + randomGenerator.Next(100, 300);
            }
            else 
            {
                _x = shipX - randomGenerator.Next(100, 300);
            }
            _y = shipY + randomGenerator.Next(100, 300);
            _rotation = Convert.ToSingle(randomGenerator.NextDouble()) + randomGenerator.Next(1, 6);
            _speed = Convert.ToDouble(randomGenerator.NextDouble() + randomGenerator.Next(1, 2));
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
            if (_wasAlivePreviousFrame == true && _currentState == State.dead) 
            {
                _wasAlivePreviousFrame = false;
            }
            _tickSinceLastTeleport++;
            _collisionBox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), _boxHeight, _boxWidth);
            _spinning += _spinningSpeed;
            _x = _x + (_unitVectorX * _speed);
            _y = _y - (_unitVectorY * _speed);
            CheckCollision(ref bullets);            
            _explosion.Behaviour();
        }        
        private void Explode() 
        {
            _explosion.Start(_x, _y);
            Reset();
        }
        public void Reset() 
        {
            _currentState = State.dead;
            _wasAlivePreviousFrame = true;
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
            if (_currentState == State.alive) 
            {
                if (_tickSinceLastTeleport > 60)
                {
                    if (_x < -46)
                    {
                        _x = 732;
                        _tickSinceLastTeleport = 0;
                    }
                    else if (_x > 746)
                    {
                        _x = -32;
                        _tickSinceLastTeleport = 0;
                    }
                    if (_y < -46)
                    {
                        _y = 732;
                        _tickSinceLastTeleport = 0;
                    }
                    else if (_y > 746)
                    {
                        _y = -32;
                        _tickSinceLastTeleport = 0;
                    }
                }
            } 
        }   
    }
}
