using System;
using System.Collections.Generic;
using System.Text;
using Sprack;
using Microsoft.Xna.Framework;

namespace Sprack
{
    public class Rocket
    {
        public ThrustParticle[] _thrustParticles = new ThrustParticle[20];
        private int _nextParticle = 0;
        private Single _rotation;
        private double xVector, yVector;
        private double _x, _y;
        private double _speed = 0;
        public Rectangle _positionBox;
        public Rectangle _collisionBox; //Since the rocket is long and thin, the hitbox should be smaller than the size of the rocket so the player wont die when the ship and rocket sprites dont look like thet are colliding.
        public Vector2 _rotaionOrigin = new Vector2(4, 2);
        public Rectangle _drawRectangle;
        private int _drawWidth = 8;
        private int _drawHeight = 3;
        private int _drawX = 37;
        private int _drawY = 0;
        public bool _hit = false;
        public Rocket() 
        {
            _drawRectangle = new Rectangle(_drawX, _drawY, _drawWidth, _drawHeight);
            for (int j = 0; j < 20; j++) 
            {
                ThrustParticle thrustParticle = new ThrustParticle() {_lifeSpan = 4, _rotationSpeed = 2.0f };
                _thrustParticles[j] = thrustParticle;
            }
        }

        public void Spawn(double ufoX, double ufoY, Single newRotation) 
        {
            _rotation = newRotation;
            _x = ufoX;
            _y = ufoY;
            xVector = Math.Sin(_rotation);
            yVector = Math.Cos(_rotation);
            
        }
        public void Behaviour() 
        {
            _x = _x + (xVector * _speed);
            _y = _y - (yVector * _speed);
            _positionBox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), 32, 32);
            _collisionBox = new Rectangle(Convert.ToInt32(_x)+10, Convert.ToInt32(_y)-10, 12, 12);
            _thrustParticles[_nextParticle].Spawn(_x, _y);
            _nextParticle++;
            if (_nextParticle > 20) 
            {
                _nextParticle = 0;
            }
        }
        public void Die() 
        {
            
        }
    }
}
