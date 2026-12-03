using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using static Akimbo_Ace.ExtendedUtil;

namespace Akimbo_Ace.GameState
{
    /// <summary>
    /// Type of collision detection game object will utilize
    /// </summary>
    enum CollisionShape
    {
        None,
        Circle,
        Rectangle,
        QuadOutOne,
        QuadOutTwo,
        QuadOutThree,
        QuadOutFour,
        QuadOne,
        QuadTwo,
        QuadThree,
        QuadFour
    }
    /// <summary>
    /// Represents a drawable game entity with position, rotation, scale, and layer information, rendered using a
    /// specified texture.
    /// </summary>
    /// <remarks>A GameObject encapsulates the basic properties and behaviors required for rendering a sprite
    /// in a 2D game environment. It provides methods for updating its state and drawing itself using a SpriteBatch. The
    /// object is rendered centered on its texture origin, and transformation parameters such as position, rotation,
    /// scale, and layer are applied during drawing. This class is intended to be used as a base for more specialized
    /// game entities.</remarks>
    internal class GameObject
    {
        protected Vector2 position;
        protected float rotation;
        private Texture2D texture;
        //private RectangleF rectangle;
        protected float layer;
        protected Vector2 scale;
        /// <summary>
        /// Gets the float coordinates representing the position as a Vector2.
        /// </summary>
        public Vector2 Position { get => position; }
        /// <summary>
        /// Gets the rotation angle of the object, measured in radians.
        /// </summary>
        public float Rotation { get; protected set; }
        public float Speed { get; protected set; }
        /// <summary>
        /// Initializes a new instance of the GameObject class with the specified texture and position.
        /// </summary>
        /// <param name="texture">The texture to be used for rendering the game object. Cannot be null.</param>
        /// <param name="rect">The initial position of the game object in world coordinates.</param>
        /// <param name="layer">The initial layer of the game object in global draw order. Set to 0 by default.</param>
        public GameObject(Texture2D texture, RectangleF rect, float layer = 0)
        {
            this.texture = texture;
            this.position = new Vector2(rect.X, rect.Y);
            rotation = 0f;
            //rectangle = new RectangleF(position, new Vector2(texture.Width, texture.Height));
            this.layer = layer;
            scale = new Vector2(1.0f, 1.0f);
        }
        /// <summary>
        /// Initializes a new instance of the GameObject class with the specified texture and position.
        /// </summary>
        /// <param name="texture">The texture to be used for rendering the game object. Cannot be null.</param>
        /// <param name="position">The initial position of the game object in world coordinates.</param>
        /// <param name="rotation">The initial rotation of the game object in world orientation</param>
        /// <param name="layer">The initial layer of the game object in global draw order. Set to 0 by default.</param>
        public GameObject(Texture2D texture, Vector2 position, float rotation, float layer = 0)
        {
            this.texture = texture;
            this.position = position;
            this.rotation = rotation;
            //rectangle = new RectangleF(position, new Vector2(texture.Width, texture.Height));
            this.layer = layer;
            scale = new Vector2(1.0f, 1.0f);
        }
        /// <summary>
        /// Initializes a new instance of the GameObject class with the specified position, rotation, and layer without a texture.
        /// </summary>
        /// <param name="position">The position of the game object in world coordinates.</param>
        /// <param name="rotation">The rotation angle of the game object, in degrees.</param>
        /// <param name="layer">The rendering layer of the game object. Defaults to 0.</param>
        public GameObject(Vector2 position, float rotation, float layer = 0)
        {
            this.position = position;
            rotation = 0f;
            //rectangle = new RectangleF(position, new Vector2(texture.Width, texture.Height));
            this.layer = layer;
            scale = new Vector2(1.0f, 1.0f);
        }
        /// <summary>
        /// Updates the GameObject.
        /// </summary>
        virtual public void Update()
        {
            
        }
        /// <summary>
        /// Draws the sprite using the specified sprite batch, applying the current position, rotation, scale, and layer
        /// settings.
        /// </summary>
        /// <remarks>This method should be called within a valid drawing context, typically between
        /// SpriteBatch.Begin and SpriteBatch.End. The sprite is rendered centered on its texture origin, with the
        /// applied transformation parameters.</remarks>
        /// <param name="spriteBatch">The sprite batch used to render the sprite. Must not be null.</param>
        virtual public void Draw(SpriteBatch spriteBatch)
        {
            Vector2 textureOrigin = new Vector2((float)(texture.Width) / 2, (float)(texture.Height) / 2);
            spriteBatch.Draw(texture, (position-textureOrigin), null, Color.White, rotation, position, scale, SpriteEffects.None, layer);
        }
    }
}
