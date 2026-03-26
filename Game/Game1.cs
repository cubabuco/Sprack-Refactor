using System;
using System.Collections.Generic;
using System.Linq;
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
        private readonly List<Sprite> _sprites = new List<Sprite>(400); 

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

            _sprites.AddRange(_asteroids);
            _sprites.AddRange(_asteroids.Select(a => a.Explosion));
            _sprites.AddRange(_stars);
            _sprites.AddRange(_gameController.Ship.ThrustParticles);
            _sprites.AddRange(_gameController.Ship.ShipBullets);
            _sprites.AddRange(_gameController.Ufo.Rockets);
            _sprites.Add(_gameController.Ship);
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

            foreach (var sprite in _sprites)
            {
                if(sprite is Explosion { Active: false })
                    continue;

                _spriteBatch.Draw(_mainSpritesheet, sprite.HitBox, sprite.Shape, sprite.Color, sprite.Rotation, sprite.RotationOrigin, sprite.Effect, sprite.Depth);
            }

            switch (_gameController.CurrentGameState)
            {
                case GameState.menu:
                    _spriteBatch.DrawString(_font, "High Score:" + _gameController.HighRecord.Score, new Vector2(164, 125), Color.White);
                    _spriteBatch.DrawString(_font, "Your Score:" + _gameController.CurrentRecord.Score, new Vector2(164, 164), Color.White);
                    _spriteBatch.DrawString(_font, "Start? Y/N", new Vector2(164, 300), Color.White);
                break;
                case GameState.firstMenu:
                    _spriteBatch.Draw(_mainSpritesheet, _titleRectangle, AnimateTitleScreen(), Color.White);
                    _spriteBatch.DrawString(_font, "Author: Sivert L.V.", new Vector2(0, 660), Color.White);
                    _spriteBatch.DrawString(_font, "Start? Y/N", new Vector2(175, 300), Color.White);
                break;
                case GameState.inGame:
                    _spriteBatch.DrawString(_font, "Score:" + _gameController.CurrentRecord.Score, new Vector2(10, 10), Color.White);
                break;
            }
            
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
