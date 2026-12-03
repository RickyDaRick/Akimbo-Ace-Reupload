using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using static Akimbo_Ace.ExtendedUtil;
using System;

namespace Akimbo_Ace.GameState
{
    internal class StaticObject : GameObject
    {
        private Texture2D texture;
        private CollisionShape collisionShape;
        private bool bulletCollision;
        private Vector2 center;
        private Vector2 inset;
        private float originalRatio;
        private bool offset;
        protected Vector2 positionSmoothed;
        protected float rotationSmoothed;
        /// <summary>
        /// 
        /// </summary>
        public CollisionShape CollisionType { get => collisionShape; }
        /// <summary>
        /// Indicates whether bullet collision is enabled.
        /// </summary>
        public bool HasBulletCollision { get => bulletCollision; }
        public float CollisionRatio { get; private set; }
        /// <summary>
        /// Create a new Static Object
        /// </summary>
        /// <param name="collisionShape">Shape of the collision detection area</param>
        /// <param name="bulletCollision">If the static object has arm/bullet collisions or not</param>
        /// <param name="CollisionRatio">The ratio of resultant colliding forces affecting the object</param>
        /// <param name="scale">The Vector2 scale of the object</param>
        /// <param name="texture">The texture of the object</param>
        /// <param name="position">The position of the object</param>
        /// <param name="rotation">The rotation of the object</param>
        /// <param name="layer">The layer the object is drawn</param>
        /// <param name="inset">The ratio scale of the CollisionShape</param>
        public StaticObject(CollisionShape collisionShape, bool bulletCollision, float CollisionRatio, Vector2 scale, Texture2D texture, Vector2 position, float rotation, Vector2 inset, float layer = 0) :
            base(texture, position, rotation, layer)
        {
            this.inset = inset;
            Random rng = new Random();
            this.texture = texture;
            this.collisionShape = collisionShape;
            positionSmoothed = position;
            this.bulletCollision = true;
            this.position = position;
            this.rotation = rotation;
            this.scale = scale;
            if (layer == 0)
            {
                if (bulletCollision) this.layer = 0.6f + rng.Next(0, 11) * 0.01f;
                else this.layer = 0.4f + rng.Next(0, 11) * 0.01f;
            }
            else this.layer = layer + rng.Next(0, 11) * 0.001f;
                this.bulletCollision = bulletCollision;
            center = new Vector2(texture.Width / 2, texture.Height / 2);
            this.CollisionRatio = CollisionRatio;
            originalRatio = CollisionRatio;
            rotationSmoothed = rotation;
        }
        /// <summary>
        /// Create a new Static Object
        /// </summary>
        /// <param name="collisionShape">Shape of the collision detection area</param>
        /// <param name="CollisionRatio">The ratio of resultant colliding forces affecting the object</param>
        /// <param name="scale">The Vector2 scale of the object</param>
        /// <param name="texture">The texture of the object</param>
        /// <param name="position">The position of the object</param>
        /// <param name="rotation">The rotation of the object</param>
        /// <param name="layer">The layer the object is drawn</param>
        /// <param name="inset">The ratio scale of the CollisionShape</param>
        public StaticObject(CollisionShape collisionShape, float CollisionRatio, Vector2 scale, Texture2D texture, Vector2 position, float rotation, Vector2 inset, float layer = 0, bool offset = false) :
            base(texture, position, rotation, layer)
        {
            this.inset = inset;
            this.offset = offset;
            this.texture = texture;
            this.collisionShape = collisionShape;
            this.CollisionRatio = CollisionRatio;
            this.bulletCollision = true;
            this.position = position;
            positionSmoothed = position;
            this.rotation = rotation;
            rotationSmoothed = rotation;
            this.scale = scale;
            Random rng = new Random();
            if (layer == 0)
            {
                if (bulletCollision) this.layer = 0.6f + rng.Next(0, 11) * 0.001f;
                else this.layer = 0.4f + rng.Next(0, 11) * 0.01f;
            }
            else this.layer = layer + rng.Next(0, 11) * 0.01f;
            center = new Vector2(texture.Width/2, texture.Height/2);
            originalRatio = CollisionRatio;
        }
        public StaticObject(Vector2 scale, Texture2D texture, Vector2 position, float rotation, float layer = 0) :
            base(texture, position, rotation, layer)
        {
            Random rng = new Random();
            this.layer = layer + rng.Next(0, 11) * 0.01f;
            this.texture = texture;
            this.position = position;
            this.rotation = rotation;
            rotationSmoothed = rotation;
            this.scale = scale;
            center = new Vector2(texture.Width / 2, texture.Height / 2);
            this.collisionShape = CollisionShape.Rectangle;
            this.CollisionRatio = 1.0f;
            this.bulletCollision = true;
            originalRatio = CollisionRatio;
            inset = Vector2.One;
        }
        public override void Update()
        {
            positionSmoothed = Lerp(positionSmoothed, position, AkimboAce._delta * 25);
            rotationSmoothed = RadialLerp(rotationSmoothed, rotation, AkimboAce._delta * 25);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, positionSmoothed, null, Color.White, rotationSmoothed, center, scale, SpriteEffects.None, layer);
        }
        virtual public RectangleF GetRectangle()
        {
            if(offset)
                return new RectangleF(
                    position + Rotate((new Vector2(texture.Width * scale.X / inset.X, texture.Height * scale.Y / inset.Y) * 0.5f) - (center * scale), rotation)
                    - new Vector2(texture.Width * scale.X / inset.X, texture.Height * scale.Y / inset.Y) * 0.5f,
                    new Vector2(texture.Width * scale.X / inset.X, texture.Height * scale.Y / inset.Y),
                    rotation);
            else
                return new RectangleF(
                    position + Rotate((new Vector2(texture.Width * scale.X / inset.X, texture.Height * scale.Y / inset.Y) * 0.5f) - (center * (scale / inset)), rotation)
                    - new Vector2(texture.Width * scale.X / inset.X, texture.Height * scale.Y / inset.Y) * 0.5f,
                    new Vector2(texture.Width * scale.X / inset.X, texture.Height * scale.Y / inset.Y),
                    rotation);
        }
        public RectangleF GetQuadOne()
        {
            return new RectangleF(
                position + Rotate(new Vector2(texture.Width * 0.25f * scale.X, -texture.Height * 0.25f * scale.Y), rotation)
                - new Vector2(texture.Width * 0.25f * scale.X, texture.Height * 0.25f * scale.Y),
                new Vector2(texture.Width * 0.5f * scale.X, texture.Height * 0.5f * scale.Y),
                rotation);
        }

