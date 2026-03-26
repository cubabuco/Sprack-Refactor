using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Sprack.Game
{
    public abstract class Sprite
    {
        public double XPosition { get; set; }
        public double YPosition { get; set; }

        public abstract Rectangle Shape { get; }

        public abstract Rectangle HitBox { get; }

        public Color Color => DefaultColor;

        private static readonly Color DefaultColor =
            Color.White;

        public SpriteEffects Effect => DefaultEffect;

        private static readonly SpriteEffects DefaultEffect =
            SpriteEffects.None;

        public float Depth => DefaultDepth;

        private static readonly float DefaultDepth = 0;

        public float Rotation { get; set; }

        public abstract Vector2 RotationOrigin { get; }

    }
}