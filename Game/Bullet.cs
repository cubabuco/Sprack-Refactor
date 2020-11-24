using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SharpDX.Direct3D9;
using Sprack;

namespace Sprack
{
    //Bullets shot by the players spaceship.
    public class Bullet
    {
        public double X;
        public double Y;
        private double xVector;
        private double yVector;
        private double magnitude;
        private double unitVectorX;
        private double unitVectorY;
        private double baseSpeed = 4.0f;
        private double currentSpeed;
        public Single rotation;
        public Vector2 rotationOrigin = new Vector2(0, 1);
        public Rectangle bulletBox = new Rectangle();
        public SpriteEffects effect = SpriteEffects.None; //Does nothing. In order to be able to draw things that are rotated you must use a version
                                                          //of the draw method that requires some uneccesary arguments(I think?), i've just left them blank.
        public float depth = 0.0f;                        //Also does nothing.
        private enum State { sleep, woke}
        State Current = State.sleep;
        public void Behaviour() 
        {
            if (Current == State.woke)
            {
                X = X + (unitVectorX * currentSpeed);
                Y = Y - (unitVectorY * currentSpeed);
                bulletBox = new Rectangle(Convert.ToInt32(X), Convert.ToInt32(Y), 5, 5);
            }            
            if (X > 800 || X < 0 && Y > 600 || Y < 0  && Current != State.sleep) 
            {
                PutToSleep();   
            }
        }
        public void Shoot(ref Single shipRotation, ref double shipSpeed, ref double shipX, ref double shipY) 
        {
            X = shipX;
            Y = shipY;
            rotation = shipRotation;
            Current = State.woke;
            currentSpeed = shipSpeed + baseSpeed;
            xVector = Math.Sin(rotation);
            yVector = Math.Cos(rotation);
            magnitude = Math.Sqrt(xVector * xVector + yVector * yVector);
            unitVectorX = xVector / magnitude;
            unitVectorY = yVector / magnitude;
        }
        public void PutToSleep() //Might be redundant to have this method since it dosen't do much. I'm not quite sure why i created it. 
        {
            Current = State.sleep;
            X = -1000;
            Y = 0;
        }
    }
}
