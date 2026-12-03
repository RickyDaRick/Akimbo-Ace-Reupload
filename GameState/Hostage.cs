using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using static Akimbo_Ace.AkimboAce;
using static Akimbo_Ace.ExtendedUtil;

namespace Akimbo_Ace.GameState
{
    internal class Hostage : GameObject
    {
        private Texture2D texture;
        private Texture2D death;
        private Vector2 center;
        public new Vector2 Position { get => position - center; }
        public bool PlayerDetected { get; set; }
        public bool Alive { get; set; }
        public Vector3 CollisionForce { get; set; }
        /// <summary>
        /// Creates a new Hostage character.
        /// </summary>
        /// <param name="textures">Textures to draw hostage</param>
        /// <param name="position">Position of hostage</param>
        /// <param name="rotation">Rotaion of hostage</param>
        /// <param name="layer">Later the hostage is drawn</param>
        public Hostage(Dictionary<string, Texture2D> textures, Vector2 position, float rotation, float layer = 0) :
            base(position, rotation, layer)
        {
            texture = textures["Hostage"];
            death = textures["Skull"];
            scale = new Vector2(0.40f, 0.40f);
            this.position = position;
            this.rotation = rotation;
            this.layer = layer;
            Alive = true;
            center = new Vector2((float)(texture.Width * scale.X) / 2, (float)(texture.Height * scale.Y) / 2);
        }
        public override void Update()
        {
            
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (!Alive) spriteBatch.Draw(death, Position, null, Color.White, 0, new Vector2(death.Width / 2, death.Height / 2), (scale / 2f) * 0.75f, SpriteEffects.None, 0.01f);
            else spriteBatch.Draw(texture, Position, null, Color.White, rotation, new Vector2(texture.Width / 2, texture.Height / 2), scale, SpriteEffects.None, layer);
            
        }
        public CircleF GetCircle()
        {
            return new CircleF(Position, (texture.Width * scale.X) / 2.5f);
        }
    }
}
