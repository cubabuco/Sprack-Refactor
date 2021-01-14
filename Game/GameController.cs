using System;
using System.Collections.Generic;
using System.Text;
using SharpDX.Direct2D1;
using Sprack;

namespace Sprack
{
    public class GameController
    {
        private int _localDifficulty;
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
                else if (asteroids[i]._currentState == Asteroid.State.dead) 
                {
                    currentlyAliveBig--;
                }
            }
            if (currentlyAliveBig == 0 && currentlyAliveSmall == 0) 
            {
                _localDifficulty++;
                SpawnNextWave(_localDifficulty, );
            }
            
            
        }
        private void SpawnNextWave(int _localdifficulty, ) 
        {
            
        }


    }
}   // _spriteBatch.Draw(MainSpritesheet, asteroid1._collisionBox, asteroidDrawRectangle, Color.White, asteroid1._spinning, asteroid1._rotationOrigin, effect, depth);
