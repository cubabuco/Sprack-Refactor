using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Sprack.Game
{
    //The Players ship.
    public class Ship : Sprite
    {
        public override Rectangle Shape => ShipShape;

        private static readonly Rectangle ShipShape =
            new Rectangle(0, 0, 8, 8);
        public override Rectangle HitBox =>
            new Rectangle(Convert.ToInt32(XPosition), Convert.ToInt32(YPosition), 32, 32);

        public override Vector2 RotationOrigin => RotationOriginSpin;

        private static readonly Vector2 RotationOriginSpin =
            new Vector2(4, 4);

        public Ship()
        {
            XPosition = 350;
            YPosition = 350;
            ShipState = State.alive;
            for (int i = 0; i < 30; i++)
            {
                Bullet bullet = new Bullet();
                ShipBullets[i] = bullet;
            }
        }
        
        public Bullet[] ShipBullets = new Bullet[30];
        public List<ThrustParticle> ThrustParticles = new List<ThrustParticle>();
        private int _nextBulletIndex;                //Keeps track of what bullet to fire from the shipBullets array
        private int _localTick;
        private int _bulletTick;
        private int _tickSinceLastTeleport;
        
        public State ShipState;
        private Single _oldRotation;
        private double _xVector;
        private double _yVector;
        private double _speed;
        private const double MaxSpeed = 10.0f;
        private const double SpaceResistance = 0.02f;
        
        public void CheckUserInput(Asteroid[] asteroids, Rectangle topRectangle, Rectangle bottomRectangle, Rectangle leftRectangle, Rectangle rightRectangle)
        {
            _localTick++;
            if (Rotation >= 6.3f)
            {
                Rotation = 0.0f;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D) && !Keyboard.GetState().IsKeyDown(Keys.W))
            {
                Rotation += 0.07f;
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.A) && !Keyboard.GetState().IsKeyDown(Keys.W))
            {
                Rotation -= 0.07f;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.W))
            {
                if (Math.Abs(_oldRotation - Rotation) > 0.01)
                {
                    _speed = 0;
                }
                _oldRotation = Rotation;
                if (_speed < MaxSpeed)
                {
                    _speed += 0.15f;
                }
                Move();
                ThrustParticle thrustParticle = new ThrustParticle();
                ThrustParticles.Add(thrustParticle);
                thrustParticle.Spawn(XPosition, YPosition);
            }
            else if (!Keyboard.GetState().IsKeyDown(Keys.W))
            {
                Drift();
                if (_speed >= 0)
                {
                    _speed -= SpaceResistance;
                }
                else if (_speed < 1.2f && _speed != 0)
                {
                    _speed -= SpaceResistance * _speed;
                }
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Space) && _bulletTick + 25 < _localTick)
            {
                _bulletTick = _localTick;
                Shoot();
            }
            CheckCollision(asteroids);
            Teleport();
            _tickSinceLastTeleport++;
        }

        public void CheckCollision(Asteroid[] asteroids)
        {
            foreach (var asteroid in asteroids)
            {
                if (HitBox.Intersects(asteroid.HitBox))
                {
                    ShipDie();
                }
            }
        }

        private void Drift()
        {
            _xVector = Math.Sin(_oldRotation);
            _yVector = Math.Cos(_oldRotation);
            XPosition += _xVector * _speed;
            YPosition -= _yVector * _speed;

        }

        private void Move()
        {
            _xVector = Math.Sin(Rotation);
            _yVector = Math.Cos(Rotation);
            XPosition += _xVector * _speed;
            YPosition -= _yVector * _speed;
            if (ThrustParticles.Count == 50)
            {
                ThrustParticles.RemoveAt(0);
            }
        }

        private void Shoot()
        {
            if (_nextBulletIndex == ShipBullets.Length)
            {
                _nextBulletIndex = 0;
            }
            ShipBullets[_nextBulletIndex].Shoot(Rotation, ref _speed, XPosition, YPosition);
            _nextBulletIndex++;
        }

        private void ShipDie()
        {
            ShipState = State.dead;
            XPosition = -1000;
            YPosition = -1000;
        }

        private void Teleport()
        {
            if (_tickSinceLastTeleport > 60)
            {
                if (XPosition < -23)
                {
                    XPosition = 723;
                    _tickSinceLastTeleport = 0;
                }
                else if (XPosition > 723)
                {
                    XPosition = -23;
                    _tickSinceLastTeleport = 0;
                }
                if (YPosition < -23)
                {
                    YPosition = 723;
                    _tickSinceLastTeleport = 0;
                }
                else if (YPosition > 723)
                {
                    YPosition = -23;
                    _tickSinceLastTeleport = 0;
                }
            }
        }

        public void Resurrect()
        {
            ShipState = State.alive;
            XPosition = 350;
            YPosition = 350;
            _speed = 0;
        }

        public bool CheckIfShipIsDead()
        {
            if (ShipState == State.dead)
            {
                return true;
            }
            return false;
        }
    }
}