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
            _shipState = state.waiting;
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
        private double _x = 400;
        private double _y = 300;
        public Bullet[] _shipBullets = new Bullet[30];
        public List<ThrustParticle> _thrustParticles = new List<ThrustParticle>();
        private int _nextBulletIndex = 0;                //Keeps track of what bullet to fire from the shipBullets array
        private int _localTick;
        private int _bulletTick;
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
        private double speed;
        private double spaceRecistance = 0.35f;
        public void CheckUserInput(Asteroid[] asteroids) 
        {
            _localTick++;
            if (_rotation >= 6.3f)
            {
                _rotation = 0.0f;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.D))
            {                
                _rotation += 0.05f;
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.A)) 
            {
                
                _rotation -= 0.05f;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.W) && speed != 7.0f ) 
            {
                _oldRotation = _rotation;
                speed += 0.15f;               
                Move();
                ThrustParticle thrustParticle = new ThrustParticle();
                _thrustParticles.Add(thrustParticle);
                thrustParticle.Spawn(_x, _y);
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.W) == false) 
            {
                Drift();
                if (speed > 1.5f) 
                {   
                    speed -= spaceRecistance;
                }
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Space) && _bulletTick + 25 < _localTick) 
            {
                _bulletTick = _localTick;
                Shoot();
            }
            CheckCollision(asteroids);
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
            _x = _x + (unitVectorX * speed);
            _y = _y - (unitVectorY * speed);
        }
        private void Move() 
        {
            xVector = Math.Sin(_rotation);
            yVector = Math.Cos(_rotation);
            magnitude = Math.Sqrt(xVector * xVector + yVector * yVector);
            unitVectorX = xVector / magnitude;
            unitVectorY = yVector / magnitude;
            _x = _x + (unitVectorX * speed);
            _y = _y - (unitVectorY * speed);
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
            _shipBullets[_nextBulletIndex].Shoot(ref _rotation, ref speed, ref _x, ref _y);
            _nextBulletIndex++;
        }
        private void ShipDie() 
        {
            _shipState = state.dead;
            
        }
    }    
}
