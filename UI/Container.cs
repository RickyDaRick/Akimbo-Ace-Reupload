using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Akimbo_Ace.UI
{
    /// <summary>
    /// A UI rectangle element designed to contain UI Objects; It will clip anything outside it's extents.
    /// </summary>
    internal class Container
    {
        /// <summary>
        /// The button that controls the container's internal y-position. 
        /// Any element outside the bounds of the container will be clipped.
        /// </summary>
        public Button ScrollBar { get; set; }

        public bool focusableButtons;
        public float ScrollY = 0f;
        /// <summary>
        /// The container's bounds. Holds the location and the size of the container
        /// </summary>
        public RectangleF ContainerRectangle { get; set; }

        /// <summary>
        /// The color of the background of the container.
        /// </summary>
        public Color BackgroundColor { get; private set; }

        /// <summary>
        /// The opacity of the container.
        /// </summary>
        /// <remarks>Will change the container and the elements opacity.</remarks>
        public float Alpha { get; set; }

        /// <summary>
        /// The list of buttons the container has.
        /// </summary>
        public List<Button> Buttons { get; set; }

        /// <summary>
        /// The list of text the container has.
        /// </summary>
        public List<List<object>> Text { get; set; }

        /// <summary>
        /// The list of images the container has.
        /// </summary>
        public List<List<object>> Images { get; set; }

        public Dictionary<String, SpriteFont> Fonts;
        public Dictionary<String, Texture2D> RequiredTextures = new Dictionary<string, Texture2D>();
        public string uniqueIdentity ="container";
        public float _scrollGrabOffset;

        /// <summary>
        /// Gets or sets the most recently focused button.
        /// </summary>
        public Button LastFocused { get; set; }

        /// <summary>
        /// Initializes a new instance of a Container class with specified position, size, and background color.
        /// </summary>
        /// <param name="x">The x-coordinate of the location of the container.</param>
        /// <param name="y">The y-coordinate of the location of the container.</param>
        /// <param name="width">The width of the container.</param>
        /// <param name="height">The height of the container.</param>
        /// <param name="backgroundColor">The color of the background of the container.</param>
        /// <param name="canFocus">Determines if the container has buttons that can focus.</param>
        public Container(int x, int y, int width, int height, Color backgroundColor, bool canFocus = false)
        {
            ContainerRectangle = new RectangleF(x,y, width, height);
            BackgroundColor = backgroundColor;
            ScrollBar = null;
            Alpha = 0f;
            Buttons = new List<Button>();
            Text = new List<List<object>>();
            Images = new List<List<object>>();
            focusableButtons = canFocus;
        }
        /// <summary>
        /// Initializes a new instance of a Container class with specified position, size, and background color.
        /// </summary>
        /// <param name="position">The location of the container.</param>
        /// <param name="size">The size of the container's extents.</param>
        /// <param name="backgroundColor">The color of the background of the container.</param>
        /// <param name="canFocus">Determines if the container has buttons that can focus.</param>
        public Container(Vector2 position, Vector2 size, Color backgroundColor, bool canFocus = false)
        {
            ContainerRectangle = new RectangleF(position, size);
            BackgroundColor = backgroundColor;
            ScrollBar = null;
            Alpha = 0f;
            Buttons = new List<Button>();
            Text = new List<List<object>>();
            Images = new List<List<object>>();
            focusableButtons = canFocus;
        }
        /// <summary>
        /// Initializes a new instance of a Container class with specified rectangle and background color.
        /// </summary>
        /// <param name="container">The rectangle, which holds the location and size, of the container.</param>
        /// <param name="backgroundColor">The color of the background of the container.</param>
        /// <param name="canFocus">Determines if the container has buttons that can focus.</param>
        public Container(RectangleF container, Color backgroundColor, bool canFocus = false)
        {
            ContainerRectangle = container;
            BackgroundColor = backgroundColor;
            ScrollBar = null;
            Alpha = 0f;
            Buttons = new List<Button>();
            Text = new List<List<object>>();
            Images = new List<List<object>>();
            focusableButtons = canFocus;
        }

        /// <summary>
        /// Adds a <see cref="Button"/> to the Container's button list.
        /// </summary>
        /// <param name="button">The Button instance to add to the list.</param>
        public void AddButton(Button button)
        {
            Buttons.Add(button);
            if (Buttons.Count == 1 && focusableButtons)
                LastFocused = Buttons[0];
            AddScroll(button.position + new Vector2(0, 10f + (button.buttonRect.Height*button.buttonScale/3)));
        }

        /// <summary>
        /// Adds text to the Container's text list.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="font"></param>
        /// <param name="color"></param>
        /// <param name="text"></param>
        public void AddText(Vector2 position, SpriteFont font, Color color, Color outlineColor, String text)
        {
            Text.Add(new List<object> { position, font, color, outlineColor, text , 1f});
        }

        /// <summary>
        /// Adds images to the Container's image list.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="scale"></param>
        /// <param name="texture"></param>
        public void AddImage(Vector2 position, float scale, Texture2D texture)
        {
            Images.Add(new List<object> { position, scale, texture });
            AddScroll(position + new Vector2(0, texture.Height * scale));
        }

        private void AddScroll(Vector2 position)
        {
            if (ScrollBar == null)
            {
                if (position.Y > (ContainerRectangle.Y + ContainerRectangle.Height))
                {
                    ScrollBar = new Button(position.Y, RequiredTextures["Scroll"], ContainerRectangle.Location, 0.3f, UIManager.ButtonAction.scroll);
                }
            }
            else
            {
                if ((float)ScrollBar.Action < position.Y && position.Y > (ContainerRectangle.Y + ContainerRectangle.Height))
                {
                    ScrollBar.Action = position.Y;
                }
            }
        }

        /// <summary>
        /// Renders all the elements within the container bounds, including the container background
        /// and the possible scrollbar.
        /// </summary>
        /// <remarks> Anything outside the container will be cropped. 
        /// <see cref="Alpha"/> controls the alpha over element.
        /// </remarks>
        /// <param name="spriteBatch">The SpriteBatch instance used to render textures to the screen. Must not be null.</param>
        public void Draw(SpriteBatch spriteBatch)
        {
            GraphicsDevice graphicsDevice = spriteBatch.GraphicsDevice;

            spriteBatch.Draw(AkimboAce.pixel, ContainerRectangle.toRectangleI(), BackgroundColor * Alpha);

            spriteBatch.End();

            RasterizerState scissorRasterizer = new RasterizerState { ScissorTestEnable = true };
            graphicsDevice.ScissorRectangle = (ContainerRectangle * AkimboAce._UIscaleFactor).toRectangleI();
            Matrix scaleMatrix = Matrix.CreateScale(AkimboAce._UIscaleFactor, AkimboAce._UIscaleFactor, 1.0f);
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, scissorRasterizer,transformMatrix: scaleMatrix);
            Dictionary<string, object> _levels = new Dictionary<string, object>();
            if (uniqueIdentity != "container")
                _levels= AkimboAce.LevelData[uniqueIdentity] as Dictionary<string, object>;
            foreach (Button button in Buttons)
            {
                button.ScrollY = new Vector2(0, ScrollY);
                int frameHeight = (int)(button.textureReference.Height / 3f);
                int frameWidth = button.textureReference.Width;
                float part = 0;
                if (button.IsClicked) part = 2;
                else if (button.IsHovered) part = 1;
                Rectangle sourceRect = new Rectangle(0, (int)(part * frameHeight), frameWidth, frameHeight);
                Vector2 drawPos = button.position - new Vector2(0, ScrollY);
                if (LastFocused == button)
                    spriteBatch.Draw(AkimboAce.pixel, drawPos - new Vector2(2, 2), null, Color.White*0.2f*Alpha*button.Alpha, 0, Vector2.Zero, new Vector2(button.textureReference.Width * button.buttonScale, button.textureReference.Height / 3 * button.buttonScale)+new Vector2(4,4), SpriteEffects.None, 1);
                spriteBatch.Draw(
                    texture: button.textureReference,
                    position: drawPos,
                    sourceRectangle: sourceRect,
                    color: Color.White * Alpha * button.Alpha,
                    rotation: 0f,
                    origin: Vector2.Zero,
                    scale: button.buttonScale,
                    effects: SpriteEffects.None,
                    layerDepth: 0f
                );
                if (uniqueIdentity != "container")
                {
                    Dictionary<string, object> _levelContent = _levels[(string)button.Action] as Dictionary<string, object>;
                    if (uniqueIdentity == "Custom")
                        AkimboAce.DrawOutlinedText(spriteBatch, Fonts["RussoOne-10"], "Custom Level", drawPos + new Vector2(20, 15), Color.Gray, Color.Black, Alpha);
                    else
                        AkimboAce.DrawOutlinedText(spriteBatch, Fonts["RussoOne-10"], (string)button.Action, drawPos + new Vector2(20, 15), Color.Gray, Color.Black, Alpha);
                    AkimboAce.DrawOutlinedText(spriteBatch, Fonts["RussoOne-Body"], (string)_levelContent["Title"], drawPos + new Vector2(20, 30), Color.White, Color.Black, Alpha);
                    spriteBatch.Draw(
                        texture: RequiredTextures["LevelComplete_" + (bool)_levelContent["Completed?"]],
                        position: drawPos + new Vector2(365, 5),
                        sourceRectangle: null,
                        color: Color.White * Alpha,
                        rotation: 0f,
                        origin: Vector2.Zero,
                        scale: button.buttonScale,
                        effects: SpriteEffects.None,
                        layerDepth: 0f
                    );
                }
            }
            foreach (List<object> array in Images)
            {
                float add = 0;
                if ((float)array[1] < 0.0225f)
                    add = 0.065f-(float)array[1];
                spriteBatch.Draw(
                    texture: (Texture2D)array[2],
                    position: (Vector2)array[0] - new Vector2(0, ScrollY)- new Vector2(((Texture2D)array[2]).Width*add/2, ((Texture2D)array[2]).Height * add/2),
                    sourceRectangle: null,
                    color: Color.White * Alpha,
                    rotation: 0f,
                    origin: Vector2.Zero,
                    scale: (float)array[1]+ add,
                    effects: SpriteEffects.None,
                    layerDepth: 0f
                );
            }
            foreach (List<object> array in Text)
            {
                AkimboAce.DrawOutlinedText(spriteBatch, (SpriteFont)array[1], (string)array[4], (Vector2)array[0] - new Vector2(0, ScrollY), (Color)array[2], (Color)array[3], Alpha* (float)array[5]);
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
