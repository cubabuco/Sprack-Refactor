using System;
using Microsoft.Xna.Framework;

namespace Sprack.Game
{
    public class Explosion : Sprite
    {
        public override Rectangle Shape => 
            new Rectangle(_drawX, 31, DrawHeight, DrawWidth);

        public override Rectangle HitBox =>
            new Rectangle(Convert.ToInt32(XPosition), Convert.ToInt32(YPosition), 128, 128);

        public override Vector2 RotationOrigin => RotationOriginSpin;

        private static readonly Vector2 RotationOriginSpin =
            new Vector2(0, 0);

        public bool Active; //Explosion only has two states, so I will not bother with making a state machine.
        
        private const int DrawWidth = 32;
        private const int DrawHeight = 32;
        private int _drawX;
        private int _frame;
        private readonly Random _randomGenerator = new Random();

        private void Animate()
        {
            _drawX = 32 * (_frame / 6);
            if (_drawX > 192)
            {
                _drawX = 0;
                End();
            }
        }

        private void End()
        {
            XPosition = -100000;
            Active = false;
        }

        public void Start(double newX, double newY)
        {
            Active = true;
            _frame = 0;
            Rotation = Convert.ToInt32(_randomGenerator.NextDouble() + _randomGenerator.Next(0, 3));
            XPosition = newX;
            YPosition = newY;
        }

        public void Behaviour()
        {
            _frame++;
            Animate();
        }
    }
}