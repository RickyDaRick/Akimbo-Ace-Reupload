using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using static Akimbo_Ace.AkimboAce;
using static Akimbo_Ace.ExtendedUtil;
using System.Linq;
using System.Diagnostics;

namespace Akimbo_Ace.GameState
{
    enum EnemyState
    {
        Fight,
        Idle,
        Pace,
        Search,
        Confused,
        IdleSearch,
        ActiveSearch,
        Walk,
        Guard,
    }
    internal class Enemy: GameObject
    {
        private Texture2D torso;
        private Texture2D arm;
        private Texture2D arm2;
        private Texture2D arm3;
        private Texture2D death;
        private Vector2 center;
        private Vector2 velocity;
        private Vector2 armOffset;
        private float trueArmAngle;
        private Vector2 positionSmoothed;
        private Random rng;
        private float direction;
        private float armRecoil;
        private float setRandom;
        private float opacity;
        private float redRotation;
        private float tick;
        private float deathOpacity;
        private float rateOfFire;
        private bool destroyed;
        private bool died;
        private Vector2 originalVelocity;
        private float lastDistanceToTarget = float.MaxValue;
        private float stuckTimer = 0f;
        private Vector2 currentTarget;
        private bool usingDetour = false;
        public float DistanceToPlayer { get; private set; }
        public float Health { get; set; }
        public EnemyState State { get; set; }
        public bool TopDetected { get; set; }
        public bool LeftDetected { get; set; }
        public bool RightDetected { get; set; }
        public bool BottomDetected { get; set; }
        public new Vector2 Position { get => positionSmoothed - center; }
        public bool PlayerDetected { get; set; }
        public Vector2 PlayerLastSeen { get; set; }
        public Vector3 CollisionForce { get; set; }
        public float PlayerDetectDistance { get; set; }
        public float Flash { get; set; }
        /// <summary>
        /// The world position of the tip of the gun.
        /// </summary>
        public Vector2 GunTip { get; private set; }
        /// <summary>
        /// Initializes a new instance of the Player class with the specified textures, position, rotation, and
        /// rendering layer.
        /// </summary>
        /// <param name="torso">The texture to use for the player's torso. Cannot be null.</param>
        /// <param name="leftArm">The texture to use for the player's left arm. Cannot be null.</param>
        /// <param name="rightArm">The texture to use for the player's right arm. Cannot be null.</param>
        /// <param name="position">The initial position of the player, specified as a point in world coordinates.</param>
        /// <param name="rotation">The initial rotation of the player, in radians.</param>
        /// <param name="layer">The rendering layer depth for the player. A lower value draws the player behind objects with higher values.
        /// The default is 0.</param>
        public Enemy(Dictionary<string, Texture2D> textures, Vector2 position, float rotation, float layer = 0) :
            base(position, rotation, layer)
        {
            destroyed = false;
            Health = 100;
            rng = new Random(GetHashCode());
            torso = textures["EnemyTorsoBank"];
            arm = textures["EnemyArmSmg1"];
            death = textures["Skull"];
            arm2 = textures["EnemyArmSmg2"];
            arm3 = textures["EnemyArmSmg3"];
            scale = new Vector2(0.45f, 0.45f);
            this.position = position;
            this.rotation = rotation;
            this.layer = layer;
            center = new Vector2((float)(torso.Width * scale.X) / 2, (float)(torso.Height * scale.Y) / 2);
            velocity = Vector2.Zero;
            armOffset = Vector2.Zero;
            trueArmAngle = 0;
            positionSmoothed = this.position;
            armRecoil = 0;
            Speed = 500f;
            State = EnemyState.Idle;
            direction = rotation;
            armOffset = new Vector2(0.0f, -50 * scale.Y);
            setRandom = 0;
            tick = 0;
            opacity = 0;
            originalVelocity = Vector2.Zero;
            redRotation = 0;
            RandomizeAngle();
            rateOfFire = 0.3f;
            deathOpacity = 1.0f;
            died = false;
            currentTarget = PlayerLastSeen;
            usingDetour = false;
            stuckTimer = 0f;
            lastDistanceToTarget = float.MaxValue;
            Flash = 0;
        }
        public void SetSearch()
        {
            currentTarget = PlayerLastSeen;
            usingDetour = false;
            stuckTimer = 0f;
            lastDistanceToTarget = float.MaxValue;
        }
        private void RandomizeAngle()
        {
            float rotary = -1;
            if (!(TopDetected && RightDetected && LeftDetected && BottomDetected))
            {
                while (rotary == -1)
                {
                    rotary = rng.Next(4);
                    if (rotary == 0 && RightDetected) rotary = -1;
                    if (rotary == 1 && TopDetected) rotary = -1;
                    if (rotary == 2 && BottomDetected) rotary = -1;
                    if (rotary == 3 && LeftDetected) rotary = -1;
                }
            }
            if (rotary == 0) direction = ((float)rng.NextDouble() * MathF.PI / 2) + MathF.PI / 4;
            if (rotary == 1) direction = ((float)rng.NextDouble() * MathF.PI / 2) - MathF.PI / 4;
            if (rotary == 2) direction = ((float)rng.NextDouble() * MathF.PI / 2) + 3 * MathF.PI / 4;
            if (rotary == 3) direction = ((float)rng.NextDouble() * MathF.PI / 2) + 5 * MathF.PI / 4;
        }
        private void RandomizeVelocity()
        {
            float rot = 0;
            float rotary = -1;
            if (!(TopDetected && RightDetected && LeftDetected && BottomDetected))
            {
                while (rotary == -1)
                {
                    rotary = rng.Next(4);
                    if (rotary == 0 && RightDetected) rotary = -1;
                    if (rotary == 1 && TopDetected) rotary = -1;
                    if (rotary == 2 && BottomDetected) rotary = -1;
                    if (rotary == 3 && LeftDetected) rotary = -1;
                }
            }
            if (rotary == 0) rot = ((float)rng.NextDouble() * MathF.PI / 2) + MathF.PI / 4;
            if (rotary == 1) rot = ((float)rng.NextDouble() * MathF.PI / 2) - MathF.PI / 4;
            if (rotary == 2) rot = ((float)rng.NextDouble() * MathF.PI / 2) + 3 * MathF.PI / 4;
            if (rotary == 3) rot = ((float)rng.NextDouble() * MathF.PI / 2) + 5 * MathF.PI / 4;
            Vector2 unit = new Vector2(MathF.Sin(rot), -MathF.Cos(rot));
            unit.Normalize();
            originalVelocity = unit * 7;
        }
        private bool AboutToCollide()
        {
            if (RightDetected && IsAngleBetween(direction, MathF.PI / 4, 3 * MathF.PI / 4)) return true;
            if (TopDetected && IsAngleBetween(direction, -MathF.PI / 4, MathF.PI / 4)) return true;
            if (BottomDetected && IsAngleBetween(direction, 3 * MathF.PI / 4, 5 * MathF.PI / 4)) return true;
            if (LeftDetected && IsAngleBetween(direction, 5 * MathF.PI / 4, 7 * MathF.PI / 4)) return true;
            float rot = MathF.Atan2(originalVelocity.Y, originalVelocity.X);
            if (RightDetected && IsAngleBetween(rot, MathF.PI / 4, 3 * MathF.PI / 4)) return true;
            if (TopDetected && IsAngleBetween(rot, -MathF.PI / 4, MathF.PI / 4)) return true;
            if (BottomDetected && IsAngleBetween(rot, 3 * MathF.PI / 4, 5 * MathF.PI / 4)) return true;
            if (LeftDetected && IsAngleBetween(rot, 5 * MathF.PI / 4, 7 * MathF.PI / 4)) return true;
            return false;
        }
        public override void Update()
        {
            if (Health <= 0.0f) return;
            tick += AkimboAce._delta;
            DistanceToPlayer = Vector2.Distance(AkimboAce.Game.PlayerPosition, position - center);
            if (PlayerDetected && State != EnemyState.Fight)
            {
                State = EnemyState.Fight;
                AkimboAce.Game.CreateParticle("exclaim", false, false, Position, 0);
            }
            switch (State)
            {
                case EnemyState.Idle:
                    velocity = Lerp(velocity, Vector2.Zero, AkimboAce._delta * 7);
                    if (rng.Next(250) == 50) RandomizeAngle();
                    if (rng.Next(1500) == 50) State = EnemyState.Walk;
                    if (rng.Next(1000) == 50)
                    {
                        float temp = direction;
                        RandomizeAngle();
                        setRandom = direction;
                        direction = temp;
                        State = EnemyState.IdleSearch;
                    }
                    break;
                //FIX: Make it so PlayerLastSeen is not overlapping any static objects.
                case EnemyState.Confused:
                    velocity = Lerp(velocity, Vector2.Zero, AkimboAce._delta * 7);
                    if (rng.Next(50) == 10) RandomizeAngle();
                    if (rng.Next(500) == 10 || AkimboAce.Game.GameStatus != "none") State = EnemyState.Idle;
                    if (rng.Next(50) == 10)
                    {
                        PlayerLastSeen = Position + new Vector2(MathF.Cos(rotation), -MathF.Sin(rotation)) * rng.Next(300);
                        State = EnemyState.Search;
                        SetSearch();
                        originalVelocity = Vector2.Zero;
                    }
                    if (rng.Next(1500) == 50) State = EnemyState.Walk;
                    if (rng.Next(1000) == 50)
                    {
                        float temp = direction;
                        RandomizeAngle();
                        setRandom = direction;
                        direction = temp;
                        State = EnemyState.IdleSearch;
                    }
                    break;
                case EnemyState.Walk:
                    Vector2 unit = new Vector2(MathF.Sin(rotation), -MathF.Cos(rotation));
                    unit.Normalize();
                    velocity = Lerp(velocity, unit, AkimboAce._delta * 7);
                    if (rng.Next(250) == 50) State = EnemyState.Idle;
                    if (AboutToCollide() && rng.Next(10) == 5) RandomizeAngle();
                    if (rng.Next(1000) == 50)
                    {
                        float temp = direction;
                        RandomizeAngle();
                        setRandom = direction;
                        direction = temp;
                        State = EnemyState.IdleSearch;
                    }
                    break;
                case EnemyState.Search:
                    if (AkimboAce.Game.GameStatus != "none")
                    {
                        State = EnemyState.Idle;
                        break;
                    }
                    if (!usingDetour) currentTarget = PlayerLastSeen;
                    Vector2 toTarget = currentTarget - Position;
                    float dist = toTarget.Length();
                    if (dist > 0) toTarget /= dist;
                    stuckTimer += AkimboAce._delta;
                    lastDistanceToTarget = dist;
                    if (stuckTimer > 1f)
                    {
                        State = EnemyState.Confused;
                        break;
                    }
                    if (usingDetour && Vector2.Distance(Position, currentTarget) < 50f)
                    {
                        usingDetour = false;
                        currentTarget = PlayerLastSeen;
                    }
                    Vector2 desired = toTarget;
                    if (AboutToCollide()) {
                        Vector2 avoid = Vector2.Zero;
                        if (RightDetected) avoid += new Vector2(-1, 0);
                        if (LeftDetected) avoid += new Vector2(1, 0);
                        if (TopDetected) avoid += new Vector2(0, 1);
                        if (BottomDetected) avoid += new Vector2(0, -1);
                        desired = toTarget + avoid * 1.5f;
                        if (desired == Vector2.Zero)
                        {
                            if (!LeftDetected) desired = new Vector2(-1, 0);
                            else if (!RightDetected) desired = new Vector2(1, 0);
                            else if (!TopDetected) desired = new Vector2(0, -1);
                            else if (!BottomDetected) desired = new Vector2(0, 1);
                            else desired = new Vector2(1, 0);
                        }
                    }
                    desired.Normalize();
                    velocity = Lerp(velocity, desired * 6, AkimboAce._delta * 7);
                    direction = MathF.Atan2(toTarget.Y, toTarget.X) + MathF.PI / 2;
                    if (!usingDetour && Vector2.Distance(Position, PlayerLastSeen) < 25)
                    {
                        State = EnemyState.Confused;
                        AkimboAce.Game.CreateParticle("question", false, false, Position, 0);
                    }
                    break;
                case EnemyState.Fight:
                    if (AkimboAce.Game.GameStatus != "none") break;
                    PlayerLastSeen = AkimboAce.Game.PlayerPosition;
                    if (AkimboAce.Game.GameStatus != "none") State = EnemyState.Idle;
                    rateOfFire -= AkimboAce._delta;
                    if(rateOfFire < 0)
                    {
                        AkimboAce.Game.CreateBullet(GetHashCode(), false, GunTip, trueArmAngle + ((rng.Next(100) / 100f) * 0.35f) - 0.175f, false);
                        rateOfFire = 0.06f;
                        if (rng.Next(50) == 25) rateOfFire = 1.50f;
                    }
                    direction = MathF.Atan2(AkimboAce.Game.PlayerPosition.Y - GunTip.Y, AkimboAce.Game.PlayerPosition.X - GunTip.X) + MathF.PI / 2;
                    if (DistanceToPlayer > 400)
                    {
                        unit = new Vector2(MathF.Sin(rotation), -MathF.Cos(rotation));
                        unit.Normalize();
                        originalVelocity = unit * 6;
                        
                    }
                    else
                    {
                        if (rng.Next(50) == 25 || AboutToCollide()) RandomizeVelocity();
                        if(DistanceToPlayer < 200) direction = MathF.Atan2(AkimboAce.Game.PlayerPosition.Y - position.Y, AkimboAce.Game.PlayerPosition.X - position.X) + MathF.PI / 2;
                    }
                    velocity = Lerp(velocity, originalVelocity, AkimboAce._delta * 7);
                    if (!PlayerDetected)
                    {
                        originalVelocity = Vector2.Zero;
                        State = EnemyState.Search;
                        SetSearch();
                        AkimboAce.Game.CreateParticle("question", false, false, Position, 0);
                    }
                    break;
                case EnemyState.IdleSearch:
                    if (rng.Next(1000) == 50) State = EnemyState.Idle;
                    if (rng.Next(1500) == 50) State = EnemyState.Walk;
                    velocity = Lerp(velocity, Vector2.Zero, AkimboAce._delta * 7);
                    direction = RadialLerp(direction, setRandom, AkimboAce._delta * 0.2f);
                    break;
            }
            rotation = RadialLerp(rotation, direction, 4 * AkimboAce._delta);
            if(State == EnemyState.Walk) trueArmAngle = RadialLerp(trueArmAngle, direction + MathF.Sin(5 * tick) / 6, 10 * AkimboAce._delta);
            else if (State == EnemyState.Search) trueArmAngle = RadialLerp(trueArmAngle, direction + MathF.Sin(10 * tick) / 3, 10 * AkimboAce._delta);
            else trueArmAngle = RadialLerp(trueArmAngle, direction, 10 * AkimboAce._delta);
            trueArmAngle = Math.Clamp(trueArmAngle, rotation - MathF.PI / 8, rotation + MathF.PI / 8);
            GunTip = (positionSmoothed - center - Rotate(armOffset + new Vector2(-90.0f * scale.X, 0.0f), trueArmAngle)) + new Vector2(MathF.Sin(trueArmAngle), -MathF.Cos(trueArmAngle)) * 120;
            position += velocity * AkimboAce._delta * 60;
            position += new Vector2(CollisionForce.X, CollisionForce.Y);
            positionSmoothed = Lerp(positionSmoothed, position, 17 * AkimboAce._delta);
            Rotation = trueArmAngle;
            Flash = Lerp(Flash, 0, AkimboAce._delta * 10);
        }
        private void Destroy()
        {
            destroyed = true;
            try { AkimboAce.Game.Destroy(AkimboAce.Game.FindObject(GetHashCode())); }
            catch { Console.WriteLine("Enemy not found in gameObject list"); }
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if(Health <= 0.0f)
            {
                if (!died)
                {
                    died = true;
                    AkimboAce.Game.CurrentEnemyCount--;
                }
                spriteBatch.Draw(death, positionSmoothed - center, null, Color.White * deathOpacity, 0, new Vector2(death.Width / 2, death.Height / 2), (scale / 2f) * 0.75f, SpriteEffects.None, 0.01f);
                deathOpacity = Lerp(deathOpacity, 0, AkimboAce._delta * 0.5f);
                if (deathOpacity < 0.01f && !destroyed) Destroy();
                return;
            }
            DebugDraw.DrawLine(spriteBatch, AkimboAce.pixel, Position + new Vector2(-75, 100) * scale, Position + new Vector2(75, 100) * scale, Color.Red, 4, 0.9f);
            DebugDraw.DrawLine(spriteBatch, AkimboAce.pixel, Position + new Vector2(-75, 100) * scale, Position + new Vector2((Health * 3 / 2) - 75, 100) * scale, Color.Green, 4, 0.905f);
            if (rateOfFire < 0.02)
            {
                spriteBatch.Draw(arm, positionSmoothed - center - Rotate(armOffset, trueArmAngle) + new Vector2(MathF.Cos(trueArmAngle), -MathF.Sin(trueArmAngle)) * armRecoil, null, Color.White, trueArmAngle, new Vector2(arm.Width / 2, arm.Height * 7.3f / 8), scale, SpriteEffects.None, layer - 0.01f);
                spriteBatch.Draw(arm, positionSmoothed - center - Rotate(armOffset, trueArmAngle) + new Vector2(MathF.Cos(trueArmAngle), -MathF.Sin(trueArmAngle)) * armRecoil, null, Color.Red * Flash, trueArmAngle, new Vector2(arm.Width / 2, arm.Height * 7.3f / 8), scale, SpriteEffects.None, layer + 0.01f);
            }
            else if (rateOfFire < 0.04)
            {
                spriteBatch.Draw(arm2, positionSmoothed - center - Rotate(armOffset, trueArmAngle) + new Vector2(MathF.Cos(trueArmAngle), -MathF.Sin(trueArmAngle)) * armRecoil, null, Color.White, trueArmAngle, new Vector2(arm.Width / 2, arm.Height * 7.3f / 8), scale, SpriteEffects.None, layer - 0.01f);
                spriteBatch.Draw(arm2, positionSmoothed - center - Rotate(armOffset, trueArmAngle) + new Vector2(MathF.Cos(trueArmAngle), -MathF.Sin(trueArmAngle)) * armRecoil, null, Color.Red * Flash, trueArmAngle, new Vector2(arm.Width / 2, arm.Height * 7.3f / 8), scale, SpriteEffects.None, layer + 0.01f);
            }
            else
            {
                spriteBatch.Draw(arm3, positionSmoothed - center - Rotate(armOffset, trueArmAngle) + new Vector2(MathF.Cos(trueArmAngle), -MathF.Sin(trueArmAngle)) * armRecoil, null, Color.White, trueArmAngle, new Vector2(arm.Width / 2, arm.Height * 7.3f / 8), scale, SpriteEffects.None, layer - 0.01f);
                spriteBatch.Draw(arm3, positionSmoothed - center - Rotate(armOffset, trueArmAngle) + new Vector2(MathF.Cos(trueArmAngle), -MathF.Sin(trueArmAngle)) * armRecoil, null, Color.Red * Flash, trueArmAngle, new Vector2(arm.Width / 2, arm.Height * 7.3f / 8), scale, SpriteEffects.None, layer + 0.01f);
            }
            spriteBatch.Draw(torso, positionSmoothed - center, null, Color.White, rotation, new Vector2(torso.Width / 2, torso.Height / 2), scale, SpriteEffects.None, layer);
            spriteBatch.Draw(torso, positionSmoothed - center, null, Color.Red * Flash, rotation, new Vector2(torso.Width / 2, torso.Height / 2), scale, SpriteEffects.None, layer + 0.01f);
            if (State == EnemyState.Fight)
            {
                redRotation += AkimboAce._delta * 10f;
                Vector2 center = new Vector2((float)(torso.Width * scale.X * 0.97) / 2, (float)(torso.Height * scale.Y * 0.97) / 2) + new Vector2(MathF.Cos(redRotation), -MathF.Sin(redRotation)) * 2;
                opacity = Lerp(opacity, 0.50f, AkimboAce._delta * 20);
                spriteBatch.Draw(arm, positionSmoothed - center - Rotate(armOffset, trueArmAngle) + new Vector2(MathF.Cos(trueArmAngle), -MathF.Sin(trueArmAngle)) * armRecoil, null, Color.Red * opacity, trueArmAngle, new Vector2(arm.Width / 2, arm.Height * 7.3f / 8), scale * 1.03f, SpriteEffects.None, layer - 0.06f);
                spriteBatch.Draw(torso,  positionSmoothed - center, null, Color.Red * opacity, rotation, new Vector2(torso.Width / 2, torso.Height / 2), scale * 1.03f, SpriteEffects.None, layer - 0.05f);
            } 
            else opacity = Lerp(opacity, 0, AkimboAce._delta * 7);
        }
        public CircleF GetTorsoShape()
        {
            return new CircleF(positionSmoothed - center, (torso.Width * scale.X) / 2f);
        }
        public RectangleF GetTopDetection()
        {
            return new RectangleF(positionSmoothed - 2 * center + new Vector2(0, -50f * scale.Y - 125f * scale.Y), new Vector2(torso.Width * scale.X / 1.4f, 125f * scale.Y));
        }
        public RectangleF GetRightDetection()
        {
            return new RectangleF(positionSmoothed - 2 * center + new Vector2(torso.Width * scale.X / 1.4f + 50f * scale.X, 0), new Vector2(125f * scale.X, torso.Height * scale.Y / 1.4f));
        }
        public RectangleF GetBottomDetection()
        {
            return new RectangleF(positionSmoothed - 2 * center + new Vector2(0, torso.Height * scale.Y / 1.4f + 50f * scale.Y), new Vector2(torso.Width * scale.X / 1.4f, 125f * scale.Y));
        }
        public RectangleF GetLeftDetection()
        {
            return new RectangleF(positionSmoothed - 2 * center + new Vector2(-50f * scale.X - 125f * scale.X, 0), new Vector2(125f * scale.X, torso.Height * scale.Y / 1.4f));
        }
        public RectangleF GetPlayerDetection()
        {
            Vector2 enemyCenter = positionSmoothed - center;
            Vector2 playerPos = AkimboAce.Game.PlayerPosition;
            Vector2 delta = playerPos - enemyCenter;
            float distance = delta.Length();
            if (distance == 0) return new RectangleF(enemyCenter, new Vector2(1, 1));
            float clampedDistance = MathF.Min(distance, PlayerDetectDistance);
            Vector2 direction = delta / distance;
            Vector2 endPoint = enemyCenter + direction * clampedDistance;
            Vector2 mid = (enemyCenter + endPoint) / 2f;
            float angle = MathF.Atan2(direction.Y, direction.X);
            Vector2 size = new Vector2(clampedDistance, 1f);
            return new RectangleF(mid - size / 2f, size, angle);
        }
    }
}
