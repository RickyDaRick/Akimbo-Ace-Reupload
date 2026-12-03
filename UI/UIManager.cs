
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using static Akimbo_Ace.AkimboAce;
using static Akimbo_Ace.ExtendedUtil;
using static System.Net.Mime.MediaTypeNames;

namespace Akimbo_Ace.UI
{
    /// <summary>
    /// Provides centralized management of UI resources, animations, and rendering for the application's user interface.
    /// Implements a singleton pattern to ensure a single instance throughout the application's lifecycle.
    /// </summary>
    /// <remarks>UIManager handles loading and organizing textures, fonts, and animation states required for
    /// rendering UI elements. It exposes methods for loading content, updating animation states, and drawing UI visuals
    /// based on the current game state. Access the singleton instance via the <see cref="Instance"/> property to
    /// interact with UI functionality across the application.</remarks>
    public class UIManager
    {
        private Dictionary<string, Texture2D> Textures = new Dictionary<string, Texture2D>();
        private Dictionary<string, RectangleF> TexturesRect = new Dictionary<string, RectangleF>();
        private Dictionary<string, SpriteFont> Fonts = new Dictionary<string, SpriteFont>();
        private List<Button> buttons = new List<Button>();
        private List<TextBox> textBoxes = new List<TextBox>();
        private List<Container> containers = new List<Container>();

        private Stopwatch AnimationTimer = new Stopwatch();
        private List<object> animation = new List<object>();
        private float switching = 0;
        private bool isAnimationSet = false;
        private Button clicked;
        private Button hold;
        private byte page = 0;
        private string pageError = "";

        // Level Editor Variables
        private Vector2 mapHome;
        private LevelEditorMapTiles[,] mapTiles = new LevelEditorMapTiles[10, 10];
        private List<object> mapVariables;
        private List<object[]> levelEditorObject;
        private Texture2D activeTile;
        private string editorLevelSelected;
        private String activeTileType;
        private float wallRotate = 0f;
        private Object[] activeObject = new object[4];
        private int mapTileSize;
        
        public bool ButtonHovered { get; private set; }
        public AkimboAce.GameState nextState;
        public enum ButtonAction
        {
            none,

            changeGameState,
            changePage,
            levelSelect,

            scroll,
            scrollX,

            editorItemSelect,
            editorItemPrevious,
            editorCreateNew,
            editorChangeSettings,
            editorMenu,
            editorOverwrite,
            editorSave,
            editorLoad,
            editorDelete,
            editorSelectedLevel,

            pause,
            playLevel,
            
            EXIT
        }

