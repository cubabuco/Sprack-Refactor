using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Sprack.Game
{ //24 NOV 2020 - ???
    public class Game1 : Microsoft.Xna.Framework.Game
    {
        private SpriteBatch _spriteBatch;
        private Texture2D _mainSpritesheet;
        private SpriteFont _font;

        private readonly Rectangle _titleRectangle = new Rectangle(94, 94, 521, 128);

        private int _titleTime;
        private readonly Asteroid[] _asteroids = new Asteroid[20];
        private readonly Star[] _stars = new Star[100];
        private readonly GameController _gameController = new GameController();
        private readonly Random _random = new Random();

        public Game1()
        {
            var graphics = new GraphicsDeviceManager(this);

            Content.RootDirectory = "Content";
            IsMouseVisible = false;

            graphics.PreferredBackBufferWidth = 700;
            graphics.PreferredBackBufferHeight = 700;

            graphics.ApplyChanges();

            for (var j = 0; j < _asteroids.Length; j++)
            {
                _asteroids[j] = new Asteroid();
            }
            for (var j = 0; j < _stars.Length; j++)
            {
                _stars[j] = new Star
                {
                    YPosition = j * 7 + _random.Next(0, 10)
                };
            }
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _mainSpritesheet = Content.Load<Texture2D>("Sprack Spritesheet");
            _font = Content.Load<SpriteFont>("Score");
        }

        protected override void Update(GameTime gameTime)
        {
            _gameController.Update(ref _gameController.Ship, _asteroids, _stars);
        }

        protected override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullCounterClockwise);
            GraphicsDevice.Clear(Color.Black);

            foreach (var star in _stars)
            {
                _spriteBatch.Draw(_mainSpritesheet, star.HitBox, star.Shape, star.Color, star.Rotation, star.RotationOrigin, star.Effect, star.Depth);
            }
            foreach (var thrustParticle in _gameController.Ship.ThrustParticles)
            {
                _spriteBatch.Draw(_mainSpritesheet, thrustParticle.HitBox, thrustParticle.Shape, thrustParticle.Color, thrustParticle.Rotation, thrustParticle.RotationOrigin, thrustParticle.Effect, thrustParticle.Depth);
            }
            foreach (var bullet in _gameController.Ship.ShipBullets)
            {
                _spriteBatch.Draw(_mainSpritesheet, bullet.HitBox, bullet.Shape, bullet.Color, bullet.Rotation, bullet.RotationOrigin, bullet.Effect, bullet.Depth);
            }
            foreach (var asteroid in _asteroids)
            {
                _spriteBatch.Draw(_mainSpritesheet, asteroid.HitBox, asteroid.Shape, asteroid.Color, asteroid.Rotation, asteroid.RotationOrigin, asteroid.Effect, asteroid.Depth);
                
                if (asteroid.Explosion.Active)
                {
                    _spriteBatch.Draw(_mainSpritesheet, asteroid.Explosion.HitBox, asteroid.Explosion.Shape, asteroid.Color, asteroid.Explosion.Rotation, asteroid.RotationOrigin, asteroid.Effect, asteroid.Depth);
                }
            }
            foreach (var rocket in _gameController.Ufo.Rockets)
            {
                _spriteBatch.Draw(_mainSpritesheet, rocket.HitBox, rocket.Shape, rocket.Color, rocket.Rotation, rocket.RotationOrigin, rocket.Effect, rocket.Depth);
            }
            _spriteBatch.Draw(_mainSpritesheet, _gameController.Ufo.HitBox, _gameController.Ufo.Shape, _gameController.Ufo.Color);

            if (_gameController.CurrentGameState == GameState.menu)
            {
                _spriteBatch.DrawString(_font, "High Score:" + _gameController.HighRecord.Score, new Vector2(164, 125), Color.White);
                _spriteBatch.DrawString(_font, "Your Score:" + _gameController.CurrentRecord.Score, new Vector2(164, 164), Color.White);
                _spriteBatch.DrawString(_font, "Start? Y/N", new Vector2(164, 300), Color.White);
            }
            else if (_gameController.CurrentGameState == GameState.firstMenu)
            {
                _spriteBatch.Draw(_mainSpritesheet, _titleRectangle, AnimateTitleScreen(), Color.White);
                _spriteBatch.DrawString(_font, "Author: Sivert L.V.", new Vector2(0, 660), Color.White);
                _spriteBatch.DrawString(_font, "Start? Y/N", new Vector2(175, 300), Color.White);
            }
            else if (_gameController.CurrentGameState == GameState.inGame)
            {
                _spriteBatch.DrawString(_font, "Score:" + _gameController.CurrentRecord.Score, new Vector2(10, 10), Color.White);
            }
            _spriteBatch.Draw(_mainSpritesheet, _gameController.Ship.HitBox, _gameController.Ship.Shape, Color.White, _gameController.Ship.Rotation, _gameController.Ship.RotationOrigin, _gameController.Ship.Effect, _gameController.Ship.Depth); //PLAYERSHIP

            base.Draw(gameTime);
            _spriteBatch.End();
        }
        private Rectangle AnimateTitleScreen()
        {
            _titleTime++;
            if (_titleTime < 30)
            {
                return new Rectangle(0, 71, 63, 16);
            }

            if (_titleTime >= 60)
            {
                _titleTime = 0;
            }

            return new Rectangle(0, 87, 63, 16);
        }
    }
}
