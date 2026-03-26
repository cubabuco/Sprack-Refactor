using System;
using Microsoft.Xna.Framework;

namespace Sprack.Game
{
    public class Star : Sprite
    {
        public override Rectangle Shape => StarShape;

        private static readonly Rectangle StarShape =
            new Rectangle(23, 5, 1, 1);

        public override Rectangle HitBox =>
            new Rectangle(Convert.ToInt32(XPosition), Convert.ToInt32(YPosition), 4, 4);

        public override Vector2 RotationOrigin => RotationOriginSpin;

        private static readonly Vector2 RotationOriginSpin =
            new Vector2(0, 0);

        private readonly double _speed;
        private readonly Random _random = new Random();

        public Star()
        {
            _speed = _random.NextDouble() + _random.Next(1, 3);
            XPosition = _random.Next(0, 700);
        }

        public void Behaviour()
        {
            XPosition += _speed;
            if (XPosition > 700)
            {
                XPosition = -2;
            }
        }
    }
}
