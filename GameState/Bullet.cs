using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Threading;
using static Akimbo_Ace.ExtendedUtil;
namespace Akimbo_Ace.GameState
{
    internal class Bullet : GameObject
    {
        private Texture2D texture;
        private Vector2 start;
        private Vector2 unitMovement;
        private float length;
        private bool isPlayerBullet;
        private float timer;
        private Vector2 tail;
        public int ID { get; private set; }
        private float subtracter;
        /// <summary>
        /// If the bullet ricochets after collision or not.
        /// </summary>
        public bool Ricochet { get; set; }
        /// <summary>
        /// If the bullet collided with anything or not.
        /// </summary>
        public bool Collided { get; set; }
        /// <summary>
        /// The P.O.I of the bullet collision that the bullet will shrink to.
        /// </summary>
        public Vector2 Tail { get; set; }
        private bool destroyed;
        /// <summary>
        /// Returns if the bullet was shot by player or different entity 
        /// </summary>
        public bool IsPlayerBullet { get => isPlayerBullet; }
        public Bullet(int id, bool owner, Texture2D texture, Vector2 position, float rotation, float layer = 0) :
            base(texture, position, rotation, layer)
        {
            ID = id;
            isPlayerBullet = owner;
            this.texture = texture;
            this.position = position;
            this.rotation = rotation;
            this.layer = layer;
            start = position;
            unitMovement = new Vector2(MathF.Sin(rotation), -MathF.Cos(rotation));
            scale = new Vector2(1.0f, 1.0f);
            length = 10.0f;
            timer = 1;
            Collided = false;
            destroyed = false;
            Ricochet = false;
            subtracter = 200f;
            Rotation = rotation;
        }
        public override void Update()
        {
            if (!destroyed)
            {
                float speed = 5000.0f * AkimboAce._delta;
                if (timer > 1000.0f) Destroy();
                if (Collided)
                {
                    timer++;
                    start += unitMovement * speed;
                    tail = Lerp(tail, Tail, AkimboAce._delta * 25f);
                    Vector2 toTail = tail - start;
                    if (Vector2.Dot(toTail, unitMovement) <= 0f) Destroy();
                    length = toTail.Length();
                }
                else
                {
                    timer++;
                    tail = position;
                    position += unitMovement * speed;
                    float dist = Vector2.Distance(start, position);
                    if (dist > 500f)
                    {
                        start = position - unitMovement * 500f;
                        length = 500f;
                    }
                    else length = dist;
                }
                subtracter = Lerp(subtracter, 0, AkimboAce._delta * 50f);
            }
        } 
        public override void Draw(SpriteBatch spriteBatch)
        {
            Vector2 origin = new Vector2(2.5f, 0.0f);
            Vector2 scale = new Vector2(1.0f, length / 5.0f);
            Color color = isPlayerBullet ? Color.DarkBlue : Color.Red;
            if (Collided)
                if (Ricochet)
                    spriteBatch.Draw(texture, Tail, new Rectangle(0, 0, 5, 5), color, rotation, origin, scale, SpriteEffects.None, layer);
                else
                {
                    spriteBatch.Draw(texture, start, new Rectangle(0, 0, 5, 5), color, rotation - MathF.PI, origin, scale, SpriteEffects.None, layer);
                }
            else
                spriteBatch.Draw(texture, start, new Rectangle(0, 0, 5, 5), color, rotation - MathF.PI, origin, scale, SpriteEffects.None, layer);
        }
        private void Destroy()
        {
            destroyed = true;
            try { AkimboAce.Game.Destroy(AkimboAce.Game.FindObject(GetHashCode())); }
            catch { Console.WriteLine("Bullet not found in gameObject list"); }
        }
        public RectangleF GetRectangle()
        {
            return new RectangleF(start + unitMovement * ((length-subtracter) * 1.25f / 2f) - new Vector2(5f / 2f, length * 1.25f / 2f), new Vector2(5f, length * 1.25f), rotation - MathF.PI);
        }
    }
}
