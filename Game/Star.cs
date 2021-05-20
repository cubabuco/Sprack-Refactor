using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Sprack;

namespace Sprack
{
    public class Star
    {
        public Rectangle _hitBox;
        public Rectangle drawRectangle = new Rectangle(23, 5, 1, 1);
        public double _x;
        public double _y;
        private double _speed;
        private Random random = new Random();
        public Star() 
        {
            _speed = random.NextDouble() + random.Next(1, 3);
            _x = random.Next(0, 700);
            
        }
        public void Behaviour() 
        {
            _x += _speed;
            if (_x > 700) 
            {
                _x = -2;
            }
            _hitBox = new Rectangle(Convert.ToInt32(_x), Convert.ToInt32(_y), 4, 4);
        }

    }
}
