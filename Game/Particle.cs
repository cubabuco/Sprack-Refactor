using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;

namespace Sprack
{
    public class Particle
    {
        double X;
        double Y;
        public Rectangle rectangleBox;       
        public int lifeSpan;         //The max amount of ticks the particle is allowed to stay on screen for.
        private int currentLifeSpan; //In order for the particle to dissapear it keeps track of the amount of ticks when it is on the screen.
        public bool spin;
        public Single rotationSpeed;
        public Single rotation;
        public Vector2 rotationOrigin;
        public void Spawn(ref double spawnX, ref double spawnY) 
        {
            X = spawnX;
            Y = spawnY;
        }
        public void Behaviour() 
        {
            currentLifeSpan++;
            if (spin) 
            {
                rotation += rotationSpeed;
            }
            if (currentLifeSpan == lifeSpan) 
            {
                Reset();
            }
        }
        private void Reset() 
        {
            X = 0;
            Y = -1000;
        }
        
    }   
}
