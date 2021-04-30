using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using SharpDX.Direct2D1;
using Sprack;
using Microsoft.Xna.Framework;

namespace Sprack
{
    public class GameController
    {
        public int _score = 0; 
        private readonly int[] _difficulties = new int[15] {0, 3, 4, 5, 6, 6, 7, 7, 10, 10, 11, 12, 12, 14, 15 };
        private int _localDifficulty = 0;
        private readonly Rectangle _topRectangle = new Rectangle(-46, -146, 792, 100);     
        private readonly Rectangle _bottomRectangle = new Rectangle(-46, 746, 792 , 100);
        private readonly Rectangle _leftRectangle = new Rectangle(-146, -46, 100, 792);
        private readonly Rectangle _rightRectangle = new Rectangle(746, 46, 100, 792);
        public void Update(ref Ship ship, ref Asteroid[] asteroids)
        {
            if (ship._shipState != Ship.state.dead)
            {
                ship.CheckUserInput(asteroids, _topRectangle, _bottomRectangle, _leftRectangle, _rightRectangle);
            }
            UpdateAsteroids(asteroids, ship._shipBullets);
            foreach (Bullet bullet in ship._shipBullets)
            {
                bullet.Behaviour();
            }
            foreach (ThrustParticle thrustParticle in ship._thrustParticles)
            {
                thrustParticle.Behaviour();
            }           
            foreach (Asteroid asteroid in asteroids)
            {
                if (asteroid._currentState == Asteroid.State.alive)
                {                   
                    asteroid.Behaviour(ref ship._shipBullets);
                }
            }
        }
        private void UpdateAsteroids(Asteroid[] asteroids, Bullet[] bullets) 
        {
            int currentlyAliveBig = 0;
            int currentlyAliveSmall = 0;
            for (int i = 0; i < asteroids.Length; i++) 
            {
                asteroids[i].Behaviour(ref bullets);
                if (asteroids[i]._currentState == Asteroid.State.alive) //Check how many live asteroids there are.
                {
                    currentlyAliveBig++;
                }               
            }
            if (currentlyAliveBig == 0 && currentlyAliveSmall == 0) 
            {
                if (_localDifficulty != 14)
                {
                    _localDifficulty++;
                }
                SpawnAsteroidWave(currentlyAliveBig, currentlyAliveSmall, _localDifficulty, asteroids);
            }     
        }        
        private void SpawnAsteroidWave(int currentlyAliveBig, int currentlyAliveSmall, int _localdifficulty, Asteroid[] asteroids) 
        {
            for (int i = 0; i < _difficulties[_localDifficulty]; i++)
            {
                asteroids[i].Spawn();              
            }
        }
        private void CalculateScore() 
        {
            //Calculate what to add to score based on what wave the player is in. 
            //
        }
        private void ManageHighscore() 
        {
            //Read and write highest score to/from .json file and compare current score with new latest highscore.
            //
        }
    }
}   