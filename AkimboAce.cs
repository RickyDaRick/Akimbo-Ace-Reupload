using Akimbo_Ace.GameState;
using Akimbo_Ace.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using static Akimbo_Ace.ExtendedUtil;
namespace Akimbo_Ace
{
    //  AKIMBO ACE                                   //
    //  PSDA 106 Group 3 Accel Game                  //
    //  Developers: Anonymized //
    public class AkimboAce : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Vector2 _camUpdater;
        private float slowMo;
        private Vector2 currentRecorderSmoothed;
        private Random rng;
        private float scale;

        // -- MANAGERS -- //
        public static UIManager UI = new UIManager();
        public static GameManager Game = new GameManager();
        public static AudioManager Audio = new AudioManager();

        // -- GAME STATE -- //
        public enum GameState
        {
            none,
            MainMenu,
            LevelSelect,
            Settings,
            Game,
            LevelEditor
        }
        public static GameState previousState = GameState.MainMenu;
        public static GameState currentState = GameState.MainMenu;

        // -- GAME VARIABLES -- //
        public static float _delta { get; private set; }
        public static float _slowMo { get; set; }
        public static float _zoom { get; private set; }
        public static float _screenShake { get;  set; }
        public static Vector2 _camera { get; private set; }
        public static Vector2 _screenCenter { get; private set; }
        public static Dictionary<String,Object> LevelData { get; set; }
        public static Dictionary<Keys, float> KeyTimer { get; private set; }
        public static bool EXIT_GAME = false;

        // -- INPUTS -- //
        public static KeyboardState currentKeyboardState;
        public static KeyboardState lastKeyboardState;
        public static MouseState currentMouseState;
        public static MouseState lastMouseState;

        // -- GLOBAL DEFUALT DRAWING -- //
        public static Texture2D pixel;
        public static float _UIscaleFactor = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width / 1280f;

        public AkimboAce()
        {
            _graphics = new GraphicsDeviceManager(this);
            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 720;
            _graphics.IsFullScreen = true;
            _graphics.ApplyChanges();
            _screenCenter = new Vector2(GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width / 2, GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height / 2);
            _graphics.IsFullScreen = false;
            Window.IsBorderless = false;
            _graphics.HardwareModeSwitch = false;
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.PreferMultiSampling = true;
        }

