using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;

namespace Sprack
{
    public class Particle
    {
        public double _x;
        public double _y;
//        private Rectangle _rectangleBox;       
        public int _lifeSpan;         //The max amount of ticks the particle is allowed to stay on screen for.
        private int _currentLifeSpan; //In order for the particle to dissapear it keeps track of the amount of ticks when it is on the screen.
        public bool _spin;
        public Single _rotationSpeed;
        public Single _rotation;
        public Vector2 _rotationOrigin;

        public void Spawn(double x, double y) 
        {
            _x = x;
            _y = y;
        }
        public void Behaviour() 
        {
            _currentLifeSpan++;
            
            if (_spin) 
            {
                _rotation += _rotationSpeed;
            }
            if (_currentLifeSpan == _lifeSpan) 
            {
                Reset();
            }
        }

        private void Reset() 
        {
            _x = 0;
            _y = -1000;
        }


    }
}