        public RectangleF GetQuadTwo()
        {
            return new RectangleF(
                position + Rotate(new Vector2(-texture.Width * 0.25f * scale.X, -texture.Height * 0.25f * scale.Y), rotation)
                - new Vector2(texture.Width * 0.25f * scale.X, texture.Height * 0.25f * scale.Y),
                new Vector2(texture.Width * 0.5f * scale.X, texture.Height * 0.5f * scale.Y),
                rotation);
        }

        public RectangleF GetQuadThree()
        {
            return new RectangleF(
                position + Rotate(new Vector2(-texture.Width * 0.25f * scale.X, texture.Height * 0.25f * scale.Y), rotation)
                - new Vector2(texture.Width * 0.25f * scale.X, texture.Height * 0.25f * scale.Y),
                new Vector2(texture.Width * 0.5f * scale.X, texture.Height * 0.5f * scale.Y),
                rotation);
        }

        public RectangleF GetQuadFour()
        {
            return new RectangleF(
                position + Rotate(new Vector2(texture.Width * 0.25f * scale.X, texture.Height * 0.25f * scale.Y), rotation)
                - new Vector2(texture.Width * 0.25f * scale.X, texture.Height * 0.25f * scale.Y),
                new Vector2(texture.Width * 0.5f * scale.X, texture.Height * 0.5f * scale.Y),
                rotation);
        }
        public CircleF GetCircle()
        {
            return new CircleF(position, (texture.Width*scale.X) / inset.X);
        }
        public void CollisionForce(Vector3 resultant)
        {
            position += new Vector2(resultant.X, resultant.Y);
            positionSmoothed += new Vector2(resultant.X, resultant.Y);
            rotation += resultant.Z / 50;
        }
    }
}