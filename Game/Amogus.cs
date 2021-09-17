using System;
using System.Collections.Generic;
using System.Text;
using Sprack;
using Microsoft.Xna.Framework;
namespace Sprack
{
    public class Amogus
    {
        public double _x, _y;
        private int _height, _width;
        public Rectangle _drawRectangle;
        public Rectangle _hitbox;
        public enum Colour { grey, red}
        public Colour colour;
        Random random = new Random();
        public Amogus() 
        {
            if (random.Next(0, 10) < 5) 
            {
                _drawRectangle = new Rectangle(63, 0, 16, 18);
            }
            else 
            {
                _drawRectangle = new Rectangle(79, 0, 16, 18);
            }
        }
        public void Behaviour() 
        {
            _hitbox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), _width, _height);
            //Make him do some cool shit ¯\_(ツ)_/¯.
        }
    }
    
}
