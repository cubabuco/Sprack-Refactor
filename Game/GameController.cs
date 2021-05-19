using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Diagnostics;
using SharpDX.Direct2D1;
using Sprack;
using Microsoft.Xna.Framework;
using System.IO;
using Microsoft.Xna.Framework.Input;

namespace Sprack
{
    public class GameController
    {

        private string _fileName;
        public string _highScore;
        private string _windowsUserName = Environment.UserName;
        public Score CurrentScore = new Score();
        public Score Highscore = new Score();
        private readonly int[] _difficulties = new int[15] { 0, 3, 4, 5, 6, 6, 7, 7, 10, 10, 11, 12, 12, 14, 15 };
        private int _localDifficulty = 0;
        private readonly Rectangle _topRectangle = new Rectangle(-46, -146, 792, 100);
        private readonly Rectangle _bottomRectangle = new Rectangle(-46, 746, 792, 100);
        private readonly Rectangle _leftRectangle = new Rectangle(-146, -46, 100, 792);
        private readonly Rectangle _rightRectangle = new Rectangle(746, 46, 100, 792);
        public enum gameState { menu, inGame, firstMenu }
        public gameState CurrentGameState = gameState.firstMenu;
        public void Update(ref Ship ship, ref Asteroid[] asteroids)
        {
            if (CurrentGameState == gameState.inGame)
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
                if (ship.CheckIfShipIsDead() == true)
                {
                    CurrentGameState = gameState.menu;
                }
            }
            else if (CurrentGameState == gameState.menu)
            {
                ReadHighscore();
                if (Keyboard.GetState().IsKeyDown(Keys.Y))
                {
                    ship.Resurrect();
                    ResetAsteroids(asteroids);

                    CurrentGameState = gameState.inGame;
                }
                else if (Keyboard.GetState().IsKeyDown(Keys.N))
                {
                    WriteHighscore();
                    Environment.Exit(1);
                }
                foreach (Asteroid asteroid in asteroids)
                {
                    if (asteroid._currentState == Asteroid.State.alive)
                    {
                        asteroid.Behaviour(ref ship._shipBullets);
                    }
                }               
            }
            else if (CurrentGameState == gameState.firstMenu)
            {
                if (Keyboard.GetState().IsKeyDown(Keys.Y)) 
                {
                    CurrentGameState = gameState.inGame;
                }
                else if (Keyboard.GetState().IsKeyDown(Keys.N))
                {
                    Environment.Exit(1);
                }
            }
        }
        private void UpdateAsteroids(Asteroid[] asteroids, Bullet[] bullets)
        {
            int currentlyAlive = 0;
            for (int i = 0; i < asteroids.Length; i++)
            {
                asteroids[i].Behaviour(ref bullets);
                if (asteroids[i]._currentState == Asteroid.State.alive) //Check how many live asteroids there are.
                {
                    currentlyAlive++;
                }
            }
            if (currentlyAlive == 0)
            {
                if (_localDifficulty != 14)
                {
                    _localDifficulty++;
                }
                SpawnAsteroidWave(currentlyAlive, _localDifficulty, asteroids);
            }
        }
        private void ResetAsteroids(Asteroid[] asteroids)
        {
            _localDifficulty = 0;
            foreach (Asteroid asteroid in asteroids) 
            {
                asteroid.Reset();
            }
        }
        private void SpawnAsteroidWave(int currentlyAliveBig, int _localdifficulty, Asteroid[] asteroids) 
        {
            for (int i = 0; i < _difficulties[_localDifficulty]; i++)
            {
                asteroids[i].Spawn();              
            }
        }
        private void CalculateScore() 
        {
            //Calculate what to add to currentScore based on kills and difficulty
        }
        private void WriteHighscore() 
        {
            string _fileName = "C:\\Users\\" + _windowsUserName + "\\Documents\\save.json";           
            _highScore = JsonSerializer.Serialize(Highscore);
            File.WriteAllText(_fileName, _highScore);
        }
        private void ReadHighscore() 
        {
            
            string _fileName = "C:\\Users\\" + this._windowsUserName + "\\Documents\\save.json";
            string _windowsUserName = Environment.UserName;
            _highScore = File.ReadAllText(_fileName);
            Highscore = JsonSerializer.Deserialize<Score>(_highScore);
        }
        private void ManageScore() 
        {
            if (CurrentScore._score > Highscore._score) 
            {
                Highscore._score = CurrentScore._score;
                WriteHighscore();
            }
            else if (CurrentScore._score < Highscore._score) 
            {
                
            }
        }
    }
}   