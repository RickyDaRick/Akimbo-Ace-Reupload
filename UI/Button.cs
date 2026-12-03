using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Akimbo_Ace.UI
{
    /// <summary>
    /// A UI element designed to hold texture references based on mouse actions
    /// </summary>
    /// <remarks>Buttons need a parent to draw and use it's actions. Therefore, it cannot act by itself.</remarks>
    internal class Button
    {
        public Texture2D textureReference;
        public RectangleF buttonRect;
        public Vector2 position;
        public float buttonScale;
        public float Alpha = 1f;
        public Vector2 ScrollY = new Vector2(0,0);
        public object helperVariable;
        private Vector2 lastMouseDetection = Vector2.Zero;
        /// <summary>
        /// Gets the action type associated with the button in the user interface.
        /// </summary>
        public UIManager.ButtonAction ActionClass { get; private set; }

        /// <summary>
        /// Gets the action associated with this instance.
        /// </summary>
        public object Action { get; set; }

        /// <summary>
        /// The position of the button
        /// </summary>
        public Vector2 Position { get; private set; }


        /// <summary>
        /// Gets a value indicating whether the mouse pointer is currently positioned over the control's interactive
        /// area.
        /// </summary>
        public Boolean IsHovered
        {
            get { return IsMouseOverRect(); }
        }

        /// <summary>
        /// Gets a value indicating whether the button has been clicked.
        /// </summary>
        public Boolean IsClicked {
            get { return IsButtonClicked(); }
        }

        /// <summary>
        /// Gets a value indicating whether the button has been released.
        /// </summary>
        public Boolean IsReleased
        {
            get { return IsButtonReleased(); }
        }
        
        /// <summary>
        /// Initializes a new instance of the Button class with the specified action, texture, position, scale, and
        /// button action type.
        /// </summary>
        /// <param name="action">The action to be performed when the button is activated. The type and usage of this parameter depend on the
        /// UIManager.ButtonAction specified.</param>
        /// <param name="texture">The texture to display for the button. Must not be null.</param>
        /// <param name="position">The position, in screen coordinates, where the button will be placed.</param>
        /// <param name="scale">The scale factor applied to the button's size. Must be greater than zero.</param>
        /// <param name="actionClass">The type of action associated with the button. Defaults to UIManager.ButtonAction.changeGameState if not
        /// specified.</param>
        public Button(object action, Texture2D texture, Vector2 position, float scale, UIManager.ButtonAction actionClass)
        {
            textureReference = texture;
            buttonRect = new RectangleF(position, new Vector2(texture.Width,texture.Height/3f));
            Action = action;
            buttonScale = scale;
            ActionClass = actionClass;
            this.position = position;
        }
        /// <summary>
        /// Initializes a new instance of the Button class with the specified action, texture, position, and scale.
        /// </summary>
        /// <param name="action">The action to be performed when the button is activated. The type and usage of this parameter depend on the
        /// UIManager.ButtonAction specified.</param>
        /// <param name="texture">The texture to display for the button. Must not be null.</param>
        /// <param name="position">The position, in screen coordinates, where the button will be placed.</param>
        /// <param name="scale">The scale factor applied to the button's size. Must be greater than zero.</param>
        public Button(object action, Texture2D texture, Vector2 position, float scale)
        {
            textureReference = texture;
            buttonRect = new RectangleF(position, new Vector2(texture.Width, texture.Height / 3f));
            Action = action;
            buttonScale = scale;
            ActionClass = UIManager.ButtonAction.changeGameState;
            this.position = position;
        }

        /// <summary>
        /// Determines whether the mouse cursor is currently positioned over the button's bounding rectangle.
        /// </summary>
        /// <returns>true if the mouse cursor is within the bounds of the button; otherwise, false.</returns>
        private bool IsMouseOverRect()
        {
            RectangleF _scaledRect = buttonRect;
            _scaledRect.Size *= buttonScale;
            _scaledRect.Location -= ScrollY;
            lastMouseDetection = AkimboAce.GetVirtualMousePosition();
            return _scaledRect.Intersects(new RectangleF(AkimboAce.GetVirtualMousePosition().X, AkimboAce.GetVirtualMousePosition().Y, 1.0f, 1.0f, 0.0f));
        }
        /// <summary>
        /// Determines whether the mouse cursor is was positioned over the button's bounding rectangle.
        /// </summary>
        /// <returns>true if the mouse cursor was within the bounds of the button; otherwise, false.</returns>
        private bool WasMouseOverRect()
        {
            RectangleF _scaledRect = buttonRect;
            _scaledRect.Size *= buttonScale;
            _scaledRect.Location -= ScrollY;
            bool returnVar = _scaledRect.Intersects(new RectangleF(lastMouseDetection.X, lastMouseDetection.Y, 1.0f, 1.0f, 0.0f));
            lastMouseDetection = Vector2.Zero;
            return returnVar;
        }

        /// <summary>
        /// Determines whether the button is currently being clicked by the user.
        /// </summary>
        /// <returns><see langword="true"/> if the button is hovered and the left mouse button was just pressed; otherwise, <see
        /// langword="false"/>.</returns>
        private bool IsButtonClicked()
        {
            return IsHovered && AkimboAce.currentMouseState.LeftButton == ButtonState.Pressed;
        }

        /// <summary>
        /// Determines whether the button was released by the user.
        /// </summary>
        /// <returns><see langword="true"/> if the button is hovered and the left mouse button was just released; otherwise, <see
        /// langword="false"/>.</returns>
        private bool IsButtonReleased()
        {
            return WasMouseOverRect() && AkimboAce.lastMouseState.LeftButton == ButtonState.Pressed && AkimboAce.currentMouseState.LeftButton == ButtonState.Released;
        }
    }
}
