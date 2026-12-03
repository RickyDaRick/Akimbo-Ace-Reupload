using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using static Akimbo_Ace.ExtendedUtil;
using System;

namespace Akimbo_Ace.GameState
{
    internal class Door : StaticObject
    {
        private Texture2D texture;
        private Vector2 center;
        private Vector2 hinge;
        private float originalRotation;
        private float length;
        public bool IsSlide { get; private set; }
        /// <summary>
        /// Create a new door object.
        /// </summary>
        /// <param name="IsSlide">Wether the door slides open or not (default is rotate on hinge)</param>
        /// <param name="scale">Scale of the door</param>
        /// <param name="texture">Texture of the door</param>
        /// <param name="position">Position of the door (this will also set hinge)</param>
        /// <param name="rotation">Angle of the door</param>
        /// <param name="layer">Layer the door is drawn on</param>
        public Door(bool IsSlide, Vector2 scale, Texture2D texture, Vector2 position, float rotation, float layer = 0) :
            base(scale, texture, position, rotation, layer)
        {
            Random rng = new Random();
            if(layer == 0) this.layer = 0.6f + rng.Next(0, 11) * 0.01f;
            else this.layer = layer + rng.Next(0, 11) * 0.01f;
            this.texture = texture;
            this.position = position;
            this.rotation = rotation;
            this.scale = scale;
            this.IsSlide = IsSlide;
            center = new Vector2(texture.Width / 2, texture.Height / 2);
            if (texture.Width > texture.Height) length = texture.Width * scale.X;
            else length = texture.Height * scale.Y;
            hinge = position;
            originalRotation = rotation;
        }
        public override void Update()
        {
            float distance = 275f;
            float checkAngle = MathF.Atan2(AkimboAce.Game.PlayerPosition.Y - position.Y, AkimboAce.Game.PlayerPosition.X - position.X);
            if (IsAngleBetween(checkAngle, originalRotation - MathF.PI / 2, originalRotation + MathF.PI / 2)) distance = 425f;
            if (Vector2.Distance(hinge + (center * scale) / 2 + new Vector2(texture.Width, 0.0f), AkimboAce.Game.PlayerPosition) < distance)
            {
                if (IsSlide) position = Lerp(position, hinge + new Vector2(MathF.Sin(rotation) * -length, MathF.Cos(rotation) * length), AkimboAce._delta * 7);
                else rotation = RadialLerp(rotation, originalRotation + (MathF.PI * 5) / 8, AkimboAce._delta * 7);
            }
            else
            {
                if (IsSlide) position = Lerp(position, hinge, AkimboAce._delta * 7);
                else rotation = RadialLerp(rotation, originalRotation, AkimboAce._delta * 7);
            }
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, position, null, Color.White, rotation, new Vector2(center.X, center.Y * 2.0f), scale, SpriteEffects.None, layer);
        }
        public override RectangleF GetRectangle()
        {
            Vector2 centerOffset = new Vector2(center.X, center.Y * 2.0f) - new Vector2(texture.Width / 2f, texture.Height / 2f);
            centerOffset *= scale;
            centerOffset = ExtendedUtil.Rotate(centerOffset, rotation);
            return new RectangleF(position - centerOffset - center*scale, center*scale*2f, rotation);
        }
    }
}