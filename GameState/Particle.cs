using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using static Akimbo_Ace.ExtendedUtil;
using System.Diagnostics;
using System;

namespace Akimbo_Ace.GameState
{
    internal class Particle : GameObject
    {
        private Texture2D texture;
        private Vector2 center;
        private bool destroyed;
        private bool isPlayerBullet;
        private bool isLeftGun;
        private string type;
        private float torque;
        private float velocity;
        private float opacity;
        private float speed;
        public Particle(string type, bool isPlayerBullet, bool isLeftGun, Texture2D texture, Vector2 position, float rotation, float layer = 0) :
            base(texture, position, rotation, layer)
        {
            Random rng = new Random(GetHashCode());
            torque = rng.Next(-100, 100) * 0.2f;
            velocity = rng.Next(-10, 10) / 100.0f + rotation + MathF.PI;
            this.texture = texture;
            this.position = position;
            this.rotation = rotation;
            center = new Vector2(texture.Width / 2, texture.Height / 2);
            destroyed = false;
            scale = new Vector2(1f, 1f);
            this.isPlayerBullet = isPlayerBullet;
            this.isLeftGun = isLeftGun;
            this.type = type;
            opacity = 1.0f;
            if (type == "casing")
            {
                this.position -= new Vector2(MathF.Cos(rotation - MathF.PI / 2), MathF.Sin(rotation - MathF.PI / 2)) * 37.5f;
                this.rotation += MathF.PI / 2;
                scale = new Vector2(0.1f, 0.1f);
            }
            else if (type == "blood")
            {
                scale = new Vector2(0.3f, 0.3f);
                center = new Vector2(texture.Width / 2, 0.0f);
            }
            else if(type == "exclaim")
            {
                AkimboAce._screenShake += 50;
                scale = new Vector2(0.25f);
            }
            else if(type == "question") scale = new Vector2(0.2f);
            speed = 500f;
        }
        public override void Update()
        {
            switch (type)
            {
                case "flash":
                    scale = Lerp(scale, Vector2.Zero, AkimboAce._delta * 30);
                    if (!destroyed && scale.X < 0.01) Destroy();
                    if (isPlayerBullet)
                    {
                        if (isLeftGun) position = AkimboAce.Game.PlayerLeftGunTip;
                        else position = AkimboAce.Game.PlayerRightGunTip;
                    }
                    break;
                case "casing":
                    position -= new Vector2(MathF.Cos(velocity), MathF.Sin(velocity)) * AkimboAce._delta * speed;
                    speed = Lerp(speed, 0.0f, AkimboAce._delta * 7f);
                    rotation += torque * AkimboAce._delta;
                    opacity = Lerp(opacity, 0.0f, AkimboAce._delta * 5.0f);
                    if (!destroyed && scale.X < 0.01) Destroy();
                    break;
                case "blood":
                    scale = Lerp(scale, Vector2.Zero, AkimboAce._delta * 30);
                    if (!destroyed && scale.X < 0.01) Destroy();
                    break;
                case "exclaim":
                    opacity = Lerp(opacity, 0.0f, AkimboAce._delta * 2.75f);
                    if (!destroyed && opacity < 0.01) Destroy();
                    break;
                case "question":
                    opacity = Lerp(opacity, 0.0f, AkimboAce._delta * 2.75f);
                    if (!destroyed && opacity < 0.01) Destroy();
                    break;
            }
        }
        private void Destroy()
        {
            destroyed = true;
            try { AkimboAce.Game.Destroy(AkimboAce.Game.FindObject(GetHashCode())); }
            catch { Console.WriteLine("Bullet not found in gameObject list"); }
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (type == "exclaim" || type == "question")
            {
                Vector2 worldPos = position;
                Vector2 screenPos = (worldPos * (1 / AkimboAce._zoom)) + AkimboAce._camera;
                Vector2 screenCenter = AkimboAce._screenCenter;
                float margin = 35f;
                bool onScreen = screenPos.X >= margin && screenPos.X <= AkimboAce._screenCenter.X * 2 - margin && screenPos.Y >= margin && screenPos.Y <= AkimboAce._screenCenter.Y * 2 - margin;
                Vector2 finalScreenPos;
                if (onScreen) finalScreenPos = screenPos;
                else
                {
                    Vector2 dir = screenPos - screenCenter;
                    if (dir == Vector2.Zero) dir = new Vector2(0, -1);
                    float tX = dir.X > 0 ? (AkimboAce._screenCenter.X * 2 - margin - screenCenter.X) / dir.X : (margin - screenCenter.X) / dir.X;
                    float tY = dir.Y > 0 ? (AkimboAce._screenCenter.Y * 2 - margin - screenCenter.Y) / dir.Y : (margin - screenCenter.Y) / dir.Y;
                    float t = MathF.Min(MathF.Abs(tX), MathF.Abs(tY));
                    finalScreenPos = screenCenter + dir * t;
                }
                Vector2 drawPos = (finalScreenPos - AkimboAce._camera) * AkimboAce._zoom;
                spriteBatch.Draw(texture, drawPos, null, Color.White * opacity, rotation, center, scale, SpriteEffects.None, layer);
            }
            else if(type == "casing")
                spriteBatch.Draw(texture, position, null, Color.White * opacity, rotation, center, scale, SpriteEffects.None, layer);
            else
                spriteBatch.Draw(texture, position, null, Color.White, rotation, center, scale, SpriteEffects.None, layer);
        }
    }
}
