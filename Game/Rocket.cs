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
        public Single _rotation;
        private double xVector, yVector;
        private double _x = -100, _y;
        private double _speed = 0;
        public Rectangle _positionBox;
        public Rectangle _collisionBox; //Since the rocket is long and thin, the hitbox should be smaller than the size of the rocket so the player wont die when the ship and rocket sprites dont look like thet are colliding.
        public Vector2 _rotaionOrigin = new Vector2(4, 2);
        public Rectangle _drawRectangle;
        public bool _alive = false;
        public Rocket() 
        {           
            for (int j = 0; j < 20; j++) 
            {
                ThrustParticle thrustParticle = new ThrustParticle() {_lifeSpan = 4, _rotationSpeed = 2.0f };
                _thrustParticles[j] = thrustParticle;
            }
            _drawRectangle = new Rectangle(37, 0, 8, 3);
        }

        public void Spawn(double ufoX, double ufoY, double shipX, double shipY) 
        {
            _alive = true;
            _x = ufoX;
            _y = ufoY;
            double xDiff, yDiff, hyp;
            xDiff = ufoX - shipX;
            yDiff = ufoY - ufoY;
            hyp = (yDiff*yDiff) + (xDiff*xDiff);
            _rotation = Convert.ToSingle(Math.Acos(hyp / xDiff));           
        }
        public void Behaviour() 
        {                      
            _positionBox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), 24, 15);
            _collisionBox = new Rectangle(Convert.ToInt32(_x)+10, Convert.ToInt32(_y)-10, 12, 12);
        }
        public void Die() 
        {
            
        }
    }
}
