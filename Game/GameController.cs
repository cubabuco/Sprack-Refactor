using System;
using System.Collections.Generic;
using System.Text;
using SharpDX.Direct2D1;
using Sprack;

namespace Sprack
{
    public class GameController
    {
        private int[] _difficulties = new int[15] {0, 5, 5, 5, 6, 6, 7, 7, 10, 10, 11, 12, 12, 14, 15 };
        private int _localDifficulty = 0;
        private readonly int _maxDifficulty;
        public void Update(ref Ship ship, ref Asteroid[] asteroids) 
        {
            ship.CheckUserInput();
            UpdateAsteroids(asteroids, ship._shipBullets);
            foreach (Bullet bullet in ship._shipBullets)
            {
                bullet.Behaviour();
            }
            foreach (ThrustParticle thrustParticle in ship._thrustParticles)
            {
                thrustParticle.Behaviour();
            }
        }
        private void UpdateAsteroids(Asteroid[] asteroids, Bullet[] bullets) 
        {
            int currentlyAliveBig = 0;
            int currentlyAliveSmall = 0;
            for (int i = 0; i > asteroids.Length; i++) 
            {
                asteroids[i].Behaviour(ref bullets);
                if (asteroids[i]._currentState == Asteroid.State.alive) 
                {
                    currentlyAliveBig++;
                }               
            }
            if (_localDifficulty == 0) 
            {
                SpawnFirstWave(currentlyAliveBig, currentlyAliveSmall, _localDifficulty, asteroids);
            }
            else if (currentlyAliveBig == 0 && currentlyAliveSmall == 0) 
            {
                _localDifficulty++;
                SpawnNextWave(_localDifficulty, asteroids);
            }            
        }
        private void SpawnNextWave(int _localdifficulty, Asteroid[] asteroids) //Spawn all waves of asteroids that come after the first one
        {
            int spawnAmount = _difficulties[_localdifficulty];

            for (int i = 0; i > spawnAmount; i++) 
            {
                asteroids[i].Spawn();
            }
        }
        private void SpawnFirstWave(int currentlyAliveBig, int currentlyAliveSmall, int _localdifficulty, Asteroid[] asteroids) 
        {
            for (int i = 0; i > 5; i++) 
            {
                asteroids[i].Spawn();
            }
        }
    }
}   // _spriteBatch.Draw(MainSpritesheet, asteroid1._collisionBox, asteroidDrawRectangle, Color.White, asteroid1._spinning, asteroid1._rotationOrigin, effect, depth);
