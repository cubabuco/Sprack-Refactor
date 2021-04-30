using System;
using System.Collections.Generic;
using System.Text;
using Sprack;
using Microsoft.Xna.Framework;

namespace Sprack
{
    public class Explosion
    {
        public bool _active = false; //Explosion only has two states, so i wont bother with making a state machine.
        private double _x;
        private double _y;
        public Rectangle _rectangle;
        public Rectangle _drawRectangle;
        private const int _drawWidth = 32;
        private const int _drawHeight = 32;
        private int _drawX;
        private const int _drawY = 31;
        private int _frame;
        public Vector2 _rotationOrigin = new Vector2(128, 128);
        public Single _rotation = 0;
        private Random randomGenerator = new Random();
        private void Animate() 
        {
            _drawX = 32 * (_frame / 6);
            if (_drawX > 192) 
            {
                _drawX = 0;
                End();
            }
            _drawRectangle = new Rectangle(_drawX, _drawY, _drawHeight, _drawWidth) ;
            
        }
        private void End()
        {
            _x = -100000;
            _active = false;
        }
        public void Start(double newX, double newY)
        {
            _active = true;
            _frame = 0;
            _rotation = Convert.ToInt32(randomGenerator.NextDouble() + randomGenerator.Next(0, 3));
            _x = newX;
            _y = newY;
            _rectangle = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), 256, 256);
        }
        public void Behaviour()
        {
            _frame++;
            Animate();         
        }
    }
}
