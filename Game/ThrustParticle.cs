using System;
using Microsoft.Xna.Framework;

namespace Sprack.Game
{
    //Particles shot out of the ships thrusters.
    public class ThrustParticle : Particle
    {
        public override Rectangle HitBox =>
            new Rectangle(Convert.ToInt32(XPosition), Convert.ToInt32(YPosition), 16, 16);

        public override Vector2 RotationOrigin => RotationOriginSpin;

        private static readonly Vector2 RotationOriginSpin =
            new Vector2(1, 1);

        public ThrustParticle()
        {
            Spin = true;
            LifeSpan = 15;
            RotationSpeed = 0.1f;
        }
    }
}
