using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Sprack;

namespace Sprack
{
    //Particles shot out of the ships thrusters.
    public class ThrustParticle : Particle
    {
        public Rectangle RectangleBox 
        { 
            get 
            {
                return new Rectangle(Convert.ToInt32(base._x), Convert.ToInt32(base._y), 16, 16);
            } 
        }


        public ThrustParticle() 
        {
            base._spin = true;
            base._rotationOrigin = new Vector2(1, 1);
            base._lifeSpan = 10;
            base._rotationSpeed = 0.1f;        
        }
    }
}
