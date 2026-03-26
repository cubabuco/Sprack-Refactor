using System;
using Microsoft.Xna.Framework;

namespace Sprack.Game
{
    public abstract class Particle : Sprite
    {
        public override Rectangle Shape => ParticleShape;

        private static readonly Rectangle ParticleShape =
            new Rectangle(16, 0, 3, 3);

        public int LifeSpan;         //The max amount of ticks the particle is allowed to stay on screen for.
        private int _currentLifeSpan; //In order for the particle to disappear it keeps track of the amount of ticks when it is on the screen.
        public bool Spin;
        public Single RotationSpeed;
        
        public void Spawn(double x, double y)
        {
            XPosition = x;
            YPosition = y;
        }
        public void Behaviour()
        {
            _currentLifeSpan++;
            if (Spin)
            {
                Rotation += RotationSpeed;
            }
            if (_currentLifeSpan == LifeSpan)
            {
                Reset();
            }
        }
        private void Reset()
        {
            XPosition = 0;
            YPosition = -1000;
        }
    }
}