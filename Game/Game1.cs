using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Sprack
{ //24 NOV 2020 - ???
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        public Vector2 SpawnPos;       
        private SpriteEffects effect;
        private float depth = 0;
        private Texture2D MainSpritesheet;
        private SpriteFont Font;
        private Rectangle shipRectangle = new Rectangle(0, 0, 8, 8);
        private Rectangle shipBulletRectangle = new Rectangle(9, 0, 1, 3);
        private Rectangle bulletRectangle = new Rectangle(9, 0, 1, 3);
        private Rectangle thrustRectangle = new Rectangle(16, 0, 3, 3);
        private Rectangle asteroidDrawRectangle = new Rectangle(0, 8, 16, 16);
        private Rectangle titleDrawRectanlge;
        private Rectangle titleRectangle = new Rectangle(94, 94, 521, 128);
        private Rectangle _OrangeExpParticle = new Rectangle(19, 0, 1, 1);       
        private int _titleTime = 0;       
        public Asteroid[] _asteroids = new Asteroid[20];
        public Star[] _stars = new Star[100];
        GameController gameController = new GameController();
        private Random random = new Random();
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;
            _graphics.PreferredBackBufferWidth = 700;
            _graphics.PreferredBackBufferHeight = 700;
            effect = SpriteEffects.None;
            _graphics.ApplyChanges();
            for (int j = 0; j < 20; j++)
            {            
                _asteroids[j] = new Asteroid();
            }
            for (int j = 0; j < 100; j++) 
            {
                _stars[j] = new Star();
                _stars[j]._y = j * 7 + random.Next(0, 10);
            }
        }
        protected override void Initialize()
        {
            base.Initialize();
        }
        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            MainSpritesheet = Content.Load<Texture2D>("Sprack Spritesheet");
            Font = Content.Load<SpriteFont>("Score");
        }
        protected override void Update(GameTime gameTime)
        {
            gameController.Update(ref gameController.ship, ref _asteroids, _stars);           
        }
        protected override void Draw(GameTime gameTime)
        {

            _spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullCounterClockwise);
            GraphicsDevice.Clear(Color.Black);
            foreach (Star star in _stars)
            {
                _spriteBatch.Draw(MainSpritesheet, star._hitBox, star.drawRectangle, Color.White, 0, new Vector2(0, 0), effect, depth);
            }
            foreach (ThrustParticle thrustParticle in gameController.ship._thrustParticles)//SHIPTHRUSTPARTICLES
            {
                _spriteBatch.Draw(MainSpritesheet, thrustParticle.RectangleBox, thrustRectangle, Color.White, thrustParticle._rotation, thrustParticle._rotationOrigin, effect, depth);
            }
            foreach (Bullet bullet in gameController.ship._shipBullets)//SHIPBULLETS
            {
                _spriteBatch.Draw(MainSpritesheet, bullet._bulletBox, bulletRectangle, Color.White, bullet._rotation, bullet._rotationOrigin, effect, depth);
            }
            foreach (Asteroid Asteroid in _asteroids)//ASTEROIDS
            {
                _spriteBatch.Draw(MainSpritesheet, Asteroid._collisionBox, asteroidDrawRectangle, Color.White, 0, Asteroid._rotationOrigin, effect, depth);
                if (Asteroid._explosion._active == true) 
                {
                    _spriteBatch.Draw(MainSpritesheet, Asteroid._explosion._rectangle, Asteroid._explosion._drawRectangle, Color.White, Asteroid._explosion._rotation, Asteroid._rotationOrigin, effect, depth);
                }
            }
            foreach (Rocket rocket in gameController.UFO.rockets) 
            {
                _spriteBatch.Draw(MainSpritesheet, rocket._positionBox, rocket._drawRectangle, Color.White, rocket._rotation, rocket._rotaionOrigin, effect, depth);
            }
            _spriteBatch.Draw(MainSpritesheet, gameController.UFO._rectangle, gameController.UFO._drawRectangle, Color.White);
            if (gameController.CurrentGameState == GameController.gameState.menu ) 
            {               
                _spriteBatch.DrawString(Font, "Highscore:" + gameController.Highscore._score, new Vector2(164, 125), Color.White);
                _spriteBatch.DrawString(Font, "Your Score:" + gameController.CurrentScore._score, new Vector2(164, 164), Color.White);
                _spriteBatch.DrawString(Font, "Start? Y/N", new Vector2(164, 300), Color.White);
            }
            else if (gameController.CurrentGameState == GameController.gameState.firstMenu) 
            {
                _spriteBatch.Draw(MainSpritesheet, titleRectangle, titleDrawRectanlge = AnimateTitleScreen(), Color.White);
                _spriteBatch.DrawString(Font, "Author: Sivert L.V.", new Vector2 (0, 660), Color.White);
                _spriteBatch.DrawString(Font, "Start? Y/N", new Vector2(175, 300), Color.White);
            }
            else if (gameController.CurrentGameState == GameController.gameState.inGame) 
            {
                _spriteBatch.DrawString(Font, "Score:" + gameController.CurrentScore._score, new Vector2(10, 10), Color.White);
            }
            _spriteBatch.Draw(MainSpritesheet, gameController.ship._shipBox, shipRectangle, Color.White, gameController.ship._rotation, gameController.ship._rotationOrigin, effect, depth); //PLAYERSHIP
                    
            base.Draw(gameTime);
            _spriteBatch.End();
        }
        private Rectangle AnimateTitleScreen() 
        {           
            _titleTime++;
            if (_titleTime < 30) 
            {
                if (_titleTime == 60)
                {
                    _titleTime = 0;
                }
                return new Rectangle(0, 71, 63, 16);
            }
            else if (_titleTime > 30)
            {
                if (_titleTime == 60)
                {
                    _titleTime = 0;
                }
                return new Rectangle(0, 87, 63, 16); 
            }
            else 
            {
                return new Rectangle(0, 87, 63, 16);
            }
        }
    }
}
