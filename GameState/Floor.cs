using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;

namespace Akimbo_Ace.GameState
{
    internal class Floor : GameObject
    {
        private Texture2D texture;
        private RectangleF area;
        
        public Floor(Texture2D texture, RectangleF rect, float layer = 0) :
            base(texture, rect, layer)
        {
            this.texture = texture;
            this.layer = layer;
            area = rect;
        }
        override public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, area.TopLeft, null, Color.White, 0, new Vector2(texture.Width / 2, texture.Height / 2), area.Size, SpriteEffects.None, layer);
        }
    }
}
    