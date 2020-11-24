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
        public ThrustParticle() 
        {
            base.spin = true;
            base.rotationOrigin = new Vector2(1, 1);
            base.lifeSpan = 2;
            base.rotationSpeed = 0.1f;
            
        }
    }
}
