using System;
using Microsoft.Xna.Framework;

namespace Sprack.Game
{
    public class Rocket : Sprite
    {
        public override Rectangle Shape => RocketShape;

        private static readonly Rectangle RocketShape =
            new Rectangle(37, 0, 8, 3);
        public override Rectangle HitBox =>
            new Rectangle(Convert.ToInt32(XPosition), Convert.ToInt32(YPosition), 24, 15);

        public override Vector2 RotationOrigin => RotationOriginSpin;

        private static readonly Vector2 RotationOriginSpin =
            new Vector2(4, 2);

        public bool Alive;

        public Rocket()
        {
            XPosition = -100;
        }

        public void Spawn(double ufoX, double ufoY, double shipX, double shipY)
        {
            Alive = true;
            XPosition = ufoX;
            YPosition = ufoY;
            var xDiff = ufoX - shipX;
            var yDiff = ufoY - ufoY;
            var hyp = yDiff * yDiff + xDiff * xDiff;
            Rotation = Convert.ToSingle(Math.Acos(hyp / xDiff));
        }
    }
}
