using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Sprack
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        public Vector2 SpawnPos;
        public Ship ship = new Ship();
        private SpriteEffects effect;
        private float depth = 0;
        private Texture2D MainSpritesheet;
        private SpriteFont Font;
        private Rectangle shipRectangle = new Rectangle(0, 0, 8, 8);
        private Rectangle shipBulletRectangle = new Rectangle(9, 0, 1, 3);
        private Rectangle bulletRectangle = new Rectangle(9, 0, 1, 3);
        private Rectangle thrustRectangle = new Rectangle(16, 0, 3, 3);
        private Rectangle asteroidDrawRectangle = new Rectangle(0, 8, 16, 16);
        private Rectangle _OrangeExpParticle = new Rectangle(19, 0, 1, 1);
        private bool paused = false;
        public Asteroid[] _asteroids = new Asteroid[20];
        GameController gameController = new GameController();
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
            gameController.Update(ref ship, ref _asteroids);           
        }
        protected override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullCounterClockwise);
            GraphicsDevice.Clear(Color.Black);
            foreach (ThrustParticle thrustParticle in ship._thrustParticles)//SHIPTHRUSTPARTICLES
            {
                _spriteBatch.Draw(MainSpritesheet, thrustParticle.RectangleBox, thrustRectangle, Color.White, thrustParticle._rotation, thrustParticle._rotationOrigin, effect, depth);
            }
            foreach (Bullet bullet in ship._shipBullets)//SHIPBULLETS
            {
                _spriteBatch.Draw(MainSpritesheet, bullet._bulletBox, bulletRectangle, Color.White, bullet._rotation, bullet._rotationOrigin, effect, depth);
            }
            foreach (Asteroid Asteroid in _asteroids)//ASTEROIDS
            {
                _spriteBatch.Draw(MainSpritesheet, Asteroid._collisionBox, asteroidDrawRectangle, Color.White, Asteroid._spinning, Asteroid._rotationOrigin, effect, depth);
                if (Asteroid._explosion._active == true) 
                {
                    _spriteBatch.Draw(MainSpritesheet, Asteroid._explosion._rectangle, Asteroid._explosion._drawRectangle, Color.White, Asteroid._explosion._rotation, Asteroid._rotationOrigin, effect, depth);
                }
            }
            _spriteBatch.DrawString(Font, "Score: " + , new Vector2(10, 10), Color.White);
            _spriteBatch.Draw(MainSpritesheet, ship._shipBox, shipRectangle, Color.White, ship._rotation, ship._rotationOrigin, effect, depth); //PLAYERSHIP
            
            
            base.Draw(gameTime);
            _spriteBatch.End();
        }
    }
}