        protected override void Initialize()
        {
            _zoom = 1.225f;
            scale = 1.225f;
            _delta = 0.1f;
            slowMo = 1.0f;
            _slowMo = 1.0f;
            _screenShake = 0.0f;
            rng = new Random();
            _camera = new Vector2(0.0f, 0.0f);
            currentRecorderSmoothed = new Vector2();
            _camUpdater = new Vector2(0.0f, 0.0f);
            KeyTimer = new Dictionary<Keys, float>();
            base.Initialize();
        }
        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });
            LevelData = ReadLevelData();
            //Adds texture2D Elements to UI's Texture Dictionary
            UI.LoadContent(Content);
            //Adds texture2D Elements to Game's Texture Dictionary
            Game.LoadContent(Content);
            Audio.LoadContent(Content);

            UI.AnimationSet();
            Game.GameSet();
        }
        protected override void Update(GameTime gameTime)
        {
            if (EXIT_GAME)
                Exit();
            _delta = (float)gameTime.ElapsedGameTime.TotalSeconds * slowMo;
            if (previousState != currentState)
            {
                UI.AnimationSet();
                Game.GameSet();
                previousState = currentState;
            }
            // Update current input states
            currentKeyboardState = Keyboard.GetState();
            currentMouseState = Mouse.GetState();
            SetKeyTimer();

            // PUT ALL UPDATES HERE
            Mouse.SetCursor(MouseCursor.Arrow);
            UI.Update();
            Game.Update();
            if (currentState == GameState.Game)
            {
                slowMo = Lerp(slowMo, _slowMo, AkimboAce._delta * 7);
                if (slowMo < 0.17f) _slowMo = 1.01f;
                _camUpdater = Lerp(_camUpdater, _screenCenter - ((currentMouseState.Position.ToVector2() - _screenCenter) / 5), _delta * 7);
                scale = Lerp(scale, _zoom, 7 * _delta);
                if (AkimboAce.Game.GameStatus == "none") currentRecorderSmoothed = -Game.CurrentRecorder;
                else currentRecorderSmoothed = Lerp(currentRecorderSmoothed, -Game.CurrentRecorder, _delta * 10);
                _camera = currentRecorderSmoothed;
                _camera += _camUpdater;
                _camera += new Vector2(((rng.Next(100) / 100.0f) - 0.5f) * _screenShake, ((rng.Next(100) / 100.0f) - 0.5f) * _screenShake);
                _screenShake = Lerp(_screenShake, 0.0f, _delta * 13);
            }
            else
            {
                slowMo = 1.0f;
                _slowMo = 1.0f;
            }
            // Establishes last input states
            lastKeyboardState = currentKeyboardState;
            lastMouseState = currentMouseState;
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(0.05f,0.05f,0.05f));
            Matrix cameraMatrix = Matrix.CreateScale(1 / scale) * Matrix.CreateTranslation(_camera.X, _camera.Y, 0.0f);
            _spriteBatch.Begin(SpriteSortMode.FrontToBack, BlendState.AlphaBlend, SamplerState.LinearClamp, null, null, null, cameraMatrix);
            
            Game.Draw(_spriteBatch);
            
            _spriteBatch.End();
            Matrix scaleMatrix = Matrix.CreateScale(_UIscaleFactor, _UIscaleFactor, 1.0f);
            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, transformMatrix: scaleMatrix);
            UI.Draw(_spriteBatch);
            
            _spriteBatch.End();
            if (currentState == GameState.Game)
                this.IsMouseVisible = false;
            else if (IsMouseVisible != true)
            {
                this.IsMouseVisible = true;
            }
            base.Draw(gameTime);
        }

        /// <summary>
        /// Determines whether the specified key was pressed during the current update frame.
        /// </summary>
        /// <remarks>This method is typically used to detect single key press events, such as triggering
        /// an action only once when a key is initially pressed. It compares the current and previous keyboard states to
        /// identify new key presses.</remarks>
        /// <param name="key">The key to check for a new press event.</param>
        /// <returns>true if the key was pressed in the current frame and was not pressed in the previous frame; otherwise,
        /// false.</returns>
        public static bool IsKeyJustPressed(Keys key)
        {
            return currentKeyboardState.IsKeyDown(key) && !lastKeyboardState.IsKeyDown(key);
        }

        /// <summary>
        /// Determines whether the specified mouse button was pressed during the current update cycle, but not in the
        /// previous one.
        /// </summary>
        /// <remarks>Use this method to detect single mouse button press events, such as clicks, rather
        /// than continuous button states. If an unsupported button name is provided, the method returns
        /// false.</remarks>
        /// <param name="button">The name of the mouse button to check. Supported values include "left", "right", and their common variants
        /// (e.g., "leftbutton", "rightclick"). The comparison is case-insensitive and ignores whitespace.</param>
        /// <returns>true if the specified mouse button was just pressed in the current update; otherwise, false.</returns>
        public static bool IsMouseJustPressed(String button)
        {
            switch (button.Trim().ToLower().Replace(" ",""))
            {
                case "left":
                case "leftbutton":
                case "leftmouse":
                case "leftclick":
                    return currentMouseState.LeftButton == ButtonState.Pressed && lastMouseState.LeftButton != ButtonState.Pressed;
                case "right":
                case "rightbutton":
                case "rightmouse":
                case "rightclick":
                    return currentMouseState.RightButton == ButtonState.Pressed && lastMouseState.RightButton != ButtonState.Pressed;
            }
            return false;
        }
        /// <summary>
        /// Determines whether the mouse scroll wheel value has changed.
        /// </summary>
        /// <returns> Returns 0 if mouse scrool wheel value hasn't changed, 1 if it increased, or -1 if it decreased</returns>
        public static int MouseJustScrolled()
        {
            if (currentMouseState.ScrollWheelValue - lastMouseState.ScrollWheelValue == 0) return 0;
            return (int)(MathF.Abs(currentMouseState.ScrollWheelValue - lastMouseState.ScrollWheelValue) / (currentMouseState.ScrollWheelValue - lastMouseState.ScrollWheelValue));
        }
        /// <summary>
        /// Checks if any movement keys are being pressed and returns a player speed vector.
        /// </summary>
        /// <returns>Returns the speed vector of player movement</returns>
        public static Vector2 PlayerMovement()
        {
            if (Game.MovementTagged) return Vector2.Zero;
            Vector2 speed = Vector2.Zero;
            bool down = currentKeyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.S) || currentKeyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Down);
            bool up = currentKeyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.W) || currentKeyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Up);
            bool left = currentKeyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.A) || currentKeyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Left);
            bool right = currentKeyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.D) || currentKeyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Right);
            if (down) speed.Y += 1;
            if (up) speed.Y -= 1;
            if (right) speed.X += 1;
            if (left) speed.X -= 1;
            if (!up && !down) speed.Y = 0;
            if (!left && !right) speed.X = 0;
            if (speed.LengthSquared() > 0.0f) speed.Normalize();
            return speed * Game.PlayerSpeedDelta * _delta;
        }

        /// <summary>
        /// Draws a string with outline.
        /// </summary>
        /// <param name="spriteBatch">The SpriteBatch instance used to render textures to the screen. Must not be null.</param>
        /// <param name="font">The SpriteFont used.</param>
        /// <param name="text">The text of the string.</param>
        /// <param name="position">The location of the string.</param>
        /// <param name="mainColor">The text color.</param>
        /// <param name="outlineColor">The outline color.</param>
        /// <param name="alpha">The opacity of the text.</param>
        /// <param name="outline">The outline size.</param>
        public static void DrawOutlinedText(SpriteBatch spriteBatch, SpriteFont font, string text, Vector2 position, Color mainColor, Color outlineColor, float alpha, float outline = 2f)
        {
            mainColor = mainColor * alpha;
            outlineColor = outlineColor * alpha;
            spriteBatch.DrawString(font, text, new Vector2(position.X - outline, position.Y - outline), outlineColor);
            spriteBatch.DrawString(font, text, new Vector2(position.X + outline, position.Y - outline), outlineColor);
            spriteBatch.DrawString(font, text, new Vector2(position.X - outline, position.Y + outline), outlineColor);
            spriteBatch.DrawString(font, text, new Vector2(position.X + outline, position.Y + outline), outlineColor);
            spriteBatch.DrawString(font, text, new Vector2(position.X, position.Y - outline), outlineColor);
            spriteBatch.DrawString(font, text, new Vector2(position.X, position.Y + outline), outlineColor);
            spriteBatch.DrawString(font, text, new Vector2(position.X - outline, position.Y), outlineColor);
            spriteBatch.DrawString(font, text, new Vector2(position.X + outline, position.Y), outlineColor);

            spriteBatch.DrawString(font, text, position, mainColor);
        }

        /// <summary>
        /// Converts the specified key value to its corresponding character representation.
        /// </summary>
        /// <remarks>This method supports conversion for alphabetic keys (A–Z), numeric keys (D0–D9), and
        /// a limited set of punctuation keys. For unsupported keys, the method returns an empty string.</remarks>
        /// <param name="key">The key to convert to a character. Only certain alphanumeric and punctuation keys are supported.</param>
        /// <param name="shift">Indicates whether the Shift key is pressed. If <see langword="true"/>, uppercase letters are returned for
        /// alphabetic keys.</param>
        /// <returns>A string containing the character representation of the specified key, or an empty string if the key does
        /// not correspond to a supported character.</returns>
        public static string GetCharFromKey(Keys key, bool shift)
        {
            if (key >= Keys.A && key <= Keys.Z)
                return shift ? ((char)key).ToString().ToUpper() : ((char)key).ToString().ToLower();
            if (key >= Keys.D0 && key <= Keys.D9) return ((char)key).ToString();
            if (key == Keys.Space) return " ";
            if (key == Keys.OemPeriod) return ".";
            if (key == Keys.OemComma) return ",";
            if (key == Keys.OemMinus) return "-";
            if (key == Keys.OemPlus) return "+";
            if (key == Keys.OemQuestion) return "?";
            return "";
        }
        private void SetKeyTimer()
        {
            foreach (Keys key in KeyTimer.Keys.ToList())
            {
                KeyTimer[key] -= _delta * 0.3f;
                if (IsKeyJustPressed(key))
                {
                    KeyTimer[key] = 0.2f;
                }
                else if (key != Keys.LeftShift && key != Keys.RightShift && currentKeyboardState.GetPressedKeys().Contains(key) && KeyTimer[key] < 0.1)
                {
                    KeyTimer[key] = 0.1f;
                    foreach (Keys otherkey in KeyTimer.Keys)
                        if (key != otherkey)
                            KeyTimer[otherkey] = 0.15f;
                }
                else if (KeyTimer[key] < 0) KeyTimer.Remove(key);
            }
            foreach (Keys key in currentKeyboardState.GetPressedKeys()) if (!KeyTimer.Keys.Contains(key)) KeyTimer.Add(key, 0.2f);
        }

        /// <summary>
        /// Gets the current mouse position in virtual UI coordinates, adjusted for the UI scale factor.
        /// </summary>
        /// <returns>A <see cref="Vector2"/> representing the mouse position in virtual UI space. The coordinates are scaled
        /// according to the current UI scale factor.</returns>
        public static Vector2 GetVirtualMousePosition()
        {
            return new Vector2(
                AkimboAce.currentMouseState.X / _UIscaleFactor,
                AkimboAce.currentMouseState.Y / _UIscaleFactor
            );
        }
    }
}
