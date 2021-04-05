using System;
using System.Collections.Generic;
using System.Text;
using Sprack;
using Microsoft.Xna.Framework;

namespace Sprack
{
    public class Explosion
    {
        private int _xOrigin;
        private int _yOrigin;
        private Random _randomGenerator = new Random();
        public ExplosionParticle[] _particles = new ExplosionParticle[20];
        public Explosion() 
        {
            for (int i = 0; i < 20; i++) 
            {
                float rotation = i / 6.3f;
                ExplosionParticle _expParticle = new ExplosionParticle(ref rotation) { };
            }
        }
        public void Spawn(ref double x, ref double y) 
        {
            
            foreach (ExplosionParticle _expParticle in _particles) 
            {
                _expParticle.
                Spawn(_xOrigin, _yOrigin, _randomGenerator.NextDouble() + _randomGenerator.Next(6, 30));
            }
        }
        public void Behaviour() 
        {
            foreach (ExplosionParticle _expParticle in _particles) 
            {
                Behaviour();
            }
        }
    }
}
