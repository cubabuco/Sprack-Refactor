using System;
using System.Collections.Generic;
using System.Text;
using SharpDX.Direct2D1;
using Sprack;

namespace Sprack
{
    public class Custom //Useless class, shouldn't be here.
    {
        public float ConvertToRadian(ref float decimalNumber) 
        {
            double temp = Convert.ToDouble(decimalNumber);
            double radian = (Math.PI / 180) * temp;
            return Convert.ToSingle(radian);
        }
    }
}
