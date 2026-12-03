using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Akimbo_Ace.UI
{
    /// <summary>
    /// A UI rectangle element designed to hold single line text.
    /// </summary>
    internal class TextBox
    {
        /// <summary>
        /// The button that controls the textbox's internal x-position. 
        /// Any text outside the bounds of the textbox will be clipped.
        /// </summary>
        public Button ScrollBar { get; private set; }

        /// <summary>
        /// The textbox's bounds. Holds the location and the size of the textbox
        /// </summary>
        public RectangleF ContainerRectangle { get; set; }

        /// <summary>
        /// The color of the background of the textbox.
        /// </summary>
        public Color BackgroundColor { get; private set; }
        
        /// <summary>
        /// The color of the font.
        /// </summary>
        public Color FontColor { get; private set; }

        /// <summary>
        /// The opacity of the textbox.
        /// </summary>
        /// <remarks>Will change the textbox and the elements opacity.</remarks>
        public float Alpha { get; set; }

        /// <summary>
        /// Gets a value indicating whether the mouse pointer is currently positioned over the control's interactive
        /// area.
        /// </summary>
        public Boolean IsHovered
        {
            get { return IsMouseOverRect(); }
        }

        /// <summary>
        /// Gets a value indicating whether the textbox has been clicked.
        /// </summary>
        public Boolean IsClicked
        {
            get { return IsTextBoxClicked(); }
        }

        /// <summary>
        /// Gets a value indicating whether the textbox has been released.
        /// </summary>
        public Boolean IsReleased
        {
            get { return IsTextBoxReleased(); }
        }

        /// <summary>
        /// Determins if activated or not.
        /// </summary>
        public Boolean IsActive
        {
            get; set;
        }

        /// <summary>
        /// Font the textbox uses.
        /// </summary>
        public SpriteFont Font { get; set; }

        public Dictionary<String, Texture2D> RequiredTextures = new Dictionary<string, Texture2D>();
        public float _scrollGrabOffset;
        public float ScrollX = 0f;
        public string text = "";
        public bool numsOnly = false;
        public float typeTimer = 0.5f;
        public bool justPressed = true;
        private float caretTimer = 0;
        private bool caretSwitch = true;
        private Vector2 lastMouseDetection = Vector2.Zero;

        /// <summary>
        /// Returns the max characters of the textbox.
        /// </summary>
        public float Max { get; private set; }

        /// <summary>
        /// Initializes a new instance of the TextBox class with the specified position, size, colors, extents,
        /// placeholder text, and input restrictions.
        /// </summary>
        /// <param name="position">The position of the upper-left corner of the text box, in local coordinates.</param>
        /// <param name="size">The width and height of the text box, in local units.</param>
        /// <param name="backgroundColor">The background color of the text box.</param>
        /// <param name="fontColor">The color used to render the text within the text box.</param>
        /// <param name="max">The maximum number of characters.</param>
        /// <param name="_default">The default text at start.</param>
        /// <param name="isNumsOnly">true to restrict input to numeric characters only; otherwise, false. The default is false.</param>
        public TextBox(Vector2 position, Vector2 size, Color backgroundColor, Color fontColor, float max, string _default, bool isNumsOnly = false)
        {
            ContainerRectangle = new RectangleF(position, size);
            Max = max;
            numsOnly = isNumsOnly;
            BackgroundColor = backgroundColor;
            FontColor = fontColor;
            text = _default;
        }

        /// <summary>
        /// Adds or updates the horizontal scroll bar based on the specified position.
        /// </summary>
        /// <remarks>If the scroll bar does not exist and the X coordinate of the position is beyond the
        /// right edge of the container, a new scroll bar is created. If the scroll bar already exists, its action is
        /// updated or it is removed depending on the position. This method should be called in response to user input
        /// that may require scrolling.</remarks>
        /// <param name="position">The position, in screen coordinates, used to determine whether to add or update the scroll bar.</param>
        public void AddScroll(Vector2 position)
        {
            caretSwitch = false;
            caretTimer = 0.45f;
            if (ScrollBar == null)
            {
                if (position.X > (ContainerRectangle.X + ContainerRectangle.Width))
                {
                    ScrollBar = new Button(position.X, RequiredTextures["ScrollX"], ContainerRectangle.Location + new Vector2(0, ContainerRectangle.Size.Y - (RequiredTextures["ScrollX"].Height * 0.3f) / 3f), 0.3f, UIManager.ButtonAction.scrollX);
                }
            }
            else
            {
                if ((float)ScrollBar.Action < position.X && position.X > (ContainerRectangle.X + ContainerRectangle.Width))
                {
                    ScrollBar.Action = position.X;
                }
            }
        }

        /// <summary>
        /// Determines whether the mouse cursor is currently positioned over the textbox's bounding rectangle.
        /// </summary>
        /// <returns>true if the mouse cursor is within the bounds of the textbox; otherwise, false.</returns>
        private bool IsMouseOverRect()
        {
            RectangleF _scaledRect = ContainerRectangle;
            lastMouseDetection = AkimboAce.GetVirtualMousePosition();
            return _scaledRect.Intersects(new RectangleF(AkimboAce.GetVirtualMousePosition().X, AkimboAce.GetVirtualMousePosition().Y, 1.0f, 1.0f, 0.0f));
        }
        /// <summary>
        /// Determines whether the mouse cursor is was positioned over the textbox's bounding rectangle.
        /// </summary>
        /// <returns>true if the mouse cursor was within the bounds of the textbox; otherwise, false.</returns>
        private bool WasMouseOverRect()
        {
            RectangleF _scaledRect = ContainerRectangle;
            bool retrunVar = _scaledRect.Intersects(new RectangleF(lastMouseDetection.X, lastMouseDetection.Y, 1.0f, 1.0f, 0.0f));
            lastMouseDetection = Vector2.Zero;
            return retrunVar;
        }

        /// <summary>
        /// Determines whether the textbox is currently being clicked by the user.
        /// </summary>
        /// <returns><see langword="true"/> if the textbox is hovered and the left mouse button was just pressed; otherwise, <see
        /// langword="false"/>.</returns>
        private bool IsTextBoxClicked()
        {
            return IsHovered && AkimboAce.currentMouseState.LeftButton == ButtonState.Pressed;
        }

        /// <summary>
        /// Determines whether the textbox was released by the user.
        /// </summary>
        /// <returns><see langword="true"/> if the textbox is hovered and the left mouse button was just released; otherwise, <see
        /// langword="false"/>.</returns>
        private bool IsTextBoxReleased()
        {
            return WasMouseOverRect() && AkimboAce.lastMouseState.LeftButton == ButtonState.Pressed && AkimboAce.currentMouseState.LeftButton == ButtonState.Released;
        }

        /// <summary>
        /// Renders the text within the textbox bounds, including the textbox background
        /// and the possible scrollbar.
        /// </summary>
        /// <remarks> Anything outside the textbox will be cropped. 
        /// <see cref="Alpha"/> controls the alpha over element.
        /// </remarks>
        /// <param name="spriteBatch">The SpriteBatch instance used to render textures to the screen. Must not be null.</param>
        public void Draw(SpriteBatch spriteBatch)
        {
            GraphicsDevice graphicsDevice = spriteBatch.GraphicsDevice;

            if (IsHovered && !IsActive)
                spriteBatch.Draw(AkimboAce.pixel, ContainerRectangle.toRectangleI(), Color.DarkGray * Alpha);
            else
                spriteBatch.Draw(AkimboAce.pixel, ContainerRectangle.toRectangleI(), BackgroundColor * Alpha);
            spriteBatch.End();

            RasterizerState scissorRasterizer = new RasterizerState { ScissorTestEnable = true };
            graphicsDevice.ScissorRectangle = (ContainerRectangle * AkimboAce._UIscaleFactor).toRectangleI();
            Matrix scaleMatrix = Matrix.CreateScale(AkimboAce._UIscaleFactor, AkimboAce._UIscaleFactor, 1.0f);
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, scissorRasterizer, transformMatrix: scaleMatrix);
            if (IsActive)
            {
                caretTimer -= AkimboAce._delta;
                if (caretTimer <= 0)
                {
                    caretSwitch = !caretSwitch;
                    caretTimer = 0.45f;
                }
                if (caretSwitch)
                    AkimboAce.DrawOutlinedText(spriteBatch, Font, text, ContainerRectangle.Location + new Vector2(-ScrollX + 5, 5), FontColor, Color.Black, Alpha);
                else
                    AkimboAce.DrawOutlinedText(spriteBatch, Font, text+"|", ContainerRectangle.Location + new Vector2(-ScrollX + 5, 5), FontColor, Color.Black, Alpha);
            }
            else
            {
                AkimboAce.DrawOutlinedText(spriteBatch, Font, text, ContainerRectangle.Location + new Vector2(-ScrollX + 5, 5), FontColor, Color.Black, Alpha);
            }
            if (ScrollBar != null)
            {
                int frameHeight = (int)(ScrollBar.textureReference.Height / 3f);
                int frameWidth = ScrollBar.textureReference.Width;
                float part = 0;
                ScrollBar.buttonRect.Location = ScrollBar.position;
                if (ScrollBar.IsClicked) part = 2;
                else if (ScrollBar.IsHovered) part = 1;
                Rectangle sourceRect = new Rectangle(0, (int)(part * frameHeight), frameWidth, frameHeight);
                Vector2 drawPos = ScrollBar.position;
                spriteBatch.Draw(
                    texture: ScrollBar.textureReference,
                    position: drawPos,
                    sourceRectangle: sourceRect,
                    color: Color.White * Alpha,
                    rotation: 0f,
                    origin: Vector2.Zero,
                    scale: ScrollBar.buttonScale,
                    effects: SpriteEffects.None,
                    layerDepth: 0f
                );
            }
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, transformMatrix: scaleMatrix);
        }
    }
}