        private static UIManager _instance;
        /// <summary>
        /// Constructor for a singleton of UIManager.
        /// </summary>
        public static UIManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new UIManager();
                }
                return _instance;
            }
        }

        /// <summary>
        /// Loads the title logo texture and its display rectangle from the specified content manager.
        /// </summary>
        /// <remarks>This method adds the loaded texture and its corresponding rectangle to the internal
        /// collections for later use in rendering. Call this method before attempting to access the title logo texture
        /// or its rectangle.</remarks>
        /// <param name="Content">The content manager used to load the title logo texture resource.</param>
        public void LoadContent(Microsoft.Xna.Framework.Content.ContentManager Content)
        {
            Fonts.Add("SubScript", Content.Load<SpriteFont>("UI/Fonts/SubScript"));
            Fonts.Add("RussoOne-10", Content.Load<SpriteFont>("UI/Fonts/RussoOne-10"));
            Fonts.Add("RussoOne-16", Content.Load<SpriteFont>("UI/Fonts/RussoOne-16"));
            Fonts.Add("RussoOne-24", Content.Load<SpriteFont>("UI/Fonts/RussoOne-24"));
            Fonts.Add("RussoOne-32", Content.Load<SpriteFont>("UI/Fonts/RussoOne-32"));
            Fonts.Add("RussoOne-Body", Content.Load<SpriteFont>("UI/Fonts/RussoOne-Body"));
            Fonts.Add("MonoFonto-14", Content.Load<SpriteFont>("UI/Fonts/MonoFonto-14"));
            Textures.Add("TitleLogo", Content.Load<Texture2D>("AkimboAce-TitleLogo"));
            Textures.Add("Scroll", Content.Load<Texture2D>("UI/Scroll"));
            Textures.Add("ScrollX", Content.Load<Texture2D>("UI/ScrollX"));
            Textures.Add("PlayButton", Content.Load<Texture2D>("UI/MainMenu/PlayButton"));
            Textures.Add("EditorButton", Content.Load<Texture2D>("UI/MainMenu/EditorButton"));
            Textures.Add("ExitButton", Content.Load<Texture2D>("UI/MainMenu/ExitButton"));
            Textures.Add("Training", Content.Load<Texture2D>("UI/LevelSelect/Map Buttons/Training"));
            Textures.Add("Custom", Content.Load<Texture2D>("UI/LevelSelect/Map Buttons/Custom"));
            Textures.Add("Bank", Content.Load<Texture2D>("UI/LevelSelect/Map Buttons/Bank"));
            Textures.Add("Level", Content.Load<Texture2D>("UI/LevelSelect/LevelButton"));
            Textures.Add("PlayLevel", Content.Load<Texture2D>("UI/LevelSelect/PlayLevel"));
            Textures.Add("NoCustom", Content.Load<Texture2D>("UI/LevelSelect/NoCustom"));
            Textures.Add("Back", Content.Load<Texture2D>("UI/BackButton"));
            Textures.Add("HUD_Center", Content.Load<Texture2D>("UI/HUD/Center"));
            Textures.Add("HUD_Kills", Content.Load<Texture2D>("UI/HUD/Kills"));
            Textures.Add("PreviousTile", Content.Load<Texture2D>("UI/LevelEditor/PreviousTile"));
            Textures.Add("CurrentTile", Content.Load<Texture2D>("UI/LevelEditor/CurrentTile"));
            Textures.Add("LevelEditorButton", Content.Load<Texture2D>("UI/LevelEditor/LevelEditorButton"));
            Textures.Add("LevelComplete_True", Content.Load<Texture2D>("UI/LevelSelect/LevelComplete_true"));
            Textures.Add("LevelComplete_False", Content.Load<Texture2D>("UI/LevelSelect/LevelComplete_false"));
            Textures.Add("PauseButton", Content.Load<Texture2D>("UI/HUD/Pause"));
            Textures.Add("ResumeButton", Content.Load<Texture2D>("UI/HUD/ResumeButton"));
            Textures.Add("QuitButton", Content.Load<Texture2D>("UI/HUD/QuitButton"));
            Textures.Add("RestartButton", Content.Load<Texture2D>("UI/HUD/RestartButton"));
            Textures.Add("NextLevelButton", Content.Load<Texture2D>("UI/HUD/NextLevelButton"));
            Textures.Add("EditorMenuButton", Content.Load<Texture2D>("UI/LevelEditor/EditorMenuButton"));
            Textures.Add("CreateNewButton", Content.Load<Texture2D>("UI/LevelEditor/CreateButton"));
            Textures.Add("LevelSettings", Content.Load<Texture2D>("UI/LevelEditor/LevelSettingsButton"));
            Textures.Add("LoadButton", Content.Load<Texture2D>("UI/LevelEditor/LoadButton"));
            Textures.Add("SaveButton", Content.Load<Texture2D>("UI/LevelEditor/SaveButton"));
            Textures.Add("ConfirmCreate", Content.Load<Texture2D>("UI/LevelEditor/ConfirmCreate"));
            Textures.Add("ConfirmDelete", Content.Load<Texture2D>("UI/LevelEditor/ConfirmDelete"));
            Textures.Add("ConfirmEdit", Content.Load<Texture2D>("UI/LevelEditor/ConfirmEdit"));
            Textures.Add("ConfirmLoad", Content.Load<Texture2D>("UI/LevelEditor/ConfirmLoad"));
            Textures.Add("ConfirmSave", Content.Load<Texture2D>("UI/LevelEditor/ConfirmSave"));
            Textures.Add("ConfirmOverwrite", Content.Load<Texture2D>("UI/LevelEditor/ConfirmOverwrite"));
            TexturesRect.Add("TitleLogo", new RectangleF(new Vector2(0f, 0f), new Vector2(Textures["TitleLogo"].Width / 4, Textures["TitleLogo"].Height / 4), 0.0f));
            string contentRoot = Path.Combine(
                Directory.GetCurrentDirectory(),
                Content.RootDirectory
            );
            string path = Path.Combine(contentRoot, "Game", "Map");
            foreach (string file in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
            {
                string fileName = Path.GetFileNameWithoutExtension(file);
                string relativePath = Path.Combine("Game/Map", Path.GetRelativePath(path, file));
                relativePath = Path.ChangeExtension(relativePath, null).Replace("\\", "/");
                Textures.Add(fileName, Content.Load<Texture2D>(relativePath));
            }
        }

        /// <summary>
        /// Sets the positions, animation variables, buttons, and containers at the start of the game state.
        /// </summary>
        public void AnimationSet()
        {
            isAnimationSet = true;
            AnimationTimer.Reset();
            AnimationTimer.Start();
            animation.Clear();
            buttons.Clear();
            textBoxes.Clear();
            containers.Clear();
            page = 0;
            switch (currentState)
            {
                case AkimboAce.GameState.MainMenu:
                    animation.Add(0f);
                    TexturesRect["TitleLogo"] = new RectangleF(new Vector2(175, -350), TexturesRect["TitleLogo"].Size, 0.0f);
                    buttons.Add(new Button(AkimboAce.GameState.LevelSelect, Textures["PlayButton"], new Vector2(-400, 350),0.2f));
                    buttons.Add(new Button(AkimboAce.GameState.LevelEditor, Textures["EditorButton"], new Vector2(-450, 400), 0.2f));
                    buttons.Add(new Button(null, Textures["ExitButton"], new Vector2(-500, 450), 0.2f, ButtonAction.EXIT));
                    break;
                
                case AkimboAce.GameState.LevelSelect:
                    animation.Add(0f);
                    page = 1;
                    animation.Add("Training");
                    animation.Add("Level 1");
                    buttons.Add(new Button("Training|Level 1", Textures["PlayLevel"], new Vector2(650, 610), 0.2f, ButtonAction.playLevel));
                    containers.Add(new Container(630, 120, 450, 550, new Color(0f, 0f, 0f, 0.25f)));
                    for (int j = 0; j < ((List<object>)LevelData["Maps"]).Count; j++)
                    {
                        containers.Add(new Container(160, 120, 450, 550, new Color(0f, 0f, 0f, 0.25f),true));
                        containers[j+1].Fonts = Fonts;
                        containers[j + 1].RequiredTextures.Add("LevelComplete_True", Textures["LevelComplete_True"]);
                        containers[j + 1].RequiredTextures.Add("LevelComplete_False", Textures["LevelComplete_False"]);
                        containers[j + 1].RequiredTextures.Add("Scroll", Textures["Scroll"]);

                        containers[j+1].uniqueIdentity = (string)((List<object>)LevelData["Maps"])[j];
                        buttons.Add(new Button(j, Textures[containers[j+1].uniqueIdentity], new Vector2(650, -550), 0.2f,ButtonAction.changePage));
                        Dictionary<string, object> _map = (LevelData[(string)((List<object>)LevelData["Maps"])[j]] as Dictionary<string, object>);
                        for (int i = 0; i < _map.Count; i++)
                        {
                            containers[j+1].AddButton(new Button("Level " + (i + 1), Textures["Level"], new Vector2(175, 130+(i*75)), 0.3f, ButtonAction.levelSelect));
                        }
                    }
                    buttons.Add(new Button(AkimboAce.GameState.MainMenu, Textures["Back"], new Vector2(1500, 40), 0.15f));
                    break;

                case AkimboAce.GameState.LevelEditor:
                    wallRotate = 0f;
                    containers.Add(new Container(150, 75, 350, 475, new Color(0f, 0f, 0f, 0.75f)));
                    levelEditorObject = new List<object[]>();
                    mapVariables = new List<object>{"Untitled Level", 10, 10, 30};
                    mapTiles = new LevelEditorMapTiles[10, 10];
                    containers[0].RequiredTextures.Add("Scroll", Textures["Scroll"]);
                    containers[0].AddText(new Vector2(185, 100), Fonts["RussoOne-16"], Color.White, Color.Black, "--- EDITOR SELECTION ---");
                    buttons.Add(new Button(null, Textures["PreviousTile"], new Vector2(150, 565), 0.25f, ButtonAction.editorItemPrevious));
                    buttons.Add(new Button(null, Textures["EditorMenuButton"], new Vector2(-1000, 50), 0.25f, ButtonAction.editorMenu));
                    PopulateEditorSection(new Vector2(165, 135), 0.019f, "ACTORS:", "object", "Icon");
                    PopulateEditorSection(new Vector2(165, 235), 0.0225f, "WALLS:", "wall", "-Wall", "-Wall-Corner", "-Wall-EndTop", "-Wall-EndBottom","Blank Square");
                    PopulateEditorSection(new Vector2(165, 575), 0.0225f, "FLOORS:", "floor", "-Floor");
                    PopulateEditorSection(new Vector2(165, 675), 0.075f, "DOORS:", "door", "-Door");
                    PopulateEditorSection(new Vector2(165, 775), 0.075f, "FURNITURE:", "object", "-Table","-Chair","-Plant");
                    mapHome = new Vector2(580, 150);
                    mapTileSize = 50;
                    for (int i = 0; i < mapTiles.GetLength(0); i++)
                    {
                        for (int j = 0; j < mapTiles.GetLength(1); j++)
                        {

                            mapTiles[i, j] = new LevelEditorMapTiles(Textures["Blank Square"]);
                        }
                    }
                    activeTile = Textures["Training-Wall"];
                    activeTileType = "wall";
                    buttons[0].Action = Textures["Training-Floor"];
                    containers.Add(new Container(-1000, 0, 500, 800, new Color(0.227f, 0.251f, 0.373f)));
                    containers.Add(new Container(0, 0, 2000, 720, Color.Black*0.75f));
                    containers[1].AddText(new Vector2(35, 50), Fonts["RussoOne-24"], Color.White, Color.Black, "EDITOR MENU:");
                    containers[1].AddText(new Vector2(35, 90), Fonts["RussoOne-Body"], new Color(0.227f*2, 0.251f*2, 0.373f*2), Color.Black, "MAKE SURE YOU SAVE BEFORE QUITTING!");
                    containers[1].AddButton(new Button(AkimboAce.GameState.MainMenu, Textures["QuitButton"],new Vector2(35, 650), 0.25f));
                    containers[1].AddButton(new Button(1, Textures["CreateNewButton"], new Vector2(35, 150), 0.25f, ButtonAction.changePage));
                    containers[1].AddButton(new Button(2, Textures["SaveButton"], new Vector2(35, 250), 0.25f, ButtonAction.changePage));
                    containers[1].AddButton(new Button(3, Textures["LoadButton"], new Vector2(35, 300), 0.25f, ButtonAction.changePage));
                    containers[1].AddButton(new Button(4, Textures["LevelSettings"], new Vector2(35, 350), 0.25f, ButtonAction.changePage));
                    containers[2].AddText(new Vector2(650, 100), Fonts["RussoOne-24"], Color.Black, new Color(0.227f * 2, 0.251f * 2, 0.373f * 2), "CREATE NEW LEVEL:");
                    containers[2].AddText(new Vector2(650, 150), Fonts["RussoOne-16"],Color.Black, Color.Gray, "LEVEL NAME:");
                    textBoxes.Add(new TextBox(new Vector2(800, 150), new Vector2(200, 30), Color.White * 0.5f, Color.White, 32, "Untitled Level"));
                    containers[2].AddText(new Vector2(650, 200), Fonts["RussoOne-16"], Color.Black, Color.Gray, "TIME LIMIT (s):");
                    textBoxes.Add(new TextBox(new Vector2(830, 200), new Vector2(60, 30), Color.White * 0.5f, Color.White, 32, "30",true));
                    containers[2].AddText(new Vector2(650, 250), Fonts["RussoOne-16"], Color.Black, Color.Gray, "MAP SIZE:        X");
                    textBoxes.Add(new TextBox(new Vector2(770, 250), new Vector2(30, 30), Color.White * 0.5f, Color.White, 2, "10", true));
                    textBoxes.Add(new TextBox(new Vector2(830, 250), new Vector2(30, 30), Color.White * 0.5f, Color.White, 2, "10", true));
                    containers[2].AddButton(new Button(null, Textures["ConfirmCreate"], new Vector2(740, 450),0.3f, ButtonAction.editorCreateNew));
                    containers[2].AddText(new Vector2(650, 100), Fonts["RussoOne-24"], Color.Black, new Color(0.227f * 2, 0.251f * 2, 0.373f * 2), "EDIT LEVEL SETTINGS:");
                    containers[2].AddButton(new Button(null, Textures["ConfirmEdit"], new Vector2(720, 450), 0.3f, ButtonAction.editorChangeSettings));
                    containers[2].AddText(new Vector2(650, 100), Fonts["RussoOne-24"], Color.Black, new Color(0.227f * 2, 0.251f * 2, 0.373f * 2), "SAVE LEVEL:");
                    containers[2].AddButton(new Button(null, Textures["ConfirmSave"], new Vector2(720, 450), 0.3f, ButtonAction.editorSave));
                    containers[2].AddButton(new Button(null, Textures["ConfirmOverwrite"], new Vector2(720, 490), 0.3f, ButtonAction.editorOverwrite));
                    containers[2].AddText(new Vector2(650, 100), Fonts["RussoOne-24"], Color.Black, new Color(0.227f * 2, 0.251f * 2, 0.373f * 2), "LOAD LEVEL:");
                    containers[2].AddButton(new Button(null, Textures["ConfirmLoad"], new Vector2(740, 450), 0.3f, ButtonAction.editorLoad));
                    containers[2].AddButton(new Button(null, Textures["ConfirmDelete"], new Vector2(740, 490), 0.3f, ButtonAction.editorDelete));
                    containers.Add(new Container(new RectangleF(650, 200, 350, 200), new Color(0.2f,0.2f,0.2f),true));
                    containers[3].RequiredTextures.Add("Scroll", Textures["Scroll"]);
                    animation.Add(true);
                    page = 1;
                    break;
                case AkimboAce.GameState.Game:
                    AkimboAce.Game.IsPaused = false;
                    animation.Add(0f);
                    animation.Add(_screenCenter);
                    animation.Add(_screenCenter);
                    animation.Add(0f);
                    animation.Add(0f);
                    animation.Add(1.5f);
                    animation.Add(Vector2.Zero);
                    animation.Add(0f);
                    buttons.Add(new Button(true, Textures["PauseButton"], new Vector2(1120, 20), 0.25f, ButtonAction.pause));
                    buttons.Add(new Button(false, Textures["ResumeButton"], new Vector2(440, 280), 0.25f, ButtonAction.pause));
                    buttons.Add(new Button("restart", Textures["RestartButton"], new Vector2(440, 330), 0.25f, ButtonAction.playLevel));
                    buttons.Add(new Button(AkimboAce.GameState.MainMenu, Textures["QuitButton"], new Vector2(440, 380), 0.25f));
                    buttons.Add(new Button("next", Textures["NextLevelButton"], new Vector2(440, 280), 0.25f, ButtonAction.playLevel));
                    break;
            }
            foreach (TextBox textbox in textBoxes)
            {
                textbox.Font = Fonts["MonoFonto-14"];
                textbox.RequiredTextures.Add("ScrollX", Textures["ScrollX"]);
            }
        }

        /// <summary>
        /// Changes animation variables and positions during the game state. Updates every frame.
        /// </summary>
        public void Update()
        {
            ButtonHovered = false;
            foreach (Button b in buttons) if (b.IsHovered && b.Alpha > 0.9f) ButtonHovered = true;
            bool forwarded = true;
            if (IsKeyJustPressed(Keys.Escape))
                switch (currentState) {
                    case AkimboAce.GameState.MainMenu: EXIT_GAME = true; break;
                    case AkimboAce.GameState.LevelEditor:
                        animation[0] = !(bool)animation[0];
                        page = 0;
                        pageError = "";
                        clicked = null;
                        break;
                    case AkimboAce.GameState.LevelSelect:
                        switching = 1;
                        clicked = new Button(AkimboAce.GameState.MainMenu, Textures["Blank Square"], Vector2.Zero, 0);
                        break;
                }
            if (clicked == null) {
                foreach (TextBox textbox in textBoxes)
                {
                    if (textbox.Alpha > 0.1f)
                    {
                        if (textbox.IsHovered)
                            Mouse.SetCursor(MouseCursor.IBeam);
                        if (textbox.IsActive)
                        {
                            if (currentKeyboardState.GetPressedKeys().Length == 0)
                            {
                                textbox.justPressed = true;
                                textbox.typeTimer = 0;
                            }
                            textbox.typeTimer -= _delta;
                            foreach (Keys key in currentKeyboardState.GetPressedKeys())
                            {
                                if (!KeyTimer.Keys.Contains(key) || KeyTimer[key] == 0.15f) continue;
                                if (KeyTimer[key] == 0.1f || KeyTimer[key] == 0.2f)
                                {
                                    /*textbox.typeTimer = 0.03f;
                                    if (textbox.justPressed)
                                        textbox.typeTimer = 0.3f;*/
                                    textbox.justPressed = false;
                                    if (currentKeyboardState.GetPressedKeys().Length == 1 && currentKeyboardState.GetPressedKeys()[0] == Keys.LeftShift)
                                    {
                                        textbox.justPressed = true;
                                        textbox.typeTimer = 0;
                                    }
                                    if (key == Keys.Back && textbox.text.Length > 0) { textbox.text = textbox.text.Substring(0, textbox.text.Length - 1); break; }
                                    if (key == Keys.Enter || key == Keys.OemTilde) { textbox.IsActive = false; break; }

                                    if (textbox.numsOnly)
                                    {
                                        if ((key >= Keys.D0 && key <= Keys.D9) || (key >= Keys.NumPad0 && key <= Keys.NumPad9) || key == Keys.OemMinus || key == Keys.Subtract)
                                        {
                                            string input = (key == Keys.OemMinus || key == Keys.Subtract) ? "-" : ((char)key).ToString();
                                            if (input == "-" && textbox.text.Contains("-")) continue;

                                            string newText = textbox.text + input;

                                            if (int.TryParse(newText, out int val))
                                            {
                                                int charCount = newText.Length;
                                                if (charCount >= 0 && charCount <= textbox.Max)
                                                    textbox.text = newText;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        string input = GetCharFromKey(key, currentKeyboardState.IsKeyDown(Keys.LeftShift) || currentKeyboardState.IsKeyDown(Keys.RightShift));
                                        if (!string.IsNullOrEmpty(input) && textbox.text.Length < textbox.Max)
                                            textbox.text += input;
                                    }
                                    textbox.AddScroll(new Vector2(textbox.ContainerRectangle.X + 10+(textbox.text.Length * 9), 0));
                                }
                            }
                            if (Mouse.GetState().LeftButton == ButtonState.Pressed) textbox.IsActive = false;
                            forwarded = false;
                            break;
                        }
                        if (textbox.ScrollBar != null)
                        {
                            if (textbox.ScrollBar.IsClicked)
                            {
                                forwarded = false;
                                textbox.IsActive = false;
                                hold = textbox.ScrollBar;
                                textbox._scrollGrabOffset = GetVirtualMousePosition().X - textbox.ScrollBar.position.X;
                            }

                            float scrollbarWidth = textbox.ScrollBar.textureReference.Width * textbox.ScrollBar.buttonScale;
                            float trackWidth = textbox.ContainerRectangle.Width - scrollbarWidth;
                            float maxScroll = (float)textbox.ScrollBar.Action - (textbox.ContainerRectangle.X + textbox.ContainerRectangle.Width);

                            if (hold == textbox.ScrollBar && currentMouseState.LeftButton == ButtonState.Pressed)
                            {
                                textbox.ScrollBar.position.X = GetVirtualMousePosition().X - textbox._scrollGrabOffset;
                            }
                            else if (textbox.ContainerRectangle.toRectangleI().Contains(GetVirtualMousePosition()))
                            {
                                int scrollDelta = currentMouseState.ScrollWheelValue - lastMouseState.ScrollWheelValue;
                                textbox.ScrollBar.position.X -= scrollDelta * 0.15f;
                            }
                            else
                            {
                                hold = null;
                            }

                            if (hold == textbox.ScrollBar && currentMouseState.LeftButton == ButtonState.Pressed
                                || textbox.ContainerRectangle.toRectangleI().Contains(GetVirtualMousePosition()))
                            {
                                if (textbox.ScrollBar.position.X < textbox.ContainerRectangle.X)
                                    textbox.ScrollBar.position.X = textbox.ContainerRectangle.X;
                                if (textbox.ScrollBar.position.X + scrollbarWidth > textbox.ContainerRectangle.X + textbox.ContainerRectangle.Width)
                                    textbox.ScrollBar.position.X = (textbox.ContainerRectangle.X + textbox.ContainerRectangle.Width) - scrollbarWidth;

                                float scrollRatio = (textbox.ScrollBar.position.X - textbox.ContainerRectangle.X) / trackWidth;
                                textbox.ScrollX = scrollRatio * maxScroll;
                            }
                        }
                        if (textbox.IsReleased && forwarded)
                            textbox.IsActive = true;
                    }
                }
                foreach (Button button in buttons)
                {
                    if (button.IsHovered && button.Alpha > 0.1)
                        Mouse.SetCursor(MouseCursor.Hand);
                    if (button.IsReleased && button.Alpha > 0.1 && forwarded)
                    {
                        clicked = button;
                        switch (clicked.ActionClass)
                        {
                            case ButtonAction.changeGameState:
                                switching = 1; 
                                break;
                            case ButtonAction.changePage:
                                page = (byte)(int)button.Action;
                                pageError = "";
                                clicked = null;
                                if (currentState == AkimboAce.GameState.LevelSelect)
                                {
                                    if (containers[page + 1].Buttons.Count > 0) {
                                        animation[2] = (string)containers[page + 1].Buttons[0].Action;
                                        buttons[0].Action = (LevelData["Maps"] as List<object>)[page] + "|" + animation[2];
                                    }
                                }
                                break;
                            case ButtonAction.editorItemPrevious:
                                if (buttons[0].Action != null)
                                {
                                    Texture2D temp = activeTile;
                                    activeTile = (Texture2D)buttons[0].Action;
                                    foreach (Button b in containers[0].Buttons)
                                        if (activeTile == b.helperVariable)
                                            activeTileType = (String)b.Action;
                                    buttons[0].Action = temp;
                                }
                                clicked = null;
                                break;
                            case ButtonAction.pause:
                                AkimboAce.Game.IsPaused = (bool)button.Action;
                                clicked = null;
                                break;
                            case ButtonAction.editorMenu:
                                animation[0] = !(bool)animation[0];
                                page = 0;
                                pageError = "";
                                clicked = null;
                                break;
                            case ButtonAction.playLevel:
                                switching = 1;
                                break;
                            case ButtonAction.EXIT:
                                EXIT_GAME = true;
                                break;
                        }
                        break;
                    }
                }
                foreach (Container container in containers)
                {
                    if (container.Alpha > 0.1f && forwarded)
                    {
                        if (container.ScrollBar != null)
                        {
                            if (container.ScrollBar.IsClicked)
                            {
                                hold = container.ScrollBar;
                                container._scrollGrabOffset = GetVirtualMousePosition().Y - container.ScrollBar.position.Y;
                            }

                            float scrollbarHeight = (Textures["Scroll"].Height * container.ScrollBar.buttonScale)/3f;
                            float trackHeight = container.ContainerRectangle.Height - scrollbarHeight;
                            float maxScroll = (float)container.ScrollBar.Action - (container.ContainerRectangle.Y + container.ContainerRectangle.Height) + scrollbarHeight;

                            if (hold == container.ScrollBar && currentMouseState.LeftButton == ButtonState.Pressed)
                            {
                                container.ScrollBar.position.Y = GetVirtualMousePosition().Y - container._scrollGrabOffset;
                            }
                            else if (container.ContainerRectangle.toRectangleI().Contains(GetVirtualMousePosition()))
                            {
                                int scrollDelta = currentMouseState.ScrollWheelValue - lastMouseState.ScrollWheelValue;
                                container.ScrollBar.position.Y -= scrollDelta * 0.15f;
                            }
                            else
                            {
                                hold = null;
                            }

                            if (hold == container.ScrollBar && currentMouseState.LeftButton == ButtonState.Pressed
                                || container.ContainerRectangle.toRectangleI().Contains(GetVirtualMousePosition()))
                            {
                                if (container.ScrollBar.position.Y < container.ContainerRectangle.Y)
                                    container.ScrollBar.position.Y = container.ContainerRectangle.Y;
                                if (container.ScrollBar.position.Y + scrollbarHeight > container.ContainerRectangle.Y + container.ContainerRectangle.Height)
                                    container.ScrollBar.position.Y = (container.ContainerRectangle.Y + container.ContainerRectangle.Height) - scrollbarHeight;

                                float scrollRatio = (container.ScrollBar.position.Y - container.ContainerRectangle.Y) / trackHeight;
                                container.ScrollY = scrollRatio * maxScroll;
                            }
                        }
                        foreach (Button button in container.Buttons)
                        {
                            Vector2 drawPos = button.position - new Vector2(0, container.ScrollY);
                            float btnWidth = button.textureReference.Width * button.buttonScale;
                            float btnHeight = button.textureReference.Height * button.buttonScale / 3f;

                            RectangleF buttonScreenRect = new RectangleF(
                                drawPos.X,
                                drawPos.Y,
                                btnWidth,
                                btnHeight
                            );
                            bool isInContainerBounds = container.ContainerRectangle.Contains(GetVirtualMousePosition()) &&buttonScreenRect.Contains(GetVirtualMousePosition());
                            if (button.IsHovered && button.Alpha > 0.1 && isInContainerBounds)
                                Mouse.SetCursor(MouseCursor.Hand);
                            if (button.IsReleased && button.Alpha > 0.1f && isInContainerBounds)
                            {
                                if (container.focusableButtons)
                                    container.LastFocused = button;
                                switch (button.ActionClass)
                                {
                                    case ButtonAction.levelSelect:
                                        animation[2] = button.Action;
                                        buttons[0].Action = animation[1] + "|" + animation[2];
                                        break;
                                    case ButtonAction.editorItemSelect:
                                        if (activeTile != (Texture2D)button.helperVariable)
                                            buttons[0].Action = activeTile;
                                        activeTile = (Texture2D)button.helperVariable;
                                        activeTileType = (String)button.Action;
                                        activeObject = new object[4];
                                        foreach (List<object> image in container.Images)
                                        {
                                            if(image[2] == button.helperVariable)
                                            {
                                                activeObject[3] = (float)image[1]/30;
                                                break;
                                            }
                                        }
                                        break;
                                    case ButtonAction.changeGameState:
                                        switching = 1;
                                        clicked = button;
                                        break;
                                    case ButtonAction.changePage:
                                        page = (byte)(int)button.Action;
                                        if (currentState == AkimboAce.GameState.LevelEditor)
                                        {
                                            if (page == 4)
                                            {
                                                textBoxes[0].text = (String)mapVariables[0];
                                                textBoxes[2].text = "" + (int)mapVariables[1];
                                                textBoxes[3].text = "" + (int)mapVariables[2];
                                                textBoxes[1].text = "" + (int)mapVariables[3];
                                            }
                                            if (page == 2 || page == 3)
                                            {
                                                Dictionary<string, object> _customData2 = LevelData["Custom"] as Dictionary<string, object>;
                                                containers[3].Images.Clear();
                                                containers[3].Buttons.Clear();
                                                containers[3].Text.Clear();
                                                containers[3].ScrollBar = null;
                                                containers[3].ScrollY = 0;
                                                if (_customData2.Count == 0)
                                                    containers[3].AddImage(new Vector2(710, 255), 0.2f, Textures["NoCustom"]);
                                                for (int i = 0; i < _customData2.Count; i++)
                                                {
                                                    containers[3].AddButton(new Button("Level " + (i + 1), Textures["Level"], new Vector2(660, 210 + (i * 60)), 0.23f, ButtonAction.editorSelectedLevel));
                                                    containers[3].AddText(new Vector2(675, 212 + (i * 60)), Fonts["SubScript"], Color.Gray, Color.Black, "User Saved :::::::::::::::::::::::::::::::::");
                                                    containers[3].AddText(new Vector2(675, 228 + (i * 60)), Fonts["SubScript"], Color.White, Color.Black, (string)(_customData2["Level " + (i + 1)] as Dictionary<string, object>)["Title"]);
                                                    containers[3].AddText(new Vector2(675, 243 + (i * 60)), Fonts["SubScript"], Color.White, Color.Black, ((double)(_customData2["Level " + (i + 1)] as Dictionary<string, object>)["Time Limit"]).ToString() + " Seconds (Time Limit)");
                                                    if ("Level " + (i + 1) == editorLevelSelected)
                                                        containers[3].LastFocused = containers[3].Buttons[containers[3].Buttons.Count - 1];
                                                }
                                            }
                                        }
                                        pageError = "";
                                        break;
                                    case ButtonAction.editorSelectedLevel:
                                        editorLevelSelected = (string)button.Action;
                                        break;
                                    case ButtonAction.editorSave:
                                        bool success = true;
                                        Dictionary<string, object> _customData = LevelData["Custom"] as Dictionary<string, object>;
                                        for (int i = 0; i < _customData.Count; i++)
                                        {
                                            if ("Level "+(i+1)!= editorLevelSelected)
                                            {
                                                if ((string)(_customData["Level " + (i + 1)] as Dictionary<string, object>)["Title"] == (string)mapVariables[0])
                                                {
                                                    pageError = "!ERROR SAVING: The level's name is taken! Did you mean to overwrite?";
                                                    success = false;
                                                    break;
                                                }
                                                    
                                            }
                                        }
                                        bool nameFound = false;
                                        for (int i = 0; i < levelEditorObject.Count; i++)
                                            if (((Texture2D)levelEditorObject[i][0]).Name.Contains("EnemyIcon"))
                                                nameFound = true;
                                        if (!nameFound)
                                        {
                                            pageError = "!ERROR SAVING: The map must include at least one Enemy Actor! (look for the red actor)";
                                            success = false;
                                        }
                                        for (int i = 0; i < levelEditorObject.Count; i++)
                                            if (((Texture2D)levelEditorObject[i][0]).Name.Contains("PlayerSpawnIcon"))
                                                nameFound = true;
                                        if (!nameFound)
                                        {
                                            pageError = "!ERROR SAVING: The map must include a Player Actor! (look for the green actor)";
                                            success = false;
                                        }
                                        if (success)
                                        {
                                            List<object[]> mapTileData = new List<object[]>();
                                            for (int i = 0; i < mapTiles.GetLength(0); i++)
                                            {
                                                for (int j = 0; j < mapTiles.GetLength(1); j++)
                                                {
                                                    LevelEditorMapTiles mT = mapTiles[i, j];
                                                    string floorName = null;
                                                    if (mT.FloorTexture != null)
                                                        floorName = Path.GetFileName(mT.FloorTexture.Name);
                                                    string wallName = null;
                                                    if (mT.WallTexture != null)
                                                        wallName = Path.GetFileName(mT.WallTexture.Name);
                                                    mapTileData.Add([floorName, wallName, new[] { i * 10, j * 10 }, mT.Rotate]);
                                                }
                                            }
                                            List<object[]> mapObjectData = new List<object[]>();
                                            for (int i = 0; i < levelEditorObject.Count; i++)
                                            {
                                                mapObjectData.Add([Path.GetFileName(((Texture2D)levelEditorObject[i][0]).Name), new[] { ((Vector2)(levelEditorObject[i][1])).X * (float)levelEditorObject[i][3], ((Vector2)(levelEditorObject[i][1])).Y * (float)levelEditorObject[i][3] }, (float)levelEditorObject[i][2], (float)levelEditorObject[i][3]]);
                                            }
                                            int[] grid1 = { mapTiles.GetLength(0), mapTiles.GetLength(1) };
                                            var newCustom = new Dictionary<string, object>
                                            {
                                                ["Title"] = (string)mapVariables[0],
                                                ["Details"] = "Custom Level by User",
                                                ["Time Limit"] = (int)mapVariables[3],
                                                ["Personal Best"] = 0,
                                                ["Completed?"] = false,
                                                ["_data"] = new Dictionary<string, object>
                                                {
                                                    ["_grid"] = grid1,
                                                    ["_MapTiles"] = mapTileData,
                                                    ["_Objects"] = mapObjectData
                                                }
                                            };
                                            AddLevelToSection(LevelData, "Custom", "Level "+ (_customData.Count+1), newCustom);
                                            WriteJsonFile(LevelData);
                                            LevelData = ReadLevelData();
                                            pageError = "";
                                            animation[0] = false;
                                            page = 0;
                                            editorLevelSelected = "Level " + (_customData.Count + 1);
                                        }
                                        break;
                                    case ButtonAction.editorOverwrite:
                                        bool success1 = true;
                                        if (editorLevelSelected == null)
                                        {
                                            pageError = "!ERROR SAVING: You must select a level to overwrite!";
                                            break;
                                        }
                                        Dictionary<string, object> _customData3 = LevelData["Custom"] as Dictionary<string, object>;
                                        for (int i = 0; i < _customData3.Count; i++)
                                        {
                                            if ("Level " + (i + 1) != editorLevelSelected)
                                            {
                                                if ((string)(_customData3["Level " + (i + 1)] as Dictionary<string, object>)["Title"] == (string)mapVariables[0])
                                                {
                                                    pageError = "!ERROR SAVING: The level's name is taken! Did you mean to overwrite?";
                                                    success = false;
                                                    break;
                                                }
                                            }
                                        }
                                        bool nameFound2 = false;
                                        for (int i = 0; i < levelEditorObject.Count; i++)
                                            if (((Texture2D)levelEditorObject[i][0]).Name.Contains("EnemyIcon"))
                                                nameFound = true;
                                        if (!nameFound2)
                                        {
                                            pageError = "!ERROR SAVING: The map must include at least one Enemy Actor! (look for the red actor)";
                                            success = false;
                                        }
                                        for (int i = 0; i < levelEditorObject.Count; i++)
                                            if (((Texture2D)levelEditorObject[i][0]).Name.Contains("PlayerSpawnIcon"))
                                                nameFound = true;
                                        if (!nameFound2)
                                        {
                                            pageError = "!ERROR SAVING: The map must include a Player Actor! (look for the green actor)";
                                            success = false;
                                        }
                                        if (success1)
                                        {
                                            List<object[]> mapTileData = new List<object[]>();
                                            for (int i = 0; i < mapTiles.GetLength(0); i++)
                                            {
                                                for (int j = 0; j < mapTiles.GetLength(1); j++)
                                                {
                                                    LevelEditorMapTiles mT = mapTiles[i, j];
                                                    string floorName = null;
                                                    if (mT.FloorTexture != null)
                                                        floorName = Path.GetFileName(mT.FloorTexture.Name);
                                                    string wallName = null;
                                                    if (mT.WallTexture != null)
                                                        wallName = Path.GetFileName(mT.WallTexture.Name);
                                                    mapTileData.Add([floorName, wallName, new[] { i * 10, j * 10 }, mT.Rotate]);
                                                }
                                            }
                                            List<object[]> mapObjectData = new List<object[]>();
                                            for (int i = 0; i < levelEditorObject.Count; i++)
                                            {
                                                mapObjectData.Add([Path.GetFileName(((Texture2D)levelEditorObject[i][0]).Name), new[] { ((Vector2)(levelEditorObject[i][1])).X * (float)levelEditorObject[i][3], ((Vector2)(levelEditorObject[i][1])).Y * (float)levelEditorObject[i][3] }, (float)levelEditorObject[i][2], (float)levelEditorObject[i][3]]);
                                            }
                                            int[] grid1 = { mapTiles.GetLength(0), mapTiles.GetLength(1) };
                                            var newCustom = new Dictionary<string, object>
                                            {
                                                ["Title"] = (string)mapVariables[0],
                                                ["Details"] = "Custom Level by User",
                                                ["Time Limit"] = (int)mapVariables[3],
                                                ["Personal Best"] = 0,
                                                ["Completed?"] = false,
                                                ["_data"] = new Dictionary<string, object>
                                                {
                                                    ["_grid"] = grid1,
                                                    ["_MapTiles"] = mapTileData,
                                                    ["_Objects"] = mapObjectData
                                                }
                                            };
                                            OverwriteLevel(LevelData, "Custom", editorLevelSelected, newCustom);
                                            string savePath = Path.Combine(
                                                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                                "AkimboAce",
                                                "LevelData.json"
                                            );
                                            WriteJsonFile(LevelData);
                                            LevelData = ReadLevelData();
                                            pageError = "";
                                            animation[0] = false;
                                            page = 0;
                                        }
                                        break;
                                    case ButtonAction.editorDelete:
                                        if (editorLevelSelected == null)
                                        {
                                            pageError = "!ERROR SAVING: You must select a level to delete!";
                                            break;
                                        }
                                        DeleteLevelFromSection(LevelData, "Custom", editorLevelSelected);
                                        WriteJsonFile(LevelData);
                                        LevelData = ReadLevelData();
                                        pageError = "";
                                        animation[0] = false;
                                        page = 0;
                                        editorLevelSelected = null;
                                        break;
                                    case ButtonAction.editorLoad:
                                        if (editorLevelSelected == null)
                                        {
                                            pageError = "!ERROR SAVING: You must select a level to load!";
                                            break;
                                        }
                                        LevelData = ReadLevelData();
                                        Dictionary<string, object> _levelData = ((LevelData["Custom"] as Dictionary<string, object>)[editorLevelSelected] as Dictionary<string, object>);
                                        Dictionary<string, object> _mapData = _levelData["_data"] as Dictionary<string, object>;
                                        List<object> grid = _mapData["_grid"] as List<object>;
                                        List<object> mapTileList = _mapData["_MapTiles"] as List<object>;
                                        List<object> objects = _mapData["_Objects"] as List<object>;
                                        mapTiles = new LevelEditorMapTiles[(int)(double)grid[0], (int)(double)grid[1]];
                                        mapVariables = new List<object> { (string)_levelData["Title"], (int)(double)grid[0], (int)(double)grid[1], (int)(double)_levelData["Time Limit"] };
                                        for (int i = 0; i < mapTiles.GetLength(0); i++)
                                        {
                                            for (int j = 0; j < mapTiles.GetLength(1); j++)
                                            {

                                                mapTiles[i, j] = new LevelEditorMapTiles(Textures["Blank Square"]);
                                            }
                                        }
                                        for (int i = 0; i < mapTileList.Count; i++)
                                        {
                                            List<object> mp = mapTileList[i] as List<object>;
                                            if (mp[0] != null)
                                                mapTiles[(int)(double)(mp[2] as List<object>)[0]/10, (int)(double)(mp[2] as List<object>)[1]/10].FloorTexture = Textures[(string)mp[0]];
                                            if (mp[1] != null)
                                                mapTiles[(int)(double)(mp[2] as List<object>)[0]/10, (int)(double)(mp[2] as List<object>)[1]/10].WallTexture = Textures[(string)mp[1]];
                                            mapTiles[(int)(double)(mp[2] as List<object>)[0]/10, (int)(double)(mp[2] as List<object>)[1]/10].Rotate = (float)(double)mp[3];
                                        }
                                        levelEditorObject.Clear();
                                        for (int i = 0; i < objects.Count; i++)
                                        {
                                            Texture2D texture = Textures[(string)(objects[i] as List<object>)[0]];
                                            Vector2 vec = new Vector2((float)(double)((objects[i] as List<object>)[1] as List<object>)[0], (float)(double)((objects[i] as List<object>)[1] as List<object>)[1]);
                                            levelEditorObject.Add(new object[] { texture, vec / (float)(double)(objects[i] as List<object>)[3], (float)(double)(objects[i] as List<object>)[2], (float)(double)(objects[i] as List<object>)[3] });
                                        }
                                        break;
                                    case ButtonAction.editorCreateNew:
                                        if (textBoxes[0].text.Length < 4 || textBoxes[0].text.Length > 32)
                                        {
                                            pageError = "!ERROR CREATING NEW: The level's name should have a length in-between 4 and 32!";
                                            break;
                                        }
                                        Dictionary<string, object> _customs = LevelData["Custom"] as Dictionary<string, object>;
                                        bool nameTaken = false;
                                        for (int i = 0; i < _customs.Count; i++)
                                        {
                                            if ((string)(_customs["Level "+(i+1)] as Dictionary<string, object>)["Title"] == textBoxes[0].text)
                                                nameTaken = true;
                                        }
                                        if (int.Parse(textBoxes[1].text) < 10)
                                        {
                                            pageError = "!ERROR CREATING NEW: The time limit cannot be less than 10 seconds!";
                                            break;
                                        }
                                        if (nameTaken)
                                        {
                                            pageError = "!ERROR CREATING NEW: The level's name is already taken!";
                                            break;
                                        }
                                        if (int.Parse(textBoxes[3].text) < 4 || int.Parse(textBoxes[3].text) > 48 || int.Parse(textBoxes[2].text) < 4 || int.Parse(textBoxes[2].text) > 48)
                                        {
                                            pageError = "!ERROR CREATING NEW: The map size should be in-between 4x4 and 48x48!";
                                            break;
                                        }
                                        mapVariables[0] = textBoxes[0].text;
                                        mapVariables[1] = int.Parse(textBoxes[2].text);
                                        mapVariables[2] = int.Parse(textBoxes[3].text);
                                        mapVariables[3] = int.Parse(textBoxes[1].text);
                                        mapTiles = new LevelEditorMapTiles[int.Parse(textBoxes[2].text), int.Parse(textBoxes[3].text)];
                                        for (int i = 0; i < mapTiles.GetLength(0); i++)
                                        {
                                            for (int j = 0; j < mapTiles.GetLength(1); j++)
                                            {

                                                mapTiles[i, j] = new LevelEditorMapTiles(Textures["Blank Square"]);
                                            }
                                        }
                                        levelEditorObject.Clear();
                                        pageError = "";
                                        animation[0] = false;
                                        page = 0;
                                        break;
                                    case ButtonAction.editorChangeSettings:
                                        if (textBoxes[0].text.Length < 4 || textBoxes[0].text.Length > 32)
                                        {
                                            pageError = "!ERROR CREATING NEW: The level's name should have a length in-between 4 and 32!";
                                            break;
                                        }
                                        Dictionary<string, object> _customs2 = LevelData["Custom"] as Dictionary<string, object>;
                                        bool nameTaken2 = false;
                                        for (int i = 0; i < _customs2.Count; i++)
                                        {
                                            if ((string)(_customs2["Level " + (i+1)] as Dictionary<string, object>)["Title"] == textBoxes[0].text)
                                                nameTaken = true;
                                        }
                                        if (int.Parse(textBoxes[1].text) < 10)
                                        {
                                            pageError = "!ERROR CREATING NEW: The time limit cannot be less than 10 seconds!";
                                            break;
                                        }
                                        if (nameTaken2)
                                        {
                                            pageError = "!ERROR CREATING NEW: The level's name is already taken!";
                                            break;
                                        }
                                        if (int.Parse(textBoxes[3].text) < 4 || int.Parse(textBoxes[3].text) > 48 || int.Parse(textBoxes[2].text) < 4 || int.Parse(textBoxes[2].text) > 48)
                                        {
                                            pageError = "!ERROR CREATING NEW: The map size should be in-between 4x4 and 48x48!";
                                            break;
                                        }
                                        mapVariables[0] = textBoxes[0].text;
                                        mapVariables[1] = int.Parse(textBoxes[2].text);
                                        mapVariables[2] = int.Parse(textBoxes[3].text);
                                        mapVariables[3] = int.Parse(textBoxes[1].text);
                                        LevelEditorMapTiles[,] newMap = new LevelEditorMapTiles[int.Parse(textBoxes[2].text), int.Parse(textBoxes[3].text)];
                                        for (int i = 0; i < newMap.GetLength(0); i++)
                                        {
                                            for (int j = 0; j < newMap.GetLength(1); j++)
                                            {
                                                newMap[i, j] = new LevelEditorMapTiles(Textures["Blank Square"]);
                                            }
                                        }
                                        
                                        int copyW = Math.Min(mapTiles.GetLength(0), int.Parse(textBoxes[2].text));
                                        int copyH = Math.Min(mapTiles.GetLength(1), int.Parse(textBoxes[3].text));
                                        for (int x = 0; x < copyW; x++)
                                            for (int y = 0; y < copyH; y++)
                                                newMap[x, y] = mapTiles[x, y];
                                        mapTiles = newMap;
                                        for (int i = 0; i < levelEditorObject.Count; i++)
                                        {
                                            Texture2D currentTile = (Texture2D)levelEditorObject[i][0];
                                            float currentScale = (float)levelEditorObject[i][3];
                                            Vector2 storedPos = (Vector2)levelEditorObject[i][1];
                                            float rot = (float)levelEditorObject[i][2];

                                            float halfW = currentTile.Width * (mapTileSize * currentScale) / 2;
                                            float halfH = currentTile.Height * (mapTileSize * currentScale) / 2;

                                            Vector2 pos = mapHome + storedPos * (mapTileSize * currentScale);

                                            RectangleF r = new RectangleF(pos.X - halfW, pos.Y - halfH, halfW * 2, halfH * 2, rot);

                                            if (!(r.Intersects(new RectangleF(mapHome.X, mapHome.Y, mapTileSize * mapTiles.GetLength(0), mapTileSize * mapTiles.GetLength(1))) &&
                                                r.Left >= mapHome.X && r.Right <= mapHome.X + mapTileSize * mapTiles.GetLength(0) &&
                                                r.Top >= mapHome.Y && r.Bottom <= mapHome.Y + mapTileSize * mapTiles.GetLength(1)))
                                            {
                                                levelEditorObject.RemoveAt(i);
                                                i--;
                                            }
                                        }
                                        pageError = "";
                                        break;
                                }
                                break;
                            }
                        }
                    }
                }
            }
            switch (currentState)
            {
                case AkimboAce.GameState.MainMenu:
                    if (switching == 0)
                    {
                        TexturesRect["TitleLogo"] = new RectangleF(new Vector2(175, Lerp(TexturesRect["TitleLogo"].Y,150f, _delta * 4)), TexturesRect["TitleLogo"].Size);
                        if (AnimationTimer.ElapsedMilliseconds > 1500)
                            animation[0] = Lerp((float)animation[0], 0.5f, 10 * _delta);
                        if (AnimationTimer.ElapsedMilliseconds > 550)
                        {
                            buttons[0].buttonRect = new RectangleF(new Vector2(Lerp(buttons[0].buttonRect.X, 145, 3 * _delta), 350), buttons[0].buttonRect.Size);
                            buttons[1].buttonRect = new RectangleF(new Vector2(Lerp(buttons[1].buttonRect.X, 145, 3 * _delta), 400), buttons[1].buttonRect.Size);
                            buttons[2].buttonRect = new RectangleF(new Vector2(Lerp(buttons[2].buttonRect.X, 145, 3 * _delta), 450), buttons[2].buttonRect.Size);
                        }
                    }
                    else
                    {
                        switching += _delta;
                        TexturesRect["TitleLogo"] = new RectangleF(new Vector2(Expo(TexturesRect["TitleLogo"].X, 175f, -501f, 3*_delta),150f), TexturesRect["TitleLogo"].Size);
                        animation[0] = (float)animation[0] - _delta;
                        buttons[0].buttonRect = new RectangleF(new Vector2(Expo(buttons[0].buttonRect.X, 145.0f, -500, 3 * _delta), 350), buttons[0].buttonRect.Size);
                        buttons[1].buttonRect = new RectangleF(new Vector2(Expo(buttons[1].buttonRect.X, 145.0f, -500, 3 * _delta), 400), buttons[1].buttonRect.Size);
                        buttons[2].buttonRect = new RectangleF(new Vector2(Expo(buttons[2].buttonRect.X, 145.0f, -500, 3 * _delta), 450), buttons[2].buttonRect.Size);
                    }
                    break;
                case AkimboAce.GameState.LevelEditor:
                    if (switching == 0)
                    {
                        containers[2].Alpha = containers[1].Alpha;
                        if ((bool)animation[0])
                        {
                            containers[1].ContainerRectangle = new RectangleF(Lerp(containers[1].ContainerRectangle.X, 0, 7 * _delta), 0, containers[1].ContainerRectangle.Width, containers[1].ContainerRectangle.Height);
                            containers[1].Alpha = Lerp(containers[1].Alpha, 1f, 7 * _delta);
                            foreach (List<object> text in containers[2].Text)
                                text[5] = 0f;
                            foreach (Button buttons in containers[2].Buttons)
                                buttons.Alpha = 0f;
                            foreach (TextBox textbox in textBoxes)
                                textbox.Alpha = 0f;
                            containers[3].Alpha = 0f;
                            if (page == 1)
                            {
                                containers[2].Text[0][5] = 1f;
                                containers[2].Text[1][5] = 1f;
                                containers[2].Text[2][5] = 1f;
                                containers[2].Text[3][5] = 1f;
                                textBoxes[0].Alpha = 1f;
                                textBoxes[1].Alpha = 1f;
                                textBoxes[2].Alpha = 1f;
                                textBoxes[3].Alpha = 1f;
                                containers[2].Buttons[0].Alpha = 1f;
                            }
                            if (page == 2)
                            {
                                containers[2].Text[5][5] = 1f;
                                containers[2].Buttons[2].Alpha = 1f;
                                containers[2].Buttons[3].Alpha = 1f;
                                containers[3].Alpha = 1f;
                            }
                            if (page == 3)
                            {
                                containers[2].Text[6][5] = 1f;
                                containers[2].Buttons[4].Alpha = 1f;
                                containers[2].Buttons[5].Alpha = 1f;
                                containers[3].Alpha = 1f;
                            }
                            if (page == 4)
                            {
                                containers[2].Text[1][5] = 1f;
                                containers[2].Text[2][5] = 1f;
                                containers[2].Text[3][5] = 1f;
                                containers[2].Text[4][5] = 1f;
                                textBoxes[0].Alpha = 1f;
                                textBoxes[1].Alpha = 1f;
                                textBoxes[2].Alpha = 1f;
                                textBoxes[3].Alpha = 1f;
                                containers[2].Buttons[1].Alpha = 1f;
                            }
                        }
                        else
                        {
                            containers[1].ContainerRectangle = new RectangleF(Lerp(containers[1].ContainerRectangle.X, -containers[1].ContainerRectangle.Width, 7 * _delta), 0, containers[1].ContainerRectangle.Width, containers[1].ContainerRectangle.Height);
                            if (containers[1].ContainerRectangle.X < -containers[1].ContainerRectangle.Width + 100)
                            {
                                containers[1].Alpha = Lerp(containers[1].Alpha, 0f, 7 * _delta);
                                containers[3].Alpha = Lerp(containers[1].Alpha, 0f, 7 * _delta);
                                foreach (TextBox textBox in textBoxes)
                                    textBox.Alpha = Lerp(textBox.Alpha, 0f, 7 * _delta);
                            }
                            containers[0].Alpha = Lerp(containers[0].Alpha, 1.0f, 3 * _delta);
                            
                            if (lastMouseState.RightButton == ButtonState.Pressed && currentMouseState.RightButton == ButtonState.Pressed)
                            {

                                mapHome.X = mapHome.X + (currentMouseState.X - lastMouseState.X)/_UIscaleFactor;
                                mapHome.Y = mapHome.Y + (currentMouseState.Y - lastMouseState.Y)/ _UIscaleFactor;
                            }
                            if (activeTileType == "wall")
                            {
                                if (IsKeyJustPressed(Keys.E) || IsKeyJustPressed(Keys.D) || IsKeyJustPressed(Keys.Left))
                                    wallRotate += MathF.PI / 2;
                                else if (IsKeyJustPressed(Keys.Q) || IsKeyJustPressed(Keys.A) || IsKeyJustPressed(Keys.Right))
                                    wallRotate -= MathF.PI / 2;
                            }
                            if (currentMouseState.LeftButton == ButtonState.Pressed)
                            {

                                float deltaX = GetVirtualMousePosition().X - mapHome.X;
                                float deltaY = GetVirtualMousePosition().Y - mapHome.Y;
                                if ((int)deltaX / mapTileSize < mapTiles.GetLength(0) && (int)deltaY / mapTileSize < mapTiles.GetLength(1)
                                    && currentMouseState.X > containers[0].ContainerRectangle.Width + containers[0].ContainerRectangle.X && deltaX >= 0 && deltaY >= 0)
                                {
                                    if (activeTileType == "wall")
                                    {
                                        mapTiles[(int)deltaX / mapTileSize, (int)deltaY / mapTileSize].WallTexture = activeTile;
                                        mapTiles[(int)deltaX / mapTileSize, (int)deltaY / mapTileSize].Rotate = wallRotate;
                                    }
                                   
                                    if (activeTileType == "floor")
                                        mapTiles[(int)deltaX / mapTileSize, (int)deltaY / mapTileSize].FloorTexture = activeTile;
                                }
                            }
                            if (GetVirtualMousePosition().X > containers[0].ContainerRectangle.Width + containers[0].ContainerRectangle.X)
                            {

                                int deltaTileSize = mapTileSize;
                                mapTileSize -= (lastMouseState.ScrollWheelValue - currentMouseState.ScrollWheelValue) / 20;
                                deltaTileSize = mapTileSize - deltaTileSize;
                                mapHome.X -= deltaTileSize * (int)(GetVirtualMousePosition().X - mapHome.X) / (mapTileSize - deltaTileSize);
                                mapHome.Y -= deltaTileSize * (int)(GetVirtualMousePosition().Y - mapHome.Y) / (mapTileSize - deltaTileSize);
                                if (mapTileSize < 15)
                                {
                                    mapTileSize = 15;
                                }
                            }
                            if (activeTileType == "object")
                            {
                                activeObject[0] = GetVirtualMousePosition();
                                if (activeObject[1] == null)
                                    activeObject[1] = 0f;
                                float _shifter = MathF.PI;
                                if (currentKeyboardState.IsKeyDown(Keys.LeftShift) || currentKeyboardState.IsKeyDown(Keys.RightShift))
                                    _shifter = 0.5f;
                                if (currentKeyboardState.IsKeyDown(Keys.E) || currentKeyboardState.IsKeyDown(Keys.D) || currentKeyboardState.IsKeyDown(Keys.Left))
                                    activeObject[1] = (float)activeObject[1] + (_delta * _shifter);
                                else if (currentKeyboardState.IsKeyDown(Keys.Q) || currentKeyboardState.IsKeyDown(Keys.A) || currentKeyboardState.IsKeyDown(Keys.Right))
                                    activeObject[1] = (float)activeObject[1] - (_delta * _shifter);
                                activeObject[2] = false;
                                if (currentMouseState.X > 400)
                                {
                                    float halfW = activeTile.Width * (mapTileSize * (float) activeObject[3]) / 2;
                                    float halfH = activeTile.Height * (mapTileSize * (float) activeObject[3]) / 2;
                                    Vector2 pos = (Vector2)activeObject[0];
                                    float rot = (float)activeObject[1];
                                    RectangleF r = new RectangleF(pos.X - halfW, pos.Y - halfH, halfW * 2, halfH * 2, rot);
                                    if (r.Intersects(new RectangleF(mapHome.X, mapHome.Y, mapTileSize * mapTiles.GetLength(0), mapTileSize * mapTiles.GetLength(1))))
                                        if (r.Left >= mapHome.X && r.Right <= mapHome.X + mapTileSize * mapTiles.GetLength(0) &&
                                            r.Top >= mapHome.Y && r.Bottom <= mapHome.Y + mapTileSize * mapTiles.GetLength(1))
                                        {
                                            activeObject[2] = true;
                                            if (IsMouseJustPressed("left"))
                                            {
                                                if (activeTile == Textures["PlayerSpawnIcon"])
                                                {
                                                    for (int i = 0; i < levelEditorObject.Count; i++)
                                                    {
                                                        if (levelEditorObject[i][0] == Textures["PlayerSpawnIcon"])
                                                        {
                                                            levelEditorObject.RemoveAt(i);
                                                        }
                                                    }
                                                }
                                                levelEditorObject.Add([activeTile, ((Vector2)activeObject[0] - mapHome) / (mapTileSize * (float)activeObject[3]), activeObject[1], (float)activeObject[3]]);
                                                
                                            }
                                        }
                                }
                            }
                        }
                        buttons[1].buttonRect.Location = containers[1].ContainerRectangle.Location + new Vector2(containers[1].ContainerRectangle.Width - 10, 50);
                    }
                    else
                    {
                        switching += _delta;
                        foreach (Container container in containers)
                            container.Alpha = Lerp(container.Alpha, 0f, 7 * _delta);
                        foreach (Button button in buttons)
                            button.Alpha = Lerp(button.Alpha, 0f, 7 * _delta);
                        foreach (TextBox textBox in textBoxes)
                            textBox.Alpha = Lerp(textBox.Alpha, 0f, 7 * _delta);
                    }
                    break;  
                case AkimboAce.GameState.LevelSelect:
                    if (switching == 0)
                    {
                        if ((LevelData[(string)animation[1]] as Dictionary<string, object>).Count == 0)
                            buttons[0].Alpha = 0;
                        else
                            buttons[0].Alpha = (float)animation[0];
                        animation[0] = Lerp((float)animation[0], 1f, 5 * _delta);
                        containers[0].Alpha = (float)animation[0];
                        animation[1] = containers[page + 1].uniqueIdentity;
                        for (int i = 1; i < buttons.Count - 1; i++)
                        {
                            containers[i].Alpha = 0f;
                            int position = page - (i - 1);
                            if (position == 0)
                                containers[page + 1].Alpha = (float)animation[0];
                            buttons[i].Alpha = MathF.Max(0, (float)animation[0] - Math.Abs(position) * 0.4f);
                            buttons[i].buttonRect = new RectangleF(new Vector2(
                                Lerp(buttons[i].buttonRect.X, (640 - (position * 180) - (buttons[i].textureReference.Width / (2 / buttons[i].buttonScale))), 10 * _delta),
                                Lerp(buttons[i].buttonRect.Y, 50 - buttons[i].buttonScale * 50, 10 * _delta)), buttons[i].buttonRect.Size);
                        }
                        buttons[buttons.Count - 1].buttonRect = new RectangleF(new Vector2(Lerp(buttons[buttons.Count - 1].buttonRect.X, 1150, 3 * _delta), buttons[buttons.Count - 1].buttonRect.Y), buttons[buttons.Count - 1].buttonRect.Size);
                    }
                    else
                    {
                        switching += _delta;
                        animation[0] = Lerp((float)animation[0], 0f, 10 * _delta);
                        for (int i = 0; i < containers.Count; i++)
                        {
                            containers[i].Alpha = Lerp(containers[i].Alpha, 0f, 10 * _delta);
                        }
                        for (int i = 0; i < buttons.Count; i++)
                        {
                            buttons[i].Alpha = Lerp(buttons[i].Alpha, 0f, 10 * _delta);
                        }
                    }
                    break;
                case AkimboAce.GameState.Game:
                    if (switching == 0)
                    {
                        animation[0] = Lerp((float)animation[0], 1f, 10 * _delta);
                        if ((AkimboAce.Game.LevelTitle == "Small Scuffle" && AkimboAce.Game.LevelNumber == "Level 3") && buttons.Count > 4)
                            buttons.RemoveAt(4);
                        if ((float)animation[5] > 0f)
                        {
                            animation[6] = new Vector2(450, 300);
                            animation[5] = (float)animation[5] - _delta;
                            buttons[0].Alpha = -5f;
                            buttons[1].Alpha = -5f;
                            buttons[2].Alpha = -5f;
                            buttons[3].Alpha = -5f;
                            if (buttons.Count > 4)
                                buttons[4].Alpha = -5f;
                        }
                        else
                        {
                            animation[6] = Lerp((Vector2)animation[6], new Vector2(20, 20), 8 * _delta);
                            if (AkimboAce.Game.IsPaused)
                            {
                                buttons[0].Alpha = -5f;
                                buttons[1].Alpha = 1f;
                                buttons[2].Alpha = 1f;
                                buttons[3].Alpha = 1f;
                                if (buttons.Count > 4)
                                    buttons[4].Alpha = -5;
                            }
                            else if (AkimboAce.Game.GameStatus != "none")
                            {
                                buttons[0].Alpha = -5;
                                buttons[1].Alpha = -5f;
                                animation[7] = Lerp((float)animation[7], 1f, 10 * _delta);
                                buttons[2].Alpha = (float)animation[7];
                                buttons[3].Alpha = (float)animation[7];
                                if (buttons.Count > 4 && AkimboAce.Game.GameStatus == "WIN")
                                    buttons[4].Alpha = (float)animation[7];
                            }
                            else
                            {
                                buttons[0].Alpha = (float)animation[0];
                                buttons[1].Alpha = -5f;
                                buttons[2].Alpha = -5f;
                                buttons[3].Alpha = -5f;
                                float timeElapsed = (float)AkimboAce.Game.TimeElapsedInLevel;
                                float timeLimit = (float)AkimboAce.Game.TimeLimitForCurrentLevel;
                                float remainingTime = MathF.Max(0, timeLimit - timeElapsed);
                                if (remainingTime == 0)
                                    AkimboAce.Game.GameStatus = "Game Over: You ran out of time!";
                                else if (AkimboAce.Game.CurrentEnemyCount == 0)
                                {
                                    Dictionary<string, object> currentLevel = (LevelData[AkimboAce.Game.LevelIdentifier.Split("|")[0]] as Dictionary<string, object>)[AkimboAce.Game.LevelIdentifier.Split("|")[1]] as Dictionary<string, object>;
                                    double pb = AkimboAce.Game.TimeElapsedInLevel;
                                    if ((double)currentLevel["Personal Best"] != 0 && pb > (double)currentLevel["Personal Best"])
                                    {
                                        pb = (double)currentLevel["Personal Best"];
                                    }
                                    var _update = new Dictionary<string, object>
                                    {
                                        ["Title"] = currentLevel["Title"],
                                        ["Details"] = currentLevel["Details"],
                                        ["Time Limit"] = currentLevel["Time Limit"],
                                        ["Personal Best"] = pb,
                                        ["Completed?"] = true,
                                        ["_data"] = new Dictionary<string, object>
                                        {
                                            ["_grid"] = (currentLevel["_data"] as Dictionary<string,object>)["_grid"],
                                            ["_MapTiles"] = (currentLevel["_data"] as Dictionary<string, object>)["_MapTiles"],
                                            ["_Objects"] = (currentLevel["_data"] as Dictionary<string, object>)["_Objects"]
                                        }
                                    };
                                    OverwriteLevel(LevelData, AkimboAce.Game.LevelIdentifier.Split("|")[0], AkimboAce.Game.LevelIdentifier.Split("|")[1], _update);
                                    string savePath = Path.Combine(
                                        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                        "AkimboAce",
                                        "LevelData.json"
                                    );
                                    WriteJsonFile(LevelData);
                                    LevelData = ReadLevelData();
                                    AkimboAce.Game.GameStatus = "WIN";
                                }
                            }
                            if (IsKeyJustPressed(Keys.Home) || IsKeyJustPressed(Keys.Escape))
                                AkimboAce.Game.IsPaused = !AkimboAce.Game.IsPaused;
                        }
                        if (AkimboAce.Game.GameStatus != "none")
                            AkimboAce.Game.IsPaused = false;
                    }
                    else
                    {
                        animation[0] = Lerp((float)animation[0], 0f, 10 * _delta);
                        switching += _delta;
                    }
                    break;
            }
            if (switching > 1.5)
            { //this calls to the new AkimboAce.GameState
                if (clicked.Action is string)
                {
                    if ((string) clicked.Action == "next")
                    {
                        string[] parts = AkimboAce.Game.LevelIdentifier.Split('|');
                        string currentMap = parts[0].Trim();
                        string currentLevelStr = parts.Length > 1 ? parts[1].Trim() : "Level 1";
                        if (!int.TryParse(currentLevelStr.Replace("Level ", ""), out int currentLevel))
                            currentLevel = 1;

                        int nextLevelNum = currentLevel + 1;
                        string nextLevelKey = $"Level {nextLevelNum}";
                        bool nextLevelExists = false;

                        if (LevelData != null &&LevelData.TryGetValue(currentMap, out object mapObj) && mapObj is Dictionary<string, object> currentMapData)
                            nextLevelExists = currentMapData.ContainsKey(nextLevelKey);

                        if (nextLevelExists)
                            AkimboAce.Game.LevelIdentifier = $"{currentMap}|{nextLevelKey}";
                        else
                        {
                            if (LevelData != null &&LevelData.TryGetValue("Maps", out object mapsObj) &&mapsObj is List<object> mapsList)
                            {
                                int currentMapIndex = mapsList.IndexOf(currentMap);
                                if (currentMapIndex >= 0 && currentMapIndex + 1 < mapsList.Count)
                                {
                                    string nextMap = "Training";
                                    if (mapsList != null && (currentMapIndex + 1) < mapsList.Count)
                                    {
                                        nextMap = mapsList[currentMapIndex + 1].ToString();
                                    }
                                    AkimboAce.Game.LevelIdentifier = $"{nextMap}|Level 1";
                                }
                                else
                                    AkimboAce.Game.LevelIdentifier = "Training|Level 1";
                            }
                        }
                    }
                    else if ((string)clicked.Action != "restart")
                        AkimboAce.Game.LevelIdentifier = (string)clicked.Action;
                    previousState = AkimboAce.GameState.none;
                    currentState = AkimboAce.GameState.Game;
                } else
                    currentState = (AkimboAce.GameState)clicked.Action;
                isAnimationSet = false;
                clicked = null;
                switching = 0;
            }
        }

        /// <summary>
        /// Draws the appropriate game visuals to the screen based on the specified game state.
        /// </summary>
        /// <remarks>Call this method during the game's draw phase to render state-specific graphics, such
        /// as the main menu or gameplay elements.</remarks>
        /// <param name="spriteBatch">The SpriteBatch instance used to render textures to the screen. Must not be null.</param>
        public void Draw(SpriteBatch spriteBatch)
        {
            if (isAnimationSet)
            {
                if (currentState == AkimboAce.GameState.Game && AkimboAce.Game.IsPaused)
                    spriteBatch.Draw(pixel, new Vector2(0, 0), null, Color.Black * 0.5f, 0, Vector2.Zero, new Vector2(spriteBatch.GraphicsDevice.Viewport.Width, spriteBatch.GraphicsDevice.Viewport.Height), SpriteEffects.None, 1f);
                else if (currentState == AkimboAce.GameState.Game && AkimboAce.Game.GameStatus != "none")
                    spriteBatch.Draw(pixel, new Vector2(0, 0), null, Color.Black * 0.5f * (float)animation[7], 0, Vector2.Zero, new Vector2(spriteBatch.GraphicsDevice.Viewport.Width, spriteBatch.GraphicsDevice.Viewport.Height), SpriteEffects.None, 1f);
                foreach (Container container in containers)
                    if (currentState != AkimboAce.GameState.LevelEditor)
                        container.Draw(spriteBatch);
                foreach (TextBox textBox in textBoxes)
                    if (currentState != AkimboAce.GameState.LevelEditor)
                        textBox.Draw(spriteBatch);
                foreach (Button button in buttons)
                {
                    int frameWidth = button.textureReference.Width;
                    int frameHeight = (int)button.buttonRect.Height;
                    float part = 0;
                    if (button.IsClicked) part = 2;
                    else if (button.IsHovered) part = 1;
                    Rectangle sourceRect = new Rectangle(
                        x: 0,
                        y: (int)(part * frameHeight),
                        width: frameWidth,
                        height: frameHeight
                    );

                    spriteBatch.Draw(
                        texture: button.textureReference,
                        position: button.buttonRect.Location,
                        sourceRectangle: sourceRect,
                        color: Color.White*button.Alpha,
                        rotation: 0f,
                        origin: Vector2.Zero,
                        scale: button.buttonScale,
                        effects: SpriteEffects.None,
                        layerDepth: 0f
                    );
                }

                switch (currentState)
                {
                    case AkimboAce.GameState.MainMenu:
                        spriteBatch.Draw(
                            Textures["TitleLogo"],
                            TexturesRect["TitleLogo"].Location,
                            null,
                            Color.White,
                            0.0f,
                            TexturesRect["TitleLogo"].Location,
                            0.25f,
                            SpriteEffects.None,
                            0.0f);
                        spriteBatch.DrawString(Fonts["SubScript"],
                            "VERSION (IN DEVELOPMENT)     |     DEVELOPED BY F.A.R.T.",
                            new Vector2(145, 270),
                            Color.White * (float)animation[0]);
                        break;

                    case AkimboAce.GameState.LevelSelect:
                        DrawOutlinedText(spriteBatch, Fonts["RussoOne-Body"], "[        SELECT A LEVEL :        ]", new Vector2(170, 90), new Color(0.139f, 0.273f, 0.7f), Color.Black,(float)animation[0]);
                        if ((LevelData[(string)animation[1]] as Dictionary<string, object>).Count != 0)
                        {
                            Dictionary<string, object> _levelContent = (LevelData[(string)animation[1]] as Dictionary<string, object>)[(string)animation[2]] as Dictionary<string, object>;
                            if (!animation[1].Equals("Custom"))
                                DrawOutlinedText(spriteBatch, Fonts["RussoOne-Body"], (string)animation[2], new Vector2(650, 140), Color.Gray, Color.Black, (float)animation[0]);
                            else
                                DrawOutlinedText(spriteBatch, Fonts["RussoOne-Body"], "USER SAVED", new Vector2(650, 140), Color.Gray, Color.Black, (float)animation[0]);
                            if ((int)(double)_levelContent["Personal Best"] != 0)
                                DrawOutlinedText(spriteBatch, Fonts["RussoOne-16"], "Personal Best: "+$"{(int)(double)_levelContent["Personal Best"] / 60:00}:{(int)(double)_levelContent["Personal Best"] % 60:00.00}", new Vector2(651, 575), Color.Lime, Color.Green, (float)animation[0]);
                            spriteBatch.DrawString(Fonts["RussoOne-10"], (string)_levelContent["Details"], new Vector2(650, 185), Color.White * 0.5f * (float)animation[0]);
                            DrawOutlinedText(spriteBatch, Fonts["RussoOne-16"], (string)_levelContent["Title"], new Vector2(650, 157), Color.White, Color.Black, (float)animation[0]);
                            spriteBatch.Draw(
                                texture: Textures["LevelComplete_" + (bool)_levelContent["Completed?"]],
                                position: new Vector2(990, 135),
                                sourceRectangle: null,
                                color: Color.White * (float)animation[0],
                                rotation: 0f,
                                origin: Vector2.Zero,
                                scale: 0.375f,
                                effects: SpriteEffects.None,
                                layerDepth: 0f
                            );
                        }
                        else
                        {
                            if ((string)animation[1] == "Custom")
                            {
                                spriteBatch.Draw(
                                texture: Textures["NoCustom"],
                                position: containers[1].ContainerRectangle.Location+new Vector2(70,180),
                                sourceRectangle: null,
                                color: Color.White * (float)animation[0],
                                rotation: 0f,
                                origin: Vector2.Zero,
                                scale: 0.25f,
                                effects: SpriteEffects.None,
                                layerDepth: 0f
                            );
                            }
                        }
                        break;
                    
                    case AkimboAce.GameState.Game:
                        float timeElapsed = (float)AkimboAce.Game.TimeElapsedInLevel;
                        float timeLimit = (float)AkimboAce.Game.TimeLimitForCurrentLevel;
                        float remainingTime = MathF.Max(0, timeLimit - timeElapsed);
                        if ((float)animation[5] > 0f && AkimboAce.Game.LevelNumber != null)
                        {
                            spriteBatch.Draw(pixel, new Vector2(0, 0), null, Color.Black * 0.5f * (float)animation[0], 0, Vector2.Zero, new Vector2(spriteBatch.GraphicsDevice.Viewport.Width, spriteBatch.GraphicsDevice.Viewport.Height), SpriteEffects.None, 1f);
                            spriteBatch.Draw(Textures["HUD_Kills"], (Vector2)animation[6] + new Vector2(0, 48), null, Color.White * (float)animation[0], 0, Vector2.Zero, 0.075f, SpriteEffects.None, 1f);
                            DrawOutlinedText(spriteBatch, Fonts["RussoOne-10"], "YOU MUST KILL "+ AkimboAce.Game.TotalEnemies+"!", (Vector2)animation[6] + new Vector2(30, 52), Color.Red, Color.Black, (float)animation[0]);
                            DrawOutlinedText(spriteBatch, Fonts["RussoOne-32"], $"{(int)remainingTime / 60:00}:{remainingTime % 60:00.00}", (Vector2)animation[6], new Color(1f, ((float)animation[5]*4) % 1f, ((float)animation[5]*4) % 1f), Color.Black, (float)animation[0]);
                            DrawOutlinedText(spriteBatch, Fonts["RussoOne-10"], "|\n|\n|\n|", new Vector2(650, 298), Color.White, Color.Black, (float)animation[0]);
                            DrawOutlinedText(spriteBatch, Fonts["RussoOne-16"], AkimboAce.Game.LevelNumber, new Vector2(670, 305), Color.LightGray, Color.Black, (float)animation[0]);
                            DrawOutlinedText(spriteBatch, Fonts["RussoOne-24"], AkimboAce.Game.LevelTitle, new Vector2(670, 325), Color.White, Color.Black, (float)animation[0]);

                        }
                        else
                        {
                            spriteBatch.Draw(Textures["HUD_Kills"], (Vector2)animation[6] + new Vector2(0, 40), null, Color.White * (float)animation[0], 0, Vector2.Zero, 0.075f, SpriteEffects.None, 1f);
                            DrawOutlinedText(spriteBatch, Fonts["RussoOne-16"], (AkimboAce.Game.TotalEnemies - AkimboAce.Game.CurrentEnemyCount).ToString() + "/" + AkimboAce.Game.TotalEnemies, (Vector2)animation[6] + new Vector2(30, 40), Color.Red, Color.Black, (float)animation[0]);
                            if (remainingTime > 10f)
                                DrawOutlinedText(spriteBatch, Fonts["RussoOne-24"], $"{(int)remainingTime / 60:00}:{remainingTime % 60:00.00}", (Vector2)animation[6], Color.White, Color.Black, (float)animation[0]);
                            else
                                DrawOutlinedText(spriteBatch, Fonts["RussoOne-24"], $"{(int)remainingTime / 60:00}:{remainingTime % 60:00.00}", (Vector2)animation[6], new Color(1f, (remainingTime) % 1f, (remainingTime) % 1f), Color.Black, (float)animation[0]);
                        }
                        if (AkimboAce.Game.GameStatus.Contains("Game Over"))
                        {
                            DrawOutlinedText(spriteBatch, Fonts["RussoOne-24"], $"{(int)remainingTime / 60:00}:{remainingTime % 60:00.00}", (Vector2)animation[6], Color.Red, Color.Black, (float)animation[0]);
                            DrawOutlinedText(spriteBatch, Fonts["RussoOne-32"], "GAME OVER", new Vector2(510, 245), Color.White, Color.Black, (float)animation[7]);
                            DrawOutlinedText(spriteBatch, Fonts["RussoOne-Body"], AkimboAce.Game.GameStatus.Replace("Game Over:", "").ToUpper(), new Vector2(505, 290), Color.Red, Color.Black, (float)animation[7]);
                        }
                        else if(AkimboAce.Game.GameStatus.Contains("WIN"))
                        {
                            DrawOutlinedText(spriteBatch, Fonts["RussoOne-24"], $"{(int)remainingTime / 60:00}:{remainingTime % 60:00.00}", (Vector2)animation[6], Color.Lime, Color.Black, (float)animation[0]);
                            DrawOutlinedText(spriteBatch, Fonts["RussoOne-32"], "LEVEL CLEARED", new Vector2(480, 185), Color.White, Color.Black, (float)animation[7]);
                            DrawOutlinedText(spriteBatch, Fonts["RussoOne-Body"], "YOU COMPLETED THE LEVEL!", new Vector2(480, 230), Color.Lime, Color.Black, (float)animation[7]);
                        }
                        else if (AkimboAce.Game.IsPaused)
                        {
                            DrawOutlinedText(spriteBatch, Fonts["RussoOne-32"], "GAME PAUSED", new Vector2(490, 185), Color.White, Color.Black, 1f);
                        }
                        if (switching != 0)
                        {
                            AkimboAce.Game.IsPaused = true;
                            spriteBatch.Draw(pixel, new Vector2(0, 0), null, Color.Black * (1f - (float)animation[0]), 0, Vector2.Zero, new Vector2(spriteBatch.GraphicsDevice.Viewport.Width, spriteBatch.GraphicsDevice.Viewport.Height), SpriteEffects.None, 1f);
                        }
                        spriteBatch.Draw(Textures["HUD_Center"], GetVirtualMousePosition(), null, Color.White * (float)animation[0], AkimboAce.Game.PlayerRotation, new Vector2(Textures["HUD_Center"].Width / 2, Textures["HUD_Center"].Height / 2), Vector2.One * 0.2f, SpriteEffects.None, 1f);
                        break;
                    
                    case AkimboAce.GameState.LevelEditor:
                        DrawOutlinedText(spriteBatch, Fonts["SubScript"], "TIPS:\n------------\n- Select any object and set it on the map using left mouse button.\n- Press Q and E to rotate.\n- MAKE SURE TO SAVE WHEN YOU'RE DONE!", new Vector2(580, 40), Color.Gray, Color.Black, 1);
                        drawLevelEditorMap(spriteBatch);
                        foreach (object[] item in levelEditorObject)
                            spriteBatch.Draw((Texture2D)item[0], mapHome + ((Vector2)item[1] * (mapTileSize * (float)item[3])), null, Color.White, (float)item[2], new Vector2(((Texture2D)item[0]).Width, ((Texture2D)item[0]).Height) / 2, Vector2.One * (mapTileSize * (float)item[3]), SpriteEffects.None, 1.0f);
                        
                        if (containers[2].Alpha < 0.1f && switching == 0)
                        {
                            if (activeTileType == "object")
                                if ((bool)activeObject[2])
                                    spriteBatch.Draw(activeTile, (Vector2)activeObject[0], null, Color.White * 0.8f, (float)activeObject[1], new Vector2(activeTile.Width, activeTile.Height) / 2, Vector2.One * (mapTileSize * (float)activeObject[3]), SpriteEffects.None, 1.0f);
                                else
                                    spriteBatch.Draw(activeTile, (Vector2)activeObject[0], null, Color.Red * 0.8f, (float)activeObject[1], new Vector2(activeTile.Width, activeTile.Height) / 2, Vector2.One * (mapTileSize * (float)activeObject[3]), SpriteEffects.None, 1.0f);
                            else
                            {
                                float deltaX = GetVirtualMousePosition().X - mapHome.X;
                                float deltaY = GetVirtualMousePosition().Y - mapHome.Y;
                                if ((int)deltaX / mapTileSize < mapTiles.GetLength(0) && (int)deltaY / mapTileSize < mapTiles.GetLength(1)
                                    && GetVirtualMousePosition().X > 430 && deltaX >= 0 && deltaY >= 0)
                                {
                                    spriteBatch.Draw(activeTile, mapHome + new Vector2((int)deltaX / mapTileSize * mapTileSize, (int)deltaY / mapTileSize * mapTileSize)+ new Vector2(activeTile.Width, activeTile.Height) * (mapTileSize / 4000f), null, Color.LightGray * 0.8f, wallRotate, new Vector2(activeTile.Width, activeTile.Height) / 2, Vector2.One * (mapTileSize / 2000f), SpriteEffects.None, 1.0f);
                                }
                                else
                                {
                                    spriteBatch.Draw(activeTile, new Vector2(GetVirtualMousePosition().X, GetVirtualMousePosition().Y), null, Color.Red * 0.8f, wallRotate, new Vector2(activeTile.Width, activeTile.Height) / 2, Vector2.One * (mapTileSize / 2000f), SpriteEffects.None, 1.0f);
                                }
                            }
                        }
                        int frameWidth = buttons[0].textureReference.Width;
                        int frameHeight = (int)buttons[0].buttonRect.Height;
                        float part = 0;
                        if (buttons[0].IsClicked) part = 2;
                        else if (buttons[0].IsHovered) part = 1;
                        Rectangle sourceRect = new Rectangle(
                            x: 0,
                            y: (int)(part * frameHeight),
                            width: frameWidth,
                            height: frameHeight
                        );

                        spriteBatch.Draw(
                            texture: buttons[0].textureReference,
                            position: buttons[0].buttonRect.Location,
                            sourceRectangle: sourceRect,
                            color: Color.White * buttons[0].Alpha,
                            rotation: 0f,
                            origin: Vector2.Zero,
                            scale: buttons[0].buttonScale,
                            effects: SpriteEffects.None,
                            layerDepth: 0f
                        );
                        spriteBatch.Draw(Textures["CurrentTile"], new Vector2(327, 565), null, Color.White, 0f, Vector2.One, 0.25f, SpriteEffects.None, 1.0f);
                        if (buttons[0].Action != null)
                        {
                            float scale;
                            if (((Texture2D)buttons[0].Action).Height>= ((Texture2D)buttons[0].Action).Width)
                                scale = 50f / ((Texture2D)buttons[0].Action).Height;
                            else
                                scale = 50f / ((Texture2D)buttons[0].Action).Width;
                            Vector2 scaleVector = new Vector2(scale, scale);
                            spriteBatch.Draw((Texture2D)buttons[0].Action, new Vector2(237, 605), null, Color.White, 0f, new Vector2(((Texture2D)buttons[0].Action).Width/2, ((Texture2D)buttons[0].Action).Height/2),scaleVector, SpriteEffects.None, 1.0f);
                        }
                        if(activeTile != null)
                        {
                            float scale;
                            if (activeTile.Height >= activeTile.Width)
                                scale = 50f / activeTile.Height;
                            else
                                scale = 50f / activeTile.Width;
                            Vector2 scaleVector = new Vector2(scale, scale);
                            spriteBatch.Draw(activeTile, new Vector2(414, 605), null, Color.White, 0f, new Vector2(activeTile.Width / 2, activeTile.Height / 2), scaleVector, SpriteEffects.None, 1.0f);
                        }
                        containers[0].Draw(spriteBatch);
                        containers[2].Draw(spriteBatch);
                        containers[3].Draw(spriteBatch);
                        spriteBatch.DrawString(Fonts["SubScript"], pageError, new Vector2(520, 680), Color.Red * containers[2].Alpha);
                        spriteBatch.Draw(pixel, new Vector2(containers[1].ContainerRectangle.X+containers[1].ContainerRectangle.Width, 0), null, Color.Black* containers[1].Alpha, 0, Vector2.Zero, new Vector2(5, spriteBatch.GraphicsDevice.Viewport.Height), SpriteEffects.None, 1f);
                        frameWidth = buttons[1].textureReference.Width;
                        frameHeight = (int)buttons[1].buttonRect.Height;
                        part = 0;
                        if (buttons[1].IsClicked) part = 2;
                        else if (buttons[1].IsHovered) part = 1;
                        sourceRect = new Rectangle(
                            x: 0,
                            y: (int)(part * frameHeight),
                            width: frameWidth,
                            height: frameHeight
                        );

                        spriteBatch.Draw(
                            texture: buttons[1].textureReference,
                            position: buttons[1].buttonRect.Location,
                            sourceRectangle: sourceRect,
                            color: Color.White * buttons[1].Alpha,
                            rotation: 0f,
                            origin: Vector2.Zero,
                            scale: buttons[1].buttonScale,
                            effects: SpriteEffects.None,
                            layerDepth: 0f
                        );
                        containers[1].Draw(spriteBatch);
                        foreach (TextBox textBox in textBoxes)
                            textBox.Draw(spriteBatch);
                        break;
                }
            }
        }

        /// <summary>
        /// Draws all of the map for the level editor
        /// </summary>
        /// <param name="spriteBatch">spritebatch used to draw the map</param>
        private void drawLevelEditorMap(SpriteBatch spriteBatch) {

            for (int i = 0; i < mapTiles.GetLength(0); i++) {

                for (int j = 0; j < mapTiles.GetLength(1); j++) {

                    spriteBatch.Draw(mapTiles[i, j].FloorTexture, 
                        new Rectangle((int)mapHome.X + i * mapTileSize, (int)mapHome.Y + j * mapTileSize, mapTileSize, mapTileSize),
                        Color.White);
                    if (mapTiles[i, j].WallTexture != null && mapTiles[i, j].WallTexture != Textures["Blank Square"])
                    {
                        var texture = mapTiles[i, j].WallTexture;

                        spriteBatch.Draw(
                            texture,
                            new Rectangle(
                                (int)mapHome.X + (i * mapTileSize) + (mapTileSize/2),
                                (int)mapHome.Y + (j * mapTileSize) + (mapTileSize / 2),
                                mapTileSize,
                                mapTileSize),
                            null,
                            Color.White, 
                            mapTiles[i, j].Rotate,
                            new Vector2(texture.Width / 2f, texture.Height / 2f),
                            SpriteEffects.None,
                            1f);
                    }
                }
            }
        }

        /// <summary>
        /// Populates a container with a labeled grid of texture buttons filtered by a key suffix.
        /// Each button is overlaid with a scaled preview of its corresponding texture.
        /// </summary>
        /// <param name="origin">Top-left position of the section label within the container.</param
        /// <param name="scale">The scale of the button's image.</param>
        /// <param name="label">Header text displayed above the button grid.</param>
        /// <param name="buttonName">Name assigned to each created button.</param>
        /// <param name="keySuffixes">One or more case-insensitive suffixes used to filter <c>Textures</c> by key.</param>
        private void PopulateEditorSection(Vector2 origin, float scale, string label, string buttonName, params string[] keySuffixes)
        {
            containers[0].AddText(origin, Fonts["RussoOne-Body"], Color.Gray, Color.Black, label);

            int counter = -1;
            foreach (var texture in Textures.Where(k => keySuffixes.Any(s => k.Key.EndsWith(s, StringComparison.OrdinalIgnoreCase))))
            {
                counter++;
                Vector2 buttonPos = new Vector2(origin.X + (counter % 5) * 60,origin.Y + 25 + (counter / 5) * 60);
                Vector2 imagePos = buttonPos + (new Vector2(Textures["LevelEditorButton"].Width, Textures["LevelEditorButton"].Height) * 0.25f / 2f) - (new Vector2(texture.Value.Width, texture.Value.Height) * scale / 2f)-new Vector2(0,57.5f);
                Button _button = new Button(buttonName, Textures["LevelEditorButton"], buttonPos, 0.25f, ButtonAction.editorItemSelect);
                _button.helperVariable = texture.Value;
                containers[0].AddButton(_button);
                containers[0].AddImage(imagePos, scale, texture.Value);
            }
        }
    }
}
