using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Sprack;
using Microsoft.Xna.Framework.Input;
using System.Diagnostics;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics.Tracing;
using Microsoft.VisualBasic.FileIO;

namespace Sprack
{
    //The Players ship.
    public class Ship
    {
        public Ship()
        {
            _shipState = state.alive;
            for (int i = 0; i < 30; i++)
            {
                Bullet bullet = new Bullet();
                _shipBullets[i] = bullet;
            }
            //for (int i = 0; i < 50; i++) 
            //{
            //    ThrustParticle thrustParticle = new ThrustParticle();
            //    thrustParticles[i] = thrustParticle;
            //}
            this._rotationOrigin = new Vector2(4, 4);
        }
        private double _x = 500;
        private double _y = 500;
        public Bullet[] _shipBullets = new Bullet[30];
        public List<ThrustParticle> _thrustParticles = new List<ThrustParticle>();
        private int _nextBulletIndex = 0;                //Keeps track of what bullet to fire from the shipBullets array
        private int _localTick;
        private int _bulletTick;
        private int _tickSinceLastTeleport;
        public enum state {dead, alive, waiting};
        public state _shipState;
        public Single _rotation = 0.0f;
        private Single _oldRotation = 0.0f;       
        public Vector2 _rotationOrigin;    
        public Rectangle _shipBox;        
        private double magnitude;
        private double xVector;
        private double yVector;
        private double unitVectorX;
        private double unitVectorY;
        private double _speed;
        private double _maxSpeed = 10.0f;
        private double _spaceResistance = 0.04f;
        public Explosion _explosion = new Explosion();
        public void CheckUserInput(Asteroid[] asteroids, Rectangle _topRectangle, Rectangle _bottomRectangle, Rectangle _leftRectangle, Rectangle _rightRectangle) 
        {
            _localTick++;
            if (_rotation >= 6.3f)
            {
                _rotation = 0.0f;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D) && Keyboard.GetState().IsKeyDown(Keys.W) == false)
            {                
                _rotation += 0.05f;
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.A) && Keyboard.GetState().IsKeyDown(Keys.W) == false) 
            {               
                _rotation -= 0.05f;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.W))
            {
                _oldRotation = _rotation;
                if (_speed < _maxSpeed) 
                {
                    _speed += 0.15f;
                }             
                Move();
                ThrustParticle thrustParticle = new ThrustParticle();
                _thrustParticles.Add(thrustParticle);
                thrustParticle.Spawn(_x, _y);
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.W) == false) 
            {
                Drift();
                if (_speed >= 0)                     
                {                               
                    _speed -= _spaceResistance;
                }
                if (_speed < 1.2f && _speed != 0) 
                {
                    _speed = 1.2f;
                }
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Space) && _bulletTick + 25 < _localTick) 
            {
                _bulletTick = _localTick;
                Shoot();
            }
            CheckCollision(asteroids);
            Teleport(_topRectangle, _bottomRectangle, _leftRectangle, _rightRectangle);
            _tickSinceLastTeleport++;
        }
        public void CheckCollision(Asteroid[] asteroids)
        {
            _shipBox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), 32, 32);
            foreach (Asteroid asteroid in asteroids) 
            {
                if (this._shipBox.Intersects(asteroid._collisionBox)) 
                {
                    ShipDie();
                }
            }            
        }
        private void Drift() 
        {
            xVector = Math.Sin(_oldRotation);
            yVector = Math.Cos(_oldRotation);
            magnitude = Math.Sqrt(xVector * xVector + yVector * yVector);
            unitVectorX = xVector / magnitude;
            unitVectorY = yVector / magnitude;
            _x = _x + (unitVectorX * _speed);
            _y = _y - (unitVectorY * _speed);
        }
        private void Move() 
        {
            xVector = Math.Sin(_rotation);
            yVector = Math.Cos(_rotation);
            magnitude = Math.Sqrt(xVector * xVector + yVector * yVector);
            unitVectorX = xVector / magnitude;
            unitVectorY = yVector / magnitude;
            _x = _x + (unitVectorX * _speed);
            _y = _y - (unitVectorY * _speed);
            if (_thrustParticles.Count == 50) 
            {
                _thrustParticles.RemoveAt(0);
            }
            //thrustParticles[nextThustIndex].Spawn(X, Y);

        }
        private void Shoot() 
        {
            if (_nextBulletIndex == _shipBullets.Length) 
            {
                _nextBulletIndex = 0;
            }
            _shipBullets[_nextBulletIndex].Shoot(ref _rotation, ref _speed, ref _x, ref _y);
            _nextBulletIndex++;
        }
        private void ShipDie() 
        {
            _shipState = state.dead;            
            _x = -1000;
            _y = -1000;
            _shipBox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), 32, 32);
           
        }
        private void Teleport(Rectangle _topRectangle, Rectangle _bottomRectangle, Rectangle _leftRectangle, Rectangle _rightRectangle) 
        {
            if (_tickSinceLastTeleport > 60)
            {
                if (_x < -23)
                {
                    _x = 723;
                    _tickSinceLastTeleport = 0;
                }
                else if (_x > 723)
                {
                    _x = -23;
                    _tickSinceLastTeleport = 0;
                }
                if (_y < -23)
                {
                    _y = 723;
                    _tickSinceLastTeleport = 0;
                }
                else if (_y > 723)
                {
                    _y = -23;
                    _tickSinceLastTeleport = 0;
                }
            }
        }
        public void Resurrect() 
        {
            _shipState = state.alive;
            _x = 500;
            _y = 500;
            _shipBox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), 32, 32);
        }
        public bool CheckIfShipIsDead() 
        {
            if (_shipState == state.alive) 
            {
                return false;
            }
            else if (_shipState == state.dead) 
            {
                return true;
            }
            else 
            {
                return false;
            }
        }
    }    
}
/*  if (_tickSinceLastTeleport > 30) 
            {
                if (_shipBox.Intersects(_topRectangle))
                {
                    _y = 705;
                    _tickSinceLastTeleport = 0;
                }
                else if (_shipBox.Intersects(_bottomRectangle))
                {
                    _y = 5;
                    _tickSinceLastTeleport = 0;
                }
                else if (_shipBox.Intersects(_leftRectangle)) 
                {
                    _x = 705;
                    _tickSinceLastTeleport = 0;                   
                }
                else if (_shipBox.Intersects(_rightRectangle)) 
                {
                    _x = 5;
                    _tickSinceLastTeleport = 0;
                }
                
            }*/
