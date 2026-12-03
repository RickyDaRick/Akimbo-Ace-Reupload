using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using static Akimbo_Ace.ExtendedUtil;
namespace Akimbo_Ace.GameState
{
    /// <summary>
    /// Represents a player character in the game world, providing functionality for rendering and updating its state.
    /// </summary>
    /// <remarks>The Player class extends GameObject and is intended for use within the game's internal logic.
    /// It manages the player's position, rotation, texture, and rendering layer. Instances of Player should be created
    /// with a valid texture and initial position.</remarks>
    internal class Player : GameObject
    {
        private Texture2D torso;
        private Texture2D leftArm;
        private Texture2D rightArm;
        private Texture2D dead;
        private Texture2D cursor;
        private Vector2 center;
        private float gunAngle;
        private float gunAngleSmooth;
        private Vector2 velocity;
        private Vector2 leftArmOffset;
        private Vector2 rightArmOffset;
        //Rotation Lerp
        private float rightArmCollider;
        private float leftArmCollider;
        private float TrueLeftArmAngle;
        private float TrueRightArmAngle;
        //Position Lerp
        private Vector2 PositionSmoothed;
        //Recoilers
        private float leftArmRecoil;
        private float rightArmRecoil;
        public bool Alive { get; set; }
        public float Health { get; set; }
        public float Flash { get; set; }
        public int HashOfKiller { get; set; }
        /// <summary>
        /// Gets the current angle of the gun, in radians.
        /// </summary>
        public float GunAngle { get => gunAngleSmooth; }
        /// <summary>
        /// The world position of the tip of the left gun.
        /// </summary>
        public Vector2 LeftGunTip { get; private set; }
        /// <summary>
        /// The world position of the tip of the right gun.
        /// </summary>
        public Vector2 RightGunTip { get; private set; }
        /// <summary>
        /// The exact, unsmoothed position minus the halved texture size.
        /// </summary>
        public new Vector2 Position { get; private set; }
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
        public Player(Dictionary<string, Texture2D> textures, Vector2 position, float rotation, float layer = 0) :
            base(position, rotation, layer)
        {
            Alive = true;
            torso = textures["PlayerTorso"];
            leftArm = textures["PlayerLeftArm"];
            rightArm = textures["PlayerRightArm"];
            dead = textures["Skull"];
            cursor = textures["HUD_Head"];
            scale = new Vector2(0.25f, 0.25f);
            this.position = position;
            this.rotation = rotation;
            this.layer = layer;     
            center = new Vector2((float)(torso.Width * scale.X) / 2, (float)(torso.Height * scale.Y) / 2);
            gunAngle = 0;
            gunAngleSmooth = 0;
            velocity = Vector2.Zero;
            leftArmOffset = Vector2.Zero;
            rightArmOffset = Vector2.Zero;
            leftArmCollider = 0;
            rightArmCollider = 0;
            TrueLeftArmAngle = 0;
            TrueRightArmAngle = 0;
            PositionSmoothed = this.position;
            leftArmRecoil = 0;
            rightArmRecoil = 0;
            Health = 100;
        }
        public override void Update()
        {
            if (!Alive) return;
            //Changes the gun angle if Q, E, or Scroll Wheel inputs are triggered.
            if (!AkimboAce.Game.MovementTagged)
            {
                rotation = RadialLerp(rotation, MathF.Atan2((AkimboAce.currentMouseState.Y - (AkimboAce._screenCenter).Y), (AkimboAce.currentMouseState.X - (AkimboAce._screenCenter).X))-MathF.PI/2, 10 * AkimboAce._delta);
                if (AkimboAce.currentKeyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Q)) gunAngle += MathF.PI / 50;
                if (AkimboAce.currentKeyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.E)) gunAngle -= MathF.PI / 50;
                if (AkimboAce.MouseJustScrolled() == 1) gunAngle += MathF.PI / 25;
                if (AkimboAce.MouseJustScrolled() == -1) gunAngle -= MathF.PI / 25;
            }
            //Finds Left & Right Arm collisions and adds resultant torques.
            Vector3 leftArm = AkimboAce.Game.LeftArmCollision();
            Vector3 rightArm = AkimboAce.Game.RightArmCollision();
            leftArmCollider += leftArm.Z * 0.022f;
            rightArmCollider += -rightArm.Z * 0.022f;
            leftArmCollider *= 0.9f;
            rightArmCollider *= 0.9f;
            leftArmRecoil = Lerp(leftArmRecoil, 0, AkimboAce._delta * 7.0f);
            rightArmRecoil = Lerp(rightArmRecoil, 0, AkimboAce._delta * 7.0f);
            //Changes the gun angle based on recoil and collision torques.
            gunAngle += (leftArmCollider + rightArmCollider) / 150.0f;
            if (gunAngle > MathF.PI/2) gunAngle = MathF.PI/2;
            else if (gunAngle < -MathF.PI / 14) gunAngle = -MathF.PI / 14;
            gunAngleSmooth = Lerp(gunAngleSmooth, gunAngle, 15 * AkimboAce._delta);
            //Changes player position based on movement key presses and collision.
            velocity.X = Lerp(velocity.X, AkimboAce.PlayerMovement().X, 15 * AkimboAce._delta);
            velocity.Y = Lerp(velocity.Y, AkimboAce.PlayerMovement().Y, 15 * AkimboAce._delta);
            position += velocity;
            Vector3 collisionForce = AkimboAce.Game.PlayerTorsoCollision();
            collisionForce -= leftArm;
            collisionForce -= rightArm;
            position += new Vector2(collisionForce.X, collisionForce.Y);
            PositionSmoothed += new Vector2(collisionForce.X, collisionForce.Y);
            if (collisionForce == Vector3.Zero) Speed = Lerp(Speed, 700f, 25 * AkimboAce._delta);
            else Speed = Lerp(Speed, 600f, 25 * AkimboAce._delta);
            //Sets the arm angles and offsets need for drawing and collision shapes.
            TrueLeftArmAngle = rotation - MathF.PI - Math.Clamp(GunAngle + leftArmCollider, -MathF.PI / 14, MathF.PI / 2 + MathF.PI / 14);
            TrueRightArmAngle = rotation - MathF.PI + Math.Clamp(GunAngle + rightArmCollider, -MathF.PI / 14, MathF.PI / 2 + MathF.PI / 14);
            leftArmOffset.X = MathF.Cos(rotation + MathF.PI / 1) * (150 * scale.X);
            leftArmOffset.Y = MathF.Sin(rotation + MathF.PI / 1) * (150 * scale.Y);
            rightArmOffset.X = MathF.Cos(rotation - MathF.PI / 1) * (150 * scale.X);
            rightArmOffset.Y = MathF.Sin(rotation - MathF.PI / 1) * (150 * scale.Y);
            //Creates Bullet objects and adds recoil to arms if Left and Right Mouse buttons are triggered.
            PositionSmoothed = Lerp(PositionSmoothed, position, 17 * AkimboAce._delta);
            LeftGunTip = (PositionSmoothed - center - leftArmOffset) + new Vector2(MathF.Sin(TrueLeftArmAngle), -MathF.Cos(TrueLeftArmAngle)) * 120;
            RightGunTip = (PositionSmoothed - center + rightArmOffset) + new Vector2(MathF.Sin(TrueRightArmAngle), -MathF.Cos(TrueRightArmAngle)) * 120;
            if (AkimboAce.IsMouseJustPressed("left") && !AkimboAce.Game.MovementTagged && AkimboAce.Game.GameStatus == "none" && !AkimboAce.UI.ButtonHovered)
            {
                AkimboAce.Game.CreateBullet(0, true, LeftGunTip, TrueLeftArmAngle, true);
                leftArmRecoil = -10;
                //AkimboAce.Audio.SoundEffectList.Add(AkimboAce.Audio.PlayerGun.CreateInstance());
               // AkimboAce.Audio.SoundEffectList[AkimboAce.Audio.SoundEffectList.Count - 1].Play();
            }
            if (AkimboAce.IsMouseJustPressed("right") && !AkimboAce.Game.MovementTagged && AkimboAce.Game.GameStatus == "none" && !AkimboAce.UI.ButtonHovered)
            {
                AkimboAce.Game.CreateBullet(0, true, RightGunTip, TrueRightArmAngle, false);
                rightArmRecoil = -10;
               // AkimboAce.Audio.SoundEffectList.Add(AkimboAce.Audio.PlayerGun.CreateInstance());
               // AkimboAce.Audio.SoundEffectList[AkimboAce.Audio.SoundEffectList.Count - 1].Play();
            }
            Position = position - center;
            Rotation = rotation;
            Flash = Lerp(Flash, 0, AkimboAce._delta * 10);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (!Alive) spriteBatch.Draw(dead, PositionSmoothed - center, null, Color.White, 0, new Vector2(dead.Width / 2, dead.Height / 2), scale * 0.75f, SpriteEffects.None, 0.01f);
            else
            {
                DebugDraw.DrawLine(spriteBatch, AkimboAce.pixel, PositionSmoothed - center + new Vector2(-75, 100) * (scale * 1.8f), PositionSmoothed - center + new Vector2(75, 100) * (scale * 1.8f), Color.Red, 4, 0.9f);
                DebugDraw.DrawLine(spriteBatch, AkimboAce.pixel, PositionSmoothed - center + new Vector2(-75, 100) * (scale * 1.8f), PositionSmoothed - center + new Vector2((Health * 3 / 2) - 75, 100) * (scale * 1.8f), Color.Green, 4, 0.905f);
                spriteBatch.Draw(leftArm, PositionSmoothed - center - leftArmOffset + new Vector2(MathF.Sin(TrueLeftArmAngle), -MathF.Cos(TrueLeftArmAngle)) * leftArmRecoil, null, Color.White, TrueLeftArmAngle, new Vector2(leftArm.Width / 2, leftArm.Height * 7.3f / 8), scale, SpriteEffects.None, layer - 0.01f);
                spriteBatch.Draw(rightArm, PositionSmoothed - center + rightArmOffset + new Vector2(MathF.Sin(TrueRightArmAngle), -MathF.Cos(TrueRightArmAngle)) * rightArmRecoil, null, Color.White, TrueRightArmAngle, new Vector2(rightArm.Width / 2, rightArm.Height * 7.3f / 8), scale, SpriteEffects.None, layer - 0.01f);
                spriteBatch.Draw(torso, PositionSmoothed - center, null, Color.White, rotation - MathF.PI, new Vector2(torso.Width / 2, torso.Height / 2), scale, SpriteEffects.None, layer);
                spriteBatch.Draw(leftArm, PositionSmoothed - center - leftArmOffset + new Vector2(MathF.Sin(TrueLeftArmAngle), -MathF.Cos(TrueLeftArmAngle)) * leftArmRecoil, null, Color.Red * Flash, TrueLeftArmAngle, new Vector2(leftArm.Width / 2, leftArm.Height * 7.3f / 8), scale, SpriteEffects.None, layer + 0.01f);
                spriteBatch.Draw(rightArm, PositionSmoothed - center + rightArmOffset + new Vector2(MathF.Sin(TrueRightArmAngle), -MathF.Cos(TrueRightArmAngle)) * rightArmRecoil, null, Color.Red * Flash, TrueRightArmAngle, new Vector2(rightArm.Width / 2, rightArm.Height * 7.3f / 8), scale, SpriteEffects.None, layer + 0.01f);
                spriteBatch.Draw(torso, PositionSmoothed - center, null, Color.Red * Flash, rotation - MathF.PI, new Vector2(torso.Width / 2, torso.Height / 2), scale, SpriteEffects.None, layer + 0.01f);
            }
            if (!AkimboAce.Game.MovementTagged && !AkimboAce.Game.IsPaused && AkimboAce.Game.GameStatus == "none")
            {
                spriteBatch.Draw(cursor, LeftGunTip + new Vector2(MathF.Sin(TrueLeftArmAngle), -MathF.Cos(TrueLeftArmAngle)) * Vector2.Distance(AkimboAce._screenCenter, AkimboAce.currentMouseState.Position.ToVector2()), null, Color.White, TrueLeftArmAngle - MathF.PI / 2, new Vector2(cursor.Width / 2, cursor.Height / 2), Vector2.One * 0.15f, SpriteEffects.None, 1f);
                spriteBatch.Draw(cursor, RightGunTip + new Vector2(MathF.Sin(TrueRightArmAngle), -MathF.Cos(TrueRightArmAngle)) * Vector2.Distance(AkimboAce._screenCenter, AkimboAce.currentMouseState.Position.ToVector2()), null, Color.White, TrueRightArmAngle - MathF.PI / 2, new Vector2(cursor.Width / 2, cursor.Height / 2), Vector2.One * 0.15f, SpriteEffects.None, 1f);
            }
        }
        public void Push(Vector3 force)
        {
            position += new Vector2(force.X, force.Y);
            PositionSmoothed += new Vector2(force.X, force.Y);
            Position = position - center;
        }
        public void PushRightArm(Vector3 force)
        {
            position += new Vector2(force.X, force.Y);
            PositionSmoothed += new Vector2(force.X, force.Y);
            rightArmCollider += -force.Z * 0.022f;
            Position = position - center;
        }
        public void PushLeftArm(Vector3 force)
        {
            position += new Vector2(force.X, force.Y);
            PositionSmoothed += new Vector2(force.X, force.Y);
            leftArmCollider += force.Z * 0.022f;
            Position = position - center;
        }
        public CircleF GetTorsoShape()
        {
            return new CircleF(PositionSmoothed - center, (torso.Width * scale.X) / 2.75f);
        }
        public RectangleF GetLeftArmShape()
        {
            float width = leftArm.Width * scale.X*0.5f;
            float height = leftArm.Height * scale.Y * 0.9f;
            Vector2 origin = new Vector2((leftArm.Width * 0.5f) / 2f, (leftArm.Height * 0.9f) * 7.3f / 8f) * scale;
            Vector2 drawPos = PositionSmoothed - center - leftArmOffset + new Vector2(MathF.Sin(TrueLeftArmAngle), -MathF.Cos(TrueLeftArmAngle)) * leftArmRecoil;
            Vector2 rectCenter = drawPos + Rotate(origin - new Vector2(width / 2f, height / 2f), TrueLeftArmAngle + MathF.PI);
            return new RectangleF(rectCenter.X - width / 2f, rectCenter.Y - height / 2f, width, height, TrueLeftArmAngle + MathF.PI);
        }
        public RectangleF GetRightArmShape()
        {
            float width = rightArm.Width * scale.X * 0.5f;
            float height = rightArm.Height * scale.Y * 0.9f;
            Vector2 origin = new Vector2((rightArm.Width * 0.5f) / 2f, (rightArm.Height * 0.9f) * 7.3f / 8f) * scale;
            Vector2 drawPos = PositionSmoothed - center + rightArmOffset + new Vector2(MathF.Sin(TrueRightArmAngle), -MathF.Cos(TrueRightArmAngle)) * rightArmRecoil;
            Vector2 rectCenter = drawPos + Rotate(origin - new Vector2(width / 2f, height / 2f), TrueRightArmAngle + MathF.PI);
            return new RectangleF(rectCenter.X - width / 2f,rectCenter.Y - height / 2f, width, height, TrueRightArmAngle + MathF.PI);
        }
    }
}
