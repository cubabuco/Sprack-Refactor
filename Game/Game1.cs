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
        
        private Texture2D MainSpritesheet;
        private Rectangle shipRectangle = new Rectangle(0, 0, 8, 8);
        private Rectangle shipBulletRectangle = new Rectangle(9, 0, 1, 3);
        private Rectangle bulletRectangle = new Rectangle(9, 0, 1, 3);
        private Rectangle thrustRectangle = new Rectangle(17, 0, 3, 3);
        private bool paused = false;
        private bool gameModeSinglePlayer = true; // Add a 2-Player deathmatch mode?
        
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;
            _graphics.PreferredBackBufferWidth = 800;  
            _graphics.PreferredBackBufferHeight = 600;   
            _graphics.ApplyChanges();
            
        }
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }
        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            MainSpritesheet = Content.Load<Texture2D>("Sprack Spritesheet");
        }
        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Escape))
            {
                paused = true;
            }
            ship.CheckUserInput();
            ship.CheckCollision();
            foreach (Bullet bullet in ship.shipBullets) 
            {
                bullet.Behaviour();
            }
            base.Update(gameTime);
            foreach (ThrustParticle thrustParticle in ship.thrustParticles) 
            {
                thrustParticle.Behaviour();
            }
        }
        protected override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullCounterClockwise);
            GraphicsDevice.Clear(Color.Black);
            foreach (ThrustParticle thrustParticle in ship.thrustParticles) 
            {
                _spriteBatch.Draw(MainSpritesheet, thrustParticle.)
            }
            foreach (Bullet bullet in ship.shipBullets)
            {
                _spriteBatch.Draw(MainSpritesheet, bullet.bulletBox, bulletRectangle, Color.White, bullet.rotation, bullet.rotationOrigin, bullet.effect, bullet.depth);
            }
            base.Draw(gameTime);
            _spriteBatch.Draw(MainSpritesheet, ship.shipBox, shipRectangle, Color.White, ship.rotation, ship.rotationOrigin, ship.effect, ship.depth);
            
            _spriteBatch.End();
        }
    }
}
