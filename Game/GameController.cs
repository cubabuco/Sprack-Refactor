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
        private bool _asteroids = true;
        private Random random = new Random();
        private int frame;
        public Ship ship = new Ship();
        public UFO UFO = new UFO();
        private string _savefileName;
        public string _highScore;
        private string _windowsUserName = Environment.UserName;
        public Score CurrentScore = new Score();
        public Score Highscore = new Score();
        private readonly int[] _difficulties = new int[15] { 0, 3, 4, 4, 4, 5, 5, 6, 6, 6, 7, 7, 7, 10, 10};
        private int _localDifficulty = 0;
        private readonly Rectangle _topRectangle = new Rectangle(-46, -146, 792, 100);
        private readonly Rectangle _bottomRectangle = new Rectangle(-46, 746, 792, 100);
        private readonly Rectangle _leftRectangle = new Rectangle(-146, -46, 100, 792);
        private readonly Rectangle _rightRectangle = new Rectangle(746, 46, 100, 792);
        public enum gameState { menu, inGame, firstMenu }
        public gameState CurrentGameState = gameState.firstMenu;
        public void Update(ref Ship ship, ref Asteroid[] asteroids, Star[] _stars)
        {
            frame++;
            if (CurrentGameState == gameState.inGame)
            {                           
                if (ship._shipState != Ship.state.dead)
                {
                    ship.CheckUserInput(asteroids, _topRectangle, _bottomRectangle, _leftRectangle, _rightRectangle);
                }
                if (_asteroids) 
                {
                    UpdateAsteroids(asteroids, ship._shipBullets);
                }
                if (Keyboard.GetState().IsKeyDown(Keys.P)) 
                {
                    _asteroids = false;
                    KillAllAsteroids(asteroids);
                }               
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
                        if (asteroid._wasAlivePreviousFrame) 
                        {
                            CalculateScore();
                        }
                    }
                    else if (asteroid._currentState != Asteroid.State.alive) 
                    {
                        asteroid._explosion.Behaviour();
                    }
                }
                ufoUpdate();
                
                if (ship.CheckIfShipIsDead() == true)
                {
                    CurrentGameState = gameState.menu;
                }
            }
            else if (CurrentGameState == gameState.menu)
            {
                foreach (Bullet bullet in ship._shipBullets)
                {
                    bullet.Behaviour();
                }
                ReadHighscore();
                ManageScore();
                if (Keyboard.GetState().IsKeyDown(Keys.Y))
                {
                    
                    ship.Resurrect();
                    ResetAsteroids(asteroids);
                    CurrentScore._score = 0;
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
                ReadHighscore();
                if (Keyboard.GetState().IsKeyDown(Keys.Y)) 
                {
                    CurrentGameState = gameState.inGame;
                }
                else if (Keyboard.GetState().IsKeyDown(Keys.N))
                {
                    Environment.Exit(1);
                }
            }
            foreach (Star star in _stars) 
            {
                star.Behaviour();
            }
            RocketsUpdate();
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
            if (_asteroids) 
            {
                for (int i = 0; i < _difficulties[_localDifficulty]; i++)
                {
                    asteroids[i].Spawn(ship._x, ship._y);
                }
            }
        }
        private void KillAllAsteroids(Asteroid[] asteroids) 
        {
            foreach (Asteroid asteroid in asteroids) 
            {
                asteroid._currentState = Asteroid.State.dead;
                asteroid.Reset();
            }
        }
        private void ufoUpdate() 
        {
            UFO.Behaviour(ship._shipBullets, ship._x, ship._y);
            if (Keyboard.GetState().IsKeyDown(Keys.U)) 
            {
                UFO.Spawn();
                if (_localDifficulty >= 0 && UFO.CurrentState == UFO.State.dead)
                {
                    if (random.Next(0, 10) == 10)
                    {
                        UFO.Spawn();
                    }
                }
            }
        }
        private void RocketsUpdate() 
        {
            if (frame == 1000)
            {
                UFO.rockets[0].Spawn(UFO._x, UFO._y, ship._x, ship._y);
            }
            foreach (Rocket rocket in UFO.rockets)
            {
                if (rocket._alive) 
                {
                    rocket.Behaviour();
                }
            }
        }
        private void CalculateScore() 
        {
            CurrentScore._score++;
        }
        private void WriteHighscore() 
        {
            string _fileName = "C:\\Users\\" + _windowsUserName + "\\Documents\\save.json";           
            _highScore = JsonSerializer.Serialize(Highscore);
            File.WriteAllText(_fileName, _highScore);
        }
        private void ReadHighscore() 
        {
            string _windowsUserName = Environment.UserName;
            _savefileName = "C:\\Users\\" + this._windowsUserName + "\\Documents\\save.json";
            if (File.Exists(_savefileName) == false)
            {
                CreateSaveFile();
            }                              
            _highScore = File.ReadAllText(_savefileName);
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
            { }   
        }
        private void CreateSaveFile() 
        {
            FileStream myFile = File.Create(_savefileName); //Makes and "opens" savefile in the event that it dosent exist on the computer that is running this program.
            myFile.Close();                          //The file then has to be closed otherwise an error is thrown by the second next line since it cant write to the file if it is open.
            _highScore = JsonSerializer.Serialize(Highscore);
            File.WriteAllText(_savefileName, _highScore);
        }
    }
}   