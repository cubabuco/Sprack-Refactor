using System;
using System.Collections.Generic;
using System.Text;
using Sprack;
using Microsoft.Xna.Framework;

namespace Sprack
{
    public class Explosion
    {
        private double _x;
        private double _y;
        public Rectangle _drawRectangle;
        private const int _drawWidth = 32;
        private const int _drawHeight = 32;
        private int _drawX;
        private const int _drawY = 41;
        private int _frame;
        public Vector2 _rotationOrigin = new Vector2();
        private Random randomGenerator = new Random();
        private void Animate() 
        {
            _drawX = 32 * (_frame / 8);
            if (_drawX < 192) 
            {
                _drawX = 0;
                End();
            }
            _drawRectangle = new Rectangle(_drawX, _drawY, _drawHeight, _drawWidth) ;
        }
        private void End() 
        {
            _x = -100000;
        }
        public void Start(double newX, double newY) 
        {
            _frame = 0;
            _x = newX;
            _y = newY;
            
        }
        public void Behaviour() 
        {
            _frame++;
            Animate();         
        }
    }
}
