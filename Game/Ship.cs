using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Sprack;
using Microsoft.Xna.Framework.Input;
using System.Diagnostics;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics.Tracing;
using Microsoft.VisualBasic.FileIO;

namespace Sprack
{
    //The Players ship.
    public class Ship
    {
        public Ship()
        {           
            Shipstate = state.waiting;
            for (int i = 0; i < 30; i++) 
            {
                Bullet bullet = new Bullet();
                shipBullets[i] = bullet;
            }
            effect = SpriteEffects.None;
            this.rotationOrigin = new Vector2(4, 4);
        }
        private double X = 400;
        private double Y = 300;
        public Bullet[] shipBullets = new Bullet[30];
        public ThrustParticle[] thrustParticles = new ThrustParticle[50];
        private int nextBulletIndex = 0;                //Keeps track of what bullet to fire from the shipBullets array
        private int nextThustIndex = 0;                 //Keeps track of which thrustparticle to fire next from thrustParticles
        enum state {dead, alive, waiting};
        state Shipstate;
        public Single rotation = 0.0f;
        private Single oldRotation = 0.0f;
        public float depth = 0.0f;
        public Vector2 rotationOrigin;
        public SpriteEffects effect;
        public Rectangle shipBox;
        public Sprack.Custom custom = new Sprack.Custom();
        private double magnitude;
        private double xVector;
        private double yVector;
        private double unitVectorX;
        private double unitVectorY;
        private double speed;
        private double spaceRecistance = 0.35f;
        public void CheckUserInput() 
        {
            if (rotation >= 6.3f)
            {
                rotation = 0.0f;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D)) 
            {                
                rotation += 0.05f;
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.A)) 
            {
                
                rotation -= 0.05f;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.W) && speed != 7.0f ) 
            {
                oldRotation = rotation;
                speed += 0.15f;               
                Move();
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.W) == false) 
            {
                Drift();
                if (speed > 1.5f) 
                {   
                    speed -= spaceRecistance;
                }  
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Space)) 
            {
                Shoot();
            }
        }
        public void CheckCollision()
        {
            shipBox = new Rectangle(Convert.ToInt32(X), Convert.ToInt32(Y), 32, 32);
        }
        private void Drift() 
        {
            xVector = Math.Sin(oldRotation);
            yVector = Math.Cos(oldRotation);
            magnitude = Math.Sqrt(xVector * xVector + yVector * yVector);
            unitVectorX = xVector / magnitude;
            unitVectorY = yVector / magnitude;
            X = X + (unitVectorX * speed);
            Y = Y - (unitVectorY * speed);
        }
        private void Move() 
        {
            xVector = Math.Sin(rotation);
            yVector = Math.Cos(rotation);
            magnitude = Math.Sqrt(xVector * xVector + yVector * yVector);
            unitVectorX = xVector / magnitude;
            unitVectorY = yVector / magnitude;
            X = X + (unitVectorX * speed);
            Y = Y - (unitVectorY * speed);
            if (nextThustIndex == thrustParticles.Length) 
            {
                nextThustIndex = 0;
            }
            thrustParticles[nextThustIndex].Spawn(ref X, ref Y);

        }
        private void Shoot() 
        {
            if (nextBulletIndex == shipBullets.Length) 
            {
                nextBulletIndex = 0;
            }
            shipBullets[nextBulletIndex].Shoot(ref rotation, ref speed, ref X, ref Y);
            nextBulletIndex++;
        }

    }
}
