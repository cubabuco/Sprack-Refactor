using System;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Sprack.Game
{
    public class GameController
    {
        public GameController()
        {
            Ship = new Ship();
            Ufo = new Ufo(Ship);
        }

        private bool _asteroids = true;
        private readonly Random _random = new Random();
        private int _frame;
        
        public Ship Ship;
        public Ufo Ufo;

        private string _savefileName;
        private string _highScore;
        private readonly string _windowsUserName = Environment.UserName;
        public Record CurrentRecord = new Record();
        public Record HighRecord = new Record();
        private readonly int[] _difficulties = new int[] { 0, 3, 4, 4, 4, 5, 5, 6, 6, 6, 7, 7, 7, 10, 10 };
        private int _localDifficulty;
        private readonly Rectangle _topRectangle = new Rectangle(-46, -146, 792, 100);
        private readonly Rectangle _bottomRectangle = new Rectangle(-46, 746, 792, 100);
        private readonly Rectangle _leftRectangle = new Rectangle(-146, -46, 100, 792);
        private readonly Rectangle _rightRectangle = new Rectangle(746, 46, 100, 792);
        
        public GameState CurrentGameState = GameState.firstMenu;
        public void Update(ref Ship ship, Asteroid[] asteroids, Star[] stars)
        {
            _frame++;
            if (CurrentGameState == GameState.inGame)
            {
                if (ship.ShipState != State.dead)
                {
                    ship.CheckUserInput(asteroids, _topRectangle, _bottomRectangle, _leftRectangle, _rightRectangle);
                }
                if (_asteroids)
                {
                    UpdateAsteroids(asteroids, ship.ShipBullets);
                }
                if (Keyboard.GetState().IsKeyDown(Keys.P))
                {
                    _asteroids = false;
                    KillAllAsteroids(asteroids);
                }
                foreach (Bullet bullet in ship.ShipBullets)
                {
                    bullet.Behaviour();
                }
                foreach (ThrustParticle thrustParticle in ship.ThrustParticles)
                {
                    thrustParticle.Behaviour();
                }
                foreach (Asteroid asteroid in asteroids)
                {

                    if (asteroid.CurrentState == State.alive)
                    {
                        asteroid.Behaviour(ref ship.ShipBullets);
                        if (asteroid.WasAlivePreviousFrame)
                        {
                            CalculateScore();
                        }
                    }
                    else if (asteroid.CurrentState != State.alive)
                    {
                        asteroid.Explosion.Behaviour();
                    }
                }
                UfoUpdate();

                if (ship.CheckIfShipIsDead())
                {
                    CurrentGameState = GameState.menu;
                }
            }
            else if (CurrentGameState == GameState.menu)
            {
                foreach (Bullet bullet in ship.ShipBullets)
                {
                    bullet.Behaviour();
                }
                ReadHighScore();
                ManageScore();
                if (Keyboard.GetState().IsKeyDown(Keys.Y))
                {

                    ship.Resurrect();
                    ResetAsteroids(asteroids);
                    CurrentRecord.Score = 0;
                    CurrentGameState = GameState.inGame;
                }
                else if (Keyboard.GetState().IsKeyDown(Keys.N))
                {
                    WriteHighScore();
                    Environment.Exit(1);
                }
                foreach (Asteroid asteroid in asteroids)
                {
                    if (asteroid.CurrentState == State.alive)
                    {
                        asteroid.Behaviour(ref ship.ShipBullets);
                    }
                }
            }
            else if (CurrentGameState == GameState.firstMenu)
            {
                ReadHighScore();
                if (Keyboard.GetState().IsKeyDown(Keys.Y))
                {
                    CurrentGameState = GameState.inGame;
                }
                else if (Keyboard.GetState().IsKeyDown(Keys.N))
                {
                    Environment.Exit(1);
                }
            }
            foreach (var star in stars)
            {
                star.Behaviour();
            }
            RocketsUpdate();
        }
        private void UpdateAsteroids(Asteroid[] asteroids, Bullet[] bullets)
        {
            int currentlyAlive = 0;
            foreach (var asteroid in asteroids)
            {
                asteroid.Behaviour(ref bullets);
                if (asteroid.CurrentState == State.alive) //Check how many live asteroids there are.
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
                SpawnAsteroidWave(asteroids);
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
        private void SpawnAsteroidWave(Asteroid[] asteroids)
        {
            if (_asteroids)
            {
                for (int i = 0; i < _difficulties[_localDifficulty]; i++)
                {
                    asteroids[i].Spawn(Ship.XPosition, Ship.YPosition);
                }
            }
        }
        private void KillAllAsteroids(Asteroid[] asteroids)
        {
            foreach (Asteroid asteroid in asteroids)
            {
                asteroid.CurrentState = State.dead;
                asteroid.Reset();
            }
        }
        private void UfoUpdate()
        {
            Ufo.Behaviour(Ship.ShipBullets, Ship.XPosition, Ship.YPosition);
            if (Keyboard.GetState().IsKeyDown(Keys.U))
            {
                Ufo.Spawn();
                if (_localDifficulty >= 0 && Ufo.CurrentState == State.dead)
                {
                    if (_random.Next(0, 10) == 10)
                    {
                        Ufo.Spawn();
                    }
                }
            }
        }
        private void RocketsUpdate()
        {
            if (_frame == 1000)
            {
                Ufo.Rockets[0].Spawn(Ufo.XPosition, Ufo.YPosition, Ship.XPosition, Ship.YPosition);
            }
        }
        private void CalculateScore()
        {
            CurrentRecord.Score++;
        }
        private void WriteHighScore()
        {
            string fileName = "C:\\Users\\" + _windowsUserName + "\\Documents\\save.json";
            _highScore = JsonSerializer.Serialize(HighRecord);
            File.WriteAllText(fileName, _highScore);
        }
        private void ReadHighScore()
        {
            _savefileName = "C:\\Users\\" + this._windowsUserName + "\\Documents\\save.json";
            if (!File.Exists(_savefileName))
            {
                CreateSaveFile();
            }
            _highScore = File.ReadAllText(_savefileName);
            HighRecord = JsonSerializer.Deserialize<Record>(_highScore);
        }
        private void ManageScore()
        {
            if (CurrentRecord.Score > HighRecord.Score)
            {
                HighRecord.Score = CurrentRecord.Score;
                WriteHighScore();
            }
            else if (CurrentRecord.Score < HighRecord.Score)
            { }
        }
        private void CreateSaveFile()
        {
            FileStream myFile = File.Create(_savefileName); //Makes and "opens" savefile in the event that it does not exist on the computer that is running this program.
            myFile.Close();                          //The file then has to be closed otherwise an error is thrown by the second next line since it cant write to the file if it is open.
            _highScore = JsonSerializer.Serialize(HighRecord);
            File.WriteAllText(_savefileName, _highScore);
        }
    }
}