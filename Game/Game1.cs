using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;
using Sprack;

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
        private Rectangle shipRectangle = new Rectangle(0, 0, 8, 8);
        private Rectangle shipBulletRectangle = new Rectangle(9, 0, 1, 3);
        private Rectangle bulletRectangle = new Rectangle(9, 0, 1, 3);
        private Rectangle thrustRectangle = new Rectangle(16, 0, 3, 3);
        private Rectangle asteroidDrawRectangle = new Rectangle(0, 8, 16, 16);
        private bool paused = false;
        private bool gameModeSinglePlayer = true; // Add a 2-Player deathmatch mode? 
        Asteroid asteroid1 = new Asteroid();
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;
            _graphics.PreferredBackBufferWidth = 800;  
            _graphics.PreferredBackBufferHeight = 600;
            effect = SpriteEffects.None;
            _graphics.ApplyChanges();
            asteroid1.Spawn();
        }
        protected override void Initialize()
        {           
            base.Initialize();
        }
        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            MainSpritesheet = Content.Load<Texture2D>("Sprack Spritesheet");
        }
        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Escape) && !paused)
            {
                paused = true;
            }
            else if(paused && Keyboard.GetState().IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Escape)) 
            {
                paused = false;
            }
            if (!paused) 
            {
                ship.CheckUserInput();               
                asteroid1.Behaviour( ref ship._shipBullets);
                foreach (Bullet bullet in ship._shipBullets)
                {
                    bullet.Behaviour();
                }
                base.Update(gameTime);
                foreach (ThrustParticle thrustParticle in ship._thrustParticles)
                {
                    thrustParticle.Behaviour();
                }
            }
        }
        protected override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullCounterClockwise);
            GraphicsDevice.Clear(Color.Black);
            foreach (ThrustParticle thrustParticle in ship._thrustParticles) 
            {
                _spriteBatch.Draw(MainSpritesheet, thrustParticle.RectangleBox, thrustRectangle, Color.White, thrustParticle._rotation, thrustParticle._rotationOrigin, effect, depth);
            }
            foreach (Bullet bullet in ship._shipBullets)
            {
                _spriteBatch.Draw(MainSpritesheet, bullet._bulletBox, bulletRectangle, Color.White, bullet._rotation, bullet._rotationOrigin, effect, depth);
            }
            _spriteBatch.Draw(MainSpritesheet, asteroid1.collisonBox, asteroidDrawRectangle, Color.White, asteroid1._spinning, asteroid1._rotationOrigin, effect, depth);
            base.Draw(gameTime);
            _spriteBatch.Draw(MainSpritesheet, ship._shipBox, shipRectangle, Color.White, ship._rotation, ship._rotationOrigin, effect, depth);
            
            _spriteBatch.End();
        }
    }
}
