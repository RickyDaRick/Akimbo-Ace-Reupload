using Akimbo_Ace.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection.Metadata;
using static Akimbo_Ace.AkimboAce;
using static Akimbo_Ace.ExtendedUtil;

namespace Akimbo_Ace.GameState
{
    public class GameManager
    {
        private Dictionary<string, Texture2D> Textures = new Dictionary<string, Texture2D>();
        //private Dictionary<string, RectangleF> TexturesRect = new Dictionary<string, RectangleF>();
        private Dictionary<string, SpriteFont> Fonts = new Dictionary<string, SpriteFont>();
        private List<GameObject> gameObjects;
        private Queue<GameObject> createQueue;
        private Queue<int> destructQueue;
        private Player player;
        private static GameManager _instance;
        private List<StaticObject> staticObjects;
        private List<Enemy> enemies;
        private List<Hostage> hostages;
        private float introTime = 1.5f;
        // Level fields
        private string level;
        private string levelTitle;
        private double levelTime;
        private double levelTimeLimit;
        const bool DrawCollisionBoxes = false;
        /// <summary>
        /// The current float world position that the camera will follow.
        /// </summary>
        public Vector2 CurrentRecorder
        {
            get
            {
                if (player == null) return new Vector2(0, 0);
                if (gameObjects.Count == 0) return new Vector2(0, 0);
                if (player.Alive || _slowMo != 1.01f) return player.Position / AkimboAce._zoom;
                else return gameObjects[FindObject(player.HashOfKiller)].Position / AkimboAce._zoom;
            }
        }
        public float PlayerSpeedDelta { get => player.Speed; }
        public float PlayerGunAngle { get => player.GunAngle; }
        public float PlayerRotation { get => player.Rotation; }
        public Vector2 PlayerPosition { get => player.Position; }
        public Vector2 PlayerLeftGunTip { get => player.LeftGunTip; }
        public Vector2 PlayerRightGunTip { get => player.RightGunTip; }
        public bool MovementTagged { get => introTime > 0; }

        /// <summary>
        /// The identifier of the level (to grab data from the JSON file).
        /// </summary>
        public string LevelIdentifier { get; set; }

        /// <summary>
        /// Returns the current amount of enemies.
        /// </summary>
        public int CurrentEnemyCount { get; set; }
        
        /// <summary>
        /// Returns the total amount of enemies set at the level.
        /// </summary>
        public int TotalEnemies { get; private set; }

        /// <summary>
        /// The pause status of the game.
        /// </summary>
        public bool IsPaused { get; set; }

        /// <summary>
        /// Returns the time limit for the level
        /// </summary>
        public double TimeLimitForCurrentLevel { get => levelTimeLimit; }

        /// <summary>
        /// Returns the level count of the level (e.g. "Level 1").
        /// </summary>
        public string LevelNumber { get => level; }

        /// <summary>
        /// Returns the title name of the level.
        /// </summary>
        public string LevelTitle { get => levelTitle; }

        /// <summary>
        /// Returns the total time elapsed in the current level
        /// </summary>
        public double TimeElapsedInLevel { get => levelTime; }

        /// <summary>
        /// Returns the status of the game (e.g. "Game Over: Ran out of time").
        /// </summary>
        public string GameStatus { get; set; }

        /// <summary>
        /// Constructor for a singleton of GameManager.
        /// </summary>
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new GameManager();
                }
                return _instance;
            }
        }
        /// <summary>
        /// Loads required fonts and textures into the content collections using the specified content manager.
        /// </summary>
        /// <remarks>This method must be called before attempting to access the loaded fonts or textures.</remarks>
        /// <param name="Content">The content manager used to load font and texture assets.</param>
        public void LoadContent(Microsoft.Xna.Framework.Content.ContentManager Content)
        {
            Fonts.Add("SubScript", Content.Load<SpriteFont>("UI/Fonts/SubScript"));
            Textures.Add("PlayerTorso", Content.Load<Texture2D>("Game/PlayerTorso"));
            Textures.Add("PlayerLeftArm", Content.Load<Texture2D>("Game/ArmLeft"));
            Textures.Add("PlayerRightArm", Content.Load<Texture2D>("Game/ArmRight"));
            Textures.Add("Tile", Content.Load<Texture2D>("Game/tile"));
            Textures.Add("Pillar", Content.Load<Texture2D>("Game/pillar"));
            Textures.Add("Box", Content.Load<Texture2D>("Game/box"));
            Textures.Add("Bullet", Content.Load<Texture2D>("Game/bullet"));
            Textures.Add("MuzzleFlash", Content.Load<Texture2D>("Game/MuzzleFlash"));
            Textures.Add("BulletCasing", Content.Load<Texture2D>("Game/BulletCasing"));
            Textures.Add("Blood", Content.Load<Texture2D>("Game/Blood-1"));
            Textures.Add("EnemyTorsoBank", Content.Load<Texture2D>("Game/NPC Assets/Enemy/EnemyHead_Bank"));
            Textures.Add("EnemyArmSmg1", Content.Load<Texture2D>("Game/NPC Assets/Enemy/EnemySMG1_Bank"));
            Textures.Add("EnemyArmSmg2", Content.Load<Texture2D>("Game/NPC Assets/Enemy/EnemySMG2_Bank"));
            Textures.Add("EnemyArmSmg3", Content.Load<Texture2D>("Game/NPC Assets/Enemy/EnemySMG3_Bank"));
            Textures.Add("EnemyArmShotgun", Content.Load<Texture2D>("Game/NPC Assets/Enemy/EnemyShotgun_Bank"));
            Textures.Add("Skull", Content.Load<Texture2D>("Game/skull"));
            Textures.Add("Hostage", Content.Load<Texture2D>("Game/NPC Assets/Hostage/Hostage_Bank"));
            Textures.Add("HUD_Head", Content.Load<Texture2D>("UI/HUD/Head"));
            Textures.Add("Exclaim", Content.Load<Texture2D>("Game/exclaim"));
            Textures.Add("Question", Content.Load<Texture2D>("Game/question"));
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
        /// Initializes the game state by creating and adding all game objects required at the start of the game.
        /// </summary>
        /// <remarks>Call this method to reset or set up the game to its initial state. This method clears
        /// any existing game objects and adds the default player and other necessary objects. Typically used at the
        /// beginning of a new game or when restarting.</remarks>
        public void GameSet()
        {
            player = null;
            GameStatus = "none";
            gameObjects = new List<GameObject>();
            createQueue = new Queue<GameObject>();
            staticObjects = new List<StaticObject>();
            enemies = new List<Enemy>();
            hostages = new List<Hostage>();
            destructQueue = new Queue<int>();
            //ADD ALL GAME OBJECTS OVER HERE
            if (currentState == AkimboAce.GameState.Game)
            {
                foreach (GameObject obj in gameObjects) obj.Update();
                string map = LevelIdentifier.Split("|")[0];
                int level = int.Parse(LevelIdentifier.Replace(map + "|Level ", ""));
                introTime = 1.5f;
                Dictionary<string, object> _levelContent = (LevelData[map] as Dictionary<string, object>)[
                    $"Level {level}"] as Dictionary<string, object>;
                levelTimeLimit = (double)_levelContent["Time Limit"];
                levelTime = 0.0;
                if (map == "Custom")
                    this.level = "Custom";
                else
                    this.level = $"Level {level}"; 
                levelTitle = (string)_levelContent["Title"];
                LevelData = ReadLevelData();

                //              --------------------WALLS AND OBJECT CREATOR--------------------              //
                Dictionary<string, object> _levelData = ((LevelData[map] as Dictionary<string, object>)[$"Level {level}"] as Dictionary<string, object>);
                Dictionary<string, object> _mapData = _levelData["_data"] as Dictionary<string, object>;
                List<object> mapTileList = _mapData["_MapTiles"] as List<object>;
                List<object> objects = _mapData["_Objects"] as List<object>;
                float globalScale = 3;
                for (int i = 0; i < mapTileList.Count; i++)
                {
                    List<object> mp = mapTileList[i] as List<object>;
                    if (mp[0] != null && !((string)mp[0]).Contains("Blank Square"))
                    {
                        gameObjects.Add(new Floor(Textures[(string)mp[0]], new RectangleF(globalScale * 10 * new Vector2((float)(double)(mp[2] as List<object>)[0], (float)(double)(mp[2] as List<object>)[1]), new Vector2(globalScale / 19, globalScale / 19)), 0.0f));
                    }
                    if (mp[1] != null && !((string)mp[1]).Contains("Blank Square"))
                    {
                        string texture = (string)mp[1];
                        if (texture.Contains("Corner"))
                            gameObjects.Add(new StaticObject(CollisionShape.QuadOutFour, 1.0f, new Vector2(globalScale / 19, globalScale / 19), Textures[texture], globalScale * 10 * new Vector2((float)(double)(mp[2] as List<object>)[0], (float)(double)(mp[2] as List<object>)[1]), (float)(double)mp[3], Vector2.One));
                        else if(texture.Contains("EndBottom"))
                            gameObjects.Add(new StaticObject(CollisionShape.QuadTwo, 1.0f, new Vector2(globalScale / 19, globalScale / 19), Textures[texture], globalScale * 10 * new Vector2((float)(double)(mp[2] as List<object>)[0], (float)(double)(mp[2] as List<object>)[1]), (float)(double)mp[3], Vector2.One));
                        else if(texture.Contains("EndTop"))
                            gameObjects.Add(new StaticObject(CollisionShape.QuadThree, 1.0f, new Vector2(globalScale / 19, globalScale / 19), Textures[texture], globalScale * 10 * new Vector2((float)(double)(mp[2] as List<object>)[0], (float)(double)(mp[2] as List<object>)[1]), (float)(double)mp[3], Vector2.One));
                        else if (texture.Contains("Wall"))
                            gameObjects.Add(new StaticObject(CollisionShape.Rectangle, 1.0f, new Vector2(globalScale / 19, globalScale / 19), Textures[texture], globalScale * 10 * new Vector2((float)(double)(mp[2] as List<object>)[0], (float)(double)(mp[2] as List<object>)[1]), (float)(double)mp[3], new Vector2(2.0f, 1.0f), 0.0f, true));
                    }
                }
                for (int i = 0; i < objects.Count; i++)//FOR EVERY OBJECT (INCLUDING ENEMY, HOSTAGES, AND PLAYER
                {
                    string texture = (string)(objects[i] as List<object>)[0];
                    Vector2 position = new Vector2(-globalScale, -globalScale) +new Vector2((float)(double)((objects[i] as List<object>)[1] as List<object>)[0], (float)(double)((objects[i] as List<object>)[1] as List<object>)[1]) * 10f;
                    float rotation = (float)(double)(objects[i] as List<object>)[2];
                    Vector2 scale = new Vector2((float)(double)(objects[i] as List<object>)[3], (float)(double)(objects[i] as List<object>)[3]);
                    if(texture.Contains("Player"))
                        AddPlayer(position * 10f * globalScale, rotation+MathF.PI);
                    else if(texture.Contains("Enemy"))
                        gameObjects.Add(new Enemy(Textures, position * 10f * globalScale, rotation, 0.5f));
                    else if(texture.Contains("Hostage"))
                        gameObjects.Add(new Hostage(Textures, position * 10f * globalScale, rotation, 0.4875f));
                    else if(texture.Contains("SlidingDoor"))
                        gameObjects.Add(new Door(true, new Vector2(0.375f, 0.375f) * scale, Textures[texture], position * 10 * globalScale, rotation, 0.6f));
                    else if(texture.Contains("Door"))
                        gameObjects.Add(new Door(false, new Vector2(0.375f, 0.375f) * scale, Textures[texture], position * 10 * globalScale, rotation, 0.6f));
                    else if(texture.Contains("Plant"))
                        gameObjects.Add(new StaticObject(CollisionShape.Circle, false, 0.2f, new Vector2(0.375f, 0.375f) * scale * globalScale * 175f, Textures[texture], position * 10 * globalScale, rotation, new Vector2(3.25f, 1.0f), 0.435f));
                    else if(texture.Contains("Table"))
                        gameObjects.Add(new StaticObject(CollisionShape.Rectangle, false, 0.95f, new Vector2(0.75f, 0.75f) * scale * globalScale * 150f, Textures[texture], position * 10 * globalScale, rotation, Vector2.One));
                    else if (texture.Contains("Chair"))
                        gameObjects.Add(new StaticObject(CollisionShape.Rectangle, false, 0.1f, new Vector2(0.75f, 0.75f) * scale * globalScale * 150f, Textures[texture], position * 10 * globalScale, rotation, new Vector2(1.2f, 1.2f), 0.44f));
                }
                levelTime = 0.0;
            }
            GetAllStaticObjects();
            GetAllEnemies();
            GetAllHostages();
            CurrentEnemyCount = enemies.Count;
        }

        /// <summary>
        /// Updates all game objects managed by this instance.
        /// </summary>
        public void Update()
        {
            if (introTime > 0) introTime -= AkimboAce._delta;
            if (!IsPaused)
            {
                BuildQueued();
                CheckBulletCollisions();
                SetEnemyDetection();
                if (currentState == AkimboAce.GameState.Game)
                {
                    foreach (GameObject obj in gameObjects) obj.Update();
                    UpdateLevelTimer();
                }
                CheckStaticCollisions();
                DestroyQueued();
                if(CurrentEnemyCount < 0)
                {
                    _slowMo = 0.15f;
                }
            }
        }
        /// <summary>
        /// Draws all game objects in the collection using the specified sprite batch.
        /// </summary>
        /// <param name="spriteBatch">The SpriteBatch instance used to render the game objects. Cannot be null.</param>
        public void Draw(SpriteBatch spriteBatch)
        {
            if (AkimboAce.currentState == AkimboAce.GameState.Game)
            {
                foreach (GameObject obj in gameObjects)
                {
                    obj.Draw(spriteBatch);
                    if (DrawCollisionBoxes)
                    {
                        if (obj is Player p)
                        {
                            DebugDraw.DrawCircle(spriteBatch, AkimboAce.pixel, p.GetTorsoShape(), Color.Red);
                            DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, p.GetRightArmShape(), Color.Red);
                            DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, p.GetLeftArmShape(), Color.Red);
                        }
                        else if (obj is StaticObject s)
                        {
                            if (s.CollisionType == CollisionShape.Rectangle)
                            {
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetRectangle(), Color.Lime);
                            }
                            else if (s.CollisionType == CollisionShape.Circle)
                            {
                                DebugDraw.DrawCircle(spriteBatch, AkimboAce.pixel, s.GetCircle(), Color.Blue);
                            }
                            else if (s.CollisionType == CollisionShape.QuadOne)
                            {
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadOne(), Color.Blue);
                            }
                            else if (s.CollisionType == CollisionShape.QuadTwo)
                            {
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadTwo(), Color.Blue);
                            }
                            else if (s.CollisionType == CollisionShape.QuadThree)
                            {
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadThree(), Color.Blue);
                            }
                            else if (s.CollisionType == CollisionShape.QuadFour)
                            {
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadFour(), Color.Blue);
                            }
                            else if (s.CollisionType == CollisionShape.QuadOutOne)
                            {
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadTwo(), Color.Blue);
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadThree(), Color.Blue);
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadFour(), Color.Blue);
                            }
                            else if (s.CollisionType == CollisionShape.QuadOutTwo)
                            {
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadOne(), Color.Blue);
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadThree(), Color.Blue);
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadFour(), Color.Blue);
                            }
                            else if (s.CollisionType == CollisionShape.QuadOutThree)
                            {
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadTwo(), Color.Blue);
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadOne(), Color.Blue);
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadFour(), Color.Blue);
                            }
                            else if (s.CollisionType == CollisionShape.QuadOutFour)
                            {
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadTwo(), Color.Blue);
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadThree(), Color.Blue);
                                DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, s.GetQuadOne(), Color.Blue);
                            }
                        }
                        else if (obj is Bullet b)
                        {
                            DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, b.GetRectangle(), Color.Yellow);
                        }
                        else if (obj is Enemy e)
                        {
                            if (e.Health <= 0) continue;
                            if(e.TopDetected) DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, e.GetTopDetection(), Color.OrangeRed);
                            else DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, e.GetTopDetection(), Color.Bisque);
                            if (e.BottomDetected) DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, e.GetBottomDetection(), Color.OrangeRed);
                            else DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, e.GetBottomDetection(), Color.Bisque);
                            if (e.LeftDetected) DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, e.GetLeftDetection(), Color.OrangeRed);
                            else DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, e.GetLeftDetection(), Color.Bisque);
                            if (e.RightDetected) DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, e.GetRightDetection(), Color.OrangeRed);
                            else DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, e.GetRightDetection(), Color.Bisque);
                            if (e.PlayerDetected) DebugDraw.DrawRectangle(spriteBatch, AkimboAce.pixel, e.GetPlayerDetection(), Color.Red);
                            else DebugDraw.DrawRectangle (spriteBatch, AkimboAce.pixel, e.GetPlayerDetection(), Color.CornflowerBlue);
                            DebugDraw.DrawCircle(spriteBatch, AkimboAce.pixel, e.GetTorsoShape(), Color.GreenYellow);
                            DebugDraw.DrawLine(spriteBatch, AkimboAce.pixel, e.Position, e.Position + new Vector2(MathF.Sin(e.Rotation - MathF.PI / 4), -MathF.Cos(e.Rotation - MathF.PI / 4)) * e.PlayerDetectDistance, Color.Aqua, 2);
                            DebugDraw.DrawLine(spriteBatch, AkimboAce.pixel, e.Position, e.Position + new Vector2(MathF.Sin(e.Rotation + MathF.PI / 4), -MathF.Cos(e.Rotation + MathF.PI / 4)) * e.PlayerDetectDistance, Color.Aqua, 2);
                        }
                        else if (obj is Hostage h)
                        {
                            DebugDraw.DrawCircle(spriteBatch, AkimboAce.pixel, h.GetCircle(), Color.GreenYellow);
                        }
                    }
                }
            }
        }
        private void BuildQueued()
        {
            while (createQueue.Count > 0)
                gameObjects.Add(createQueue.Dequeue());
        }
        private void DestroyQueued()
        {
            if (destructQueue.Count > 0)
            {
                List<int> indices = new List<int>();
                while (destructQueue.Count > 0)
                    indices.Add(destructQueue.Dequeue());
                indices.Sort((a, b) => b.CompareTo(a));
                foreach (int index in indices)
                {
                    if (index >= 0 && index < gameObjects.Count)
                        gameObjects.RemoveAt(index);
                }
            }
        }
        public void Destroy(int ID) { destructQueue.Enqueue(ID); }
        public void CreateBullet(int ID, bool playerBullet, Vector2 position, float angle, bool isLeftGun)
        {
            createQueue.Enqueue(new Bullet(ID, playerBullet, Textures["Bullet"], position, angle, 0.494f));
            CreateParticle("flash", playerBullet, isLeftGun, position, angle);
            CreateParticle("casing", false, false, position, angle);
            if (playerBullet)
            {
                foreach (Enemy e in enemies)
                {
                    if (e.State != EnemyState.Fight && Vector2.Distance(e.Position, PlayerPosition) < 425)
                    {
                        e.PlayerLastSeen = position;
                        if (e.State != EnemyState.Search)
                        {
                            CreateParticle("question", false, false, e.Position, 0);
                            e.State = EnemyState.Search;
                            e.SetSearch();
                        }
                    }
                }
            }
        }
        public void CreateParticle(string name, bool isPlayerBullet, bool isLeftGun, Vector2 position, float rotation)
        {
            if (name == "exclaim") createQueue.Enqueue(new Particle(name, false, false, Textures["Exclaim"], position, 0, 0.9f));
            else if (name == "question") createQueue.Enqueue(new Particle("question", false, false, Textures["Question"], position, 0, 0.9f));
            else if (name == "flash") createQueue.Enqueue(new Particle("flash", isPlayerBullet, isLeftGun, Textures["MuzzleFlash"], position, rotation, 0.495f));
            else if (name == "casing") createQueue.Enqueue(new Particle("casing", false, false, Textures["BulletCasing"], position, rotation, 0.495f));
        }
        public int FindObject(int hex)
        {
            for(int i = 0; i < gameObjects.Count; i++)
            {
                if (gameObjects[i].GetHashCode().Equals(hex)) return i;
            }
            return -1;
        }
        private bool CollidingWithPlayer(StaticObject stat)
        {
            if (!player.Alive) return false;
            switch (stat.CollisionType)
            {
                case CollisionShape.Rectangle:
                    return stat.GetRectangle().Intersects(player.GetTorsoShape());
                case CollisionShape.Circle:
                    return stat.GetCircle().Intersects(player.GetTorsoShape());
            }
            return false;
        }
        private bool CollidingWithLeftArm(StaticObject stat)
        {
            switch (stat.CollisionType)
            {
                case CollisionShape.Rectangle:
                    return stat.GetRectangle().Intersects(player.GetLeftArmShape());
                case CollisionShape.Circle:
                    return player.GetLeftArmShape().Intersects(stat.GetCircle());
            }
            return false;
        }
        private bool CollidingWithRightArm(StaticObject stat)
        {
            if (!player.Alive) return false;
            switch (stat.CollisionType)
            {
                case CollisionShape.Rectangle:
                    return stat.GetRectangle().Intersects(player.GetRightArmShape());
                case CollisionShape.Circle:
                    return player.GetRightArmShape().Intersects(stat.GetCircle());
            }
            return false;
        }
        public Vector3 PlayerTorsoCollision()
        {
            if (!player.Alive) return Vector3.Zero;
            Vector3 result = Vector3.Zero;
            foreach (StaticObject stat in staticObjects)
            {
                Vector3 unit = Vector3.Zero;
                switch (stat.CollisionType)
                {
                    case CollisionShape.Rectangle: 
                        unit += RectangleF.Intersect(stat.GetRectangle(), player.GetTorsoShape()) * stat.CollisionRatio;
                        break;
                    case CollisionShape.QuadOne:
                        unit += RectangleF.Intersect(stat.GetQuadOne(), player.GetTorsoShape()) * stat.CollisionRatio;
                        break;
                    case CollisionShape.QuadTwo:
                        unit += RectangleF.Intersect(stat.GetQuadTwo(), player.GetTorsoShape()) * stat.CollisionRatio;
                        break;
                    case CollisionShape.QuadThree:
                        unit += RectangleF.Intersect(stat.GetQuadThree(), player.GetTorsoShape()) * stat.CollisionRatio;
                        break;
                    case CollisionShape.QuadFour:
                        unit += RectangleF.Intersect(stat.GetQuadFour(), player.GetTorsoShape()) * stat.CollisionRatio;
                        break;
                    case CollisionShape.QuadOutOne:
                        unit += RectangleF.Intersect(stat.GetQuadTwo(), player.GetTorsoShape()) * stat.CollisionRatio;
                        unit += RectangleF.Intersect(stat.GetQuadThree(), player.GetTorsoShape()) * stat.CollisionRatio;
                        unit += RectangleF.Intersect(stat.GetQuadFour(), player.GetTorsoShape()) * stat.CollisionRatio;
                        break;
                    case CollisionShape.QuadOutTwo:
                        unit += RectangleF.Intersect(stat.GetQuadOne(), player.GetTorsoShape()) * stat.CollisionRatio;
                        unit += RectangleF.Intersect(stat.GetQuadThree(), player.GetTorsoShape()) * stat.CollisionRatio;
                        unit += RectangleF.Intersect(stat.GetQuadFour(), player.GetTorsoShape()) * stat.CollisionRatio;
                        break;
                    case CollisionShape.QuadOutThree:
                        unit += RectangleF.Intersect(stat.GetQuadTwo(), player.GetTorsoShape()) * stat.CollisionRatio;
                        unit += RectangleF.Intersect(stat.GetQuadOne(), player.GetTorsoShape()) * stat.CollisionRatio;
                        unit += RectangleF.Intersect(stat.GetQuadFour(), player.GetTorsoShape()) * stat.CollisionRatio;
                        break;
                    case CollisionShape.QuadOutFour:
                        unit += RectangleF.Intersect(stat.GetQuadTwo(), player.GetTorsoShape()) * stat.CollisionRatio;
                        unit += RectangleF.Intersect(stat.GetQuadThree(), player.GetTorsoShape()) * stat.CollisionRatio;
                        unit += RectangleF.Intersect(stat.GetQuadOne(), player.GetTorsoShape()) * stat.CollisionRatio;
                        break;
                    case CollisionShape.Circle:
                        unit += CircleF.Intersect(stat.GetCircle(), player.GetTorsoShape()) * stat.CollisionRatio;
                        break;
                }
                if (unit != Vector3.Zero)
                {
                    if (stat.CollisionRatio >= 1.0f) result += unit;
                    else
                    {
                        Vector3 movePlayer = unit * 1.5f;
                        Vector3 moveStat = unit * (1 - stat.CollisionRatio);
                        result += movePlayer;
                        stat.CollisionForce(-moveStat);
                    }
                }
            }
            foreach (Enemy e in enemies)
            {
                if (e.Health <= 0.0f) continue;
                Vector3 unit = CircleF.Intersect(e.GetTorsoShape(), player.GetTorsoShape());
                if (unit != Vector3.Zero)
                {
                    e.PlayerDetected = true;
                    e.CollisionForce -= unit;
                    result += unit;
                }
            }
            foreach (Hostage h in hostages)
            {
                if (!h.Alive) continue;
                Vector3 unit = CircleF.Intersect(h.GetCircle(), player.GetTorsoShape());
                result += unit;
            }
            return result;
        }
        public void SetEnemyDetection()
        {
            foreach (Enemy e in enemies)
            {
                e.CollisionForce = Vector3.Zero;
                if (e.Health <= 0.0f) continue;
                RectangleF top = e.GetTopDetection();
                RectangleF bottom = e.GetBottomDetection();
                RectangleF left = e.GetLeftDetection();
                RectangleF right = e.GetRightDetection();
                e.TopDetected = false;
                e.BottomDetected = false;
                e.RightDetected = false;
                e.LeftDetected = false;
                e.PlayerDetected = false;
                float maxDistance = 700f;
                e.PlayerDetectDistance = maxDistance;
                RectangleF fullRay = e.GetPlayerDetection();
                bool fullyBlocked = e.TopDetected && e.RightDetected && e.LeftDetected && e.BottomDetected;
                foreach (StaticObject stat in staticObjects)
                {
                    fullyBlocked = e.TopDetected && e.RightDetected && e.LeftDetected && e.BottomDetected;
                    Vector3 unit = Vector3.Zero;
                    switch (stat.CollisionType)
                    {
                        case CollisionShape.Rectangle:
                            RectangleF rect = stat.GetRectangle();
                            unit += RectangleF.Intersect(rect, e.GetTorsoShape()) * stat.CollisionRatio;
                            if (player.Alive)
                            {
                                if (stat.HasBulletCollision)
                                    if (RectangleF.TryGetPOI(rect, fullRay, out Vector2 POI))
                                        if (Vector2.Distance(e.Position, POI) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI);
                            }
                            if (fullyBlocked) continue;
                            if (!e.TopDetected) e.TopDetected = top.Intersects(rect);
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(rect);
                            if (!e.RightDetected) e.RightDetected = right.Intersects(rect);
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(rect);
                            break;
                        case CollisionShape.QuadOne:
                            rect = stat.GetQuadOne();
                            unit += RectangleF.Intersect(rect, e.GetTorsoShape()) * stat.CollisionRatio;
                            if (player.Alive)
                            {
                                if (stat.HasBulletCollision)
                                    if (RectangleF.TryGetPOI(rect, fullRay, out Vector2 POI))
                                        if (Vector2.Distance(e.Position, POI) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI);
                            }
                            if (fullyBlocked) continue;
                            if (!e.TopDetected) e.TopDetected = top.Intersects(rect);
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(rect);
                            if (!e.RightDetected) e.RightDetected = right.Intersects(rect);
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(rect);
                            break;
                        case CollisionShape.QuadTwo:
                            rect = stat.GetQuadTwo();
                            unit += RectangleF.Intersect(rect, e.GetTorsoShape()) * stat.CollisionRatio;
                            if (player.Alive)
                            {
                                if (stat.HasBulletCollision)
                                    if (RectangleF.TryGetPOI(rect, fullRay, out Vector2 POI))
                                        if (Vector2.Distance(e.Position, POI) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI);
                            }
                            if (fullyBlocked) continue;
                            if (!e.TopDetected) e.TopDetected = top.Intersects(rect);
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(rect);
                            if (!e.RightDetected) e.RightDetected = right.Intersects(rect);
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(rect);
                            break;
                        case CollisionShape.QuadThree:
                            rect = stat.GetQuadThree();
                            unit += RectangleF.Intersect(rect, e.GetTorsoShape()) * stat.CollisionRatio;
                            if (player.Alive)
                            {
                                if (stat.HasBulletCollision)
                                    if (RectangleF.TryGetPOI(rect, fullRay, out Vector2 POI))
                                        if (Vector2.Distance(e.Position, POI) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI);
                            }
                            if (fullyBlocked) continue;
                            if (!e.TopDetected) e.TopDetected = top.Intersects(rect);
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(rect);
                            if (!e.RightDetected) e.RightDetected = right.Intersects(rect);
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(rect);
                            break;
                        case CollisionShape.QuadFour:
                            rect = stat.GetQuadFour();
                            unit += RectangleF.Intersect(rect, e.GetTorsoShape()) * stat.CollisionRatio;
                            if (player.Alive)
                            {
                                if (stat.HasBulletCollision)
                                    if (RectangleF.TryGetPOI(rect, fullRay, out Vector2 POI))
                                        if (Vector2.Distance(e.Position, POI) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI);
                            }
                            if (fullyBlocked) continue;
                            if (!e.TopDetected) e.TopDetected = top.Intersects(rect);
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(rect);
                            if (!e.RightDetected) e.RightDetected = right.Intersects(rect);
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(rect);
                            break;
                        case CollisionShape.QuadOutOne:
                            unit += RectangleF.Intersect(stat.GetQuadThree(), e.GetTorsoShape()) * stat.CollisionRatio;
                            unit += RectangleF.Intersect(stat.GetQuadTwo(), e.GetTorsoShape()) * stat.CollisionRatio;
                            unit += RectangleF.Intersect(stat.GetQuadFour(), e.GetTorsoShape()) * stat.CollisionRatio;
                            if (player.Alive)
                            {
                                if (stat.HasBulletCollision)
                                {
                                    if (RectangleF.TryGetPOI(stat.GetQuadFour(), fullRay, out Vector2 POI))
                                        if (Vector2.Distance(e.Position, POI) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI);
                                    if (RectangleF.TryGetPOI(stat.GetQuadTwo(), fullRay, out Vector2 POI2))
                                        if (Vector2.Distance(e.Position, POI2) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI2);
                                    if (RectangleF.TryGetPOI(stat.GetQuadThree(), fullRay, out Vector2 POI3))
                                        if (Vector2.Distance(e.Position, POI3) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI3);
                                }
                            }
                            if (fullyBlocked) continue;
                            if (!e.TopDetected) e.TopDetected = top.Intersects(stat.GetQuadFour());
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(stat.GetQuadFour());
                            if (!e.RightDetected) e.RightDetected = right.Intersects(stat.GetQuadFour());
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(stat.GetQuadFour());
                            if (!e.TopDetected) e.TopDetected = top.Intersects(stat.GetQuadTwo());
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(stat.GetQuadTwo());
                            if (!e.RightDetected) e.RightDetected = right.Intersects(stat.GetQuadTwo());
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(stat.GetQuadTwo());
                            if (!e.TopDetected) e.TopDetected = top.Intersects(stat.GetQuadThree());
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(stat.GetQuadThree());
                            if (!e.RightDetected) e.RightDetected = right.Intersects(stat.GetQuadThree());
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(stat.GetQuadThree());
                            break;
                        case CollisionShape.QuadOutTwo:
                            unit += RectangleF.Intersect(stat.GetQuadThree(), e.GetTorsoShape()) * stat.CollisionRatio;
                            unit += RectangleF.Intersect(stat.GetQuadOne(), e.GetTorsoShape()) * stat.CollisionRatio;
                            unit += RectangleF.Intersect(stat.GetQuadFour(), e.GetTorsoShape()) * stat.CollisionRatio;
                            if (player.Alive)
                            {
                                if (stat.HasBulletCollision)
                                {
                                    if (RectangleF.TryGetPOI(stat.GetQuadFour(), fullRay, out Vector2 POI))
                                        if (Vector2.Distance(e.Position, POI) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI);
                                    if (RectangleF.TryGetPOI(stat.GetQuadOne(), fullRay, out Vector2 POI2))
                                        if (Vector2.Distance(e.Position, POI2) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI2);
                                    if (RectangleF.TryGetPOI(stat.GetQuadThree(), fullRay, out Vector2 POI3))
                                        if (Vector2.Distance(e.Position, POI3) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI3);
                                }
                            }
                            if (fullyBlocked) continue;
                            if (!e.TopDetected) e.TopDetected = top.Intersects(stat.GetQuadFour());
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(stat.GetQuadFour());
                            if (!e.RightDetected) e.RightDetected = right.Intersects(stat.GetQuadFour());
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(stat.GetQuadFour());
                            if (!e.TopDetected) e.TopDetected = top.Intersects(stat.GetQuadOne());
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(stat.GetQuadOne());
                            if (!e.RightDetected) e.RightDetected = right.Intersects(stat.GetQuadOne());
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(stat.GetQuadOne());
                            if (!e.TopDetected) e.TopDetected = top.Intersects(stat.GetQuadThree());
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(stat.GetQuadThree());
                            if (!e.RightDetected) e.RightDetected = right.Intersects(stat.GetQuadThree());
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(stat.GetQuadThree());
                            break;
                        case CollisionShape.QuadOutThree:
                            unit += RectangleF.Intersect(stat.GetQuadOne(), e.GetTorsoShape()) * stat.CollisionRatio;
                            unit += RectangleF.Intersect(stat.GetQuadTwo(), e.GetTorsoShape()) * stat.CollisionRatio;
                            unit += RectangleF.Intersect(stat.GetQuadFour(), e.GetTorsoShape()) * stat.CollisionRatio;
                            if (player.Alive)
                            {
                                if (stat.HasBulletCollision)
                                {
                                    if (RectangleF.TryGetPOI(stat.GetQuadFour(), fullRay, out Vector2 POI))
                                        if (Vector2.Distance(e.Position, POI) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI);
                                    if (RectangleF.TryGetPOI(stat.GetQuadTwo(), fullRay, out Vector2 POI2))
                                        if (Vector2.Distance(e.Position, POI2) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI2);
                                    if (RectangleF.TryGetPOI(stat.GetQuadOne(), fullRay, out Vector2 POI3))
                                        if (Vector2.Distance(e.Position, POI3) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI3);
                                }
                            }
                            if (fullyBlocked) continue;
                            if (!e.TopDetected) e.TopDetected = top.Intersects(stat.GetQuadFour());
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(stat.GetQuadFour());
                            if (!e.RightDetected) e.RightDetected = right.Intersects(stat.GetQuadFour());
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(stat.GetQuadFour());
                            if (!e.TopDetected) e.TopDetected = top.Intersects(stat.GetQuadOne());
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(stat.GetQuadOne());
                            if (!e.RightDetected) e.RightDetected = right.Intersects(stat.GetQuadOne());
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(stat.GetQuadOne());
                            if (!e.TopDetected) e.TopDetected = top.Intersects(stat.GetQuadTwo());
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(stat.GetQuadTwo());
                            if (!e.RightDetected) e.RightDetected = right.Intersects(stat.GetQuadTwo());
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(stat.GetQuadTwo());
                            break;
                        case CollisionShape.QuadOutFour:
                            unit += RectangleF.Intersect(stat.GetQuadThree(), e.GetTorsoShape()) * stat.CollisionRatio;
                            unit += RectangleF.Intersect(stat.GetQuadTwo(), e.GetTorsoShape()) * stat.CollisionRatio;
                            unit += RectangleF.Intersect(stat.GetQuadOne(), e.GetTorsoShape()) * stat.CollisionRatio;
                            if (player.Alive)
                            {
                                if (stat.HasBulletCollision)
                                {
                                    if (RectangleF.TryGetPOI(stat.GetQuadOne(), fullRay, out Vector2 POI))
                                        if (Vector2.Distance(e.Position, POI) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI);
                                    if (RectangleF.TryGetPOI(stat.GetQuadTwo(), fullRay, out Vector2 POI2))
                                        if (Vector2.Distance(e.Position, POI2) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI2);
                                    if (RectangleF.TryGetPOI(stat.GetQuadThree(), fullRay, out Vector2 POI3))
                                        if (Vector2.Distance(e.Position, POI3) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI3);
                                }
                            }
                            if (fullyBlocked) continue;
                            if (!e.TopDetected) e.TopDetected = top.Intersects(stat.GetQuadThree());
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(stat.GetQuadThree());
                            if (!e.RightDetected) e.RightDetected = right.Intersects(stat.GetQuadThree());
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(stat.GetQuadThree());
                            if (!e.TopDetected) e.TopDetected = top.Intersects(stat.GetQuadOne());
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(stat.GetQuadOne());
                            if (!e.RightDetected) e.RightDetected = right.Intersects(stat.GetQuadOne());
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(stat.GetQuadOne());
                            if (!e.TopDetected) e.TopDetected = top.Intersects(stat.GetQuadTwo());
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(stat.GetQuadTwo());
                            if (!e.RightDetected) e.RightDetected = right.Intersects(stat.GetQuadTwo());
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(stat.GetQuadTwo());
                            break;
                        case CollisionShape.Circle:
                            CircleF circle = stat.GetCircle();
                            unit += CircleF.Intersect(circle, e.GetTorsoShape()) * stat.CollisionRatio;
                            if (player.Alive)
                            {
                                if (stat.HasBulletCollision)
                                    if (RectangleF.TryGetPOI(fullRay, circle, out Vector2 POI))
                                        if (Vector2.Distance(e.Position, POI) < e.PlayerDetectDistance)
                                            e.PlayerDetectDistance = Vector2.Distance(e.Position, POI);
                            }
                            if (fullyBlocked) continue;
                            if (!e.TopDetected) e.TopDetected = top.Intersects(circle);
                            if (!e.LeftDetected) e.LeftDetected = left.Intersects(circle);
                            if (!e.RightDetected) e.RightDetected = right.Intersects(circle);
                            if (!e.BottomDetected) e.BottomDetected = bottom.Intersects(circle);
                            break;
                    }
                    if (unit != Vector3.Zero)
                    {
                        e.CollisionForce += unit * stat.CollisionRatio;
                        stat.CollisionForce(-unit * (1 - stat.CollisionRatio));
                    }
                }
                foreach (Enemy en in enemies)
                {
                    Vector3 unit = Vector3.Zero;
                    if (e.Health <= 0.0f) continue;
                    if (en != e)
                    {
                        unit += CircleF.Intersect(en.GetTorsoShape(), e.GetTorsoShape());
                        e.CollisionForce += unit;
                    }
                }
                foreach (Hostage h in hostages)
                {
                    Vector3 unit = Vector3.Zero;
                    if (!h.Alive) continue;
                    unit += CircleF.Intersect(h.GetCircle(), e.GetTorsoShape());
                    e.CollisionForce += unit;
                }
                if (player.Alive)
                {
                    Vector2 toPlayer = PlayerPosition - e.Position;
                    float angleToPlayer = MathF.Atan2(toPlayer.X, -toPlayer.Y);
                    e.PlayerDetected = (e.GetPlayerDetection().Intersects(player.GetTorsoShape())
                    || player.GetLeftArmShape().Intersects(e.GetPlayerDetection())
                    || player.GetRightArmShape().Intersects(e.GetPlayerDetection()))
                    && IsAngleBetween(angleToPlayer, e.Rotation - MathF.PI / 4, e.Rotation + MathF.PI / 4);
                }
            }
        }
        public Vector3 LeftArmCollision()
        {
            if (!player.Alive) return Vector3.Zero;
            Vector3 result = Vector3.Zero;
            foreach (StaticObject stat in staticObjects)
            {
                if (stat.HasBulletCollision)
                {
                    Vector3 unit = Vector3.Zero;
                    switch (stat.CollisionType)
                    {
                        case CollisionShape.Rectangle:
                            unit -= RectangleF.Intersect(stat.GetRectangle(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadOne:
                            unit -= RectangleF.Intersect(stat.GetQuadOne(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadTwo:
                            unit -= RectangleF.Intersect(stat.GetQuadTwo(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadThree:
                            unit -= RectangleF.Intersect(stat.GetQuadThree(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadFour:
                            unit -= RectangleF.Intersect(stat.GetQuadFour(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadOutOne:
                            unit -= RectangleF.Intersect(stat.GetQuadFour(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadTwo(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadThree(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadOutTwo:
                            unit -= RectangleF.Intersect(stat.GetQuadThree(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadOne(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadFour(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadOutThree:
                            unit -= RectangleF.Intersect(stat.GetQuadTwo(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadOne(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadFour(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadOutFour:
                            unit -= RectangleF.Intersect(stat.GetQuadTwo(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadThree(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadOne(), player.GetLeftArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.Circle:
                            unit += RectangleF.Intersect(player.GetLeftArmShape(), stat.GetCircle()) * stat.CollisionRatio;
                            break;
                    }
                    if (unit != Vector3.Zero)
                    {
                        if (stat.CollisionRatio >= 1.0f) result += unit;
                        else
                        {
                            Vector3 movePlayer = unit * (stat.CollisionRatio);
                            Vector3 moveStat = unit * (1 - stat.CollisionRatio);
                            result += movePlayer;
                            stat.CollisionForce(-moveStat);
                        }
                    }
                }
            }
            foreach (Enemy e in enemies)
            {
                if (e.Health <= 0.0f) continue;
                Vector3 unit = RectangleF.Intersect(player.GetLeftArmShape(), e.GetTorsoShape());
                if(unit != Vector3.Zero)
                {
                    result += unit;
                    e.PlayerDetected = true;
                }
            }
            foreach (Hostage h in hostages)
            {
                if (!h.Alive) continue;
                Vector3 unit = RectangleF.Intersect(player.GetLeftArmShape(), h.GetCircle());
                result += unit;
            }
            return result;
        }
        public Vector3 RightArmCollision()
        {
            if (!player.Alive) return Vector3.Zero;
            Vector3 result = Vector3.Zero;
            foreach (StaticObject stat in staticObjects)
            {
                if (stat.HasBulletCollision)
                {
                    Vector3 unit = Vector3.Zero;
                    switch (stat.CollisionType)
                    {
                        case CollisionShape.Rectangle:
                            unit -= RectangleF.Intersect(stat.GetRectangle(), player.GetRightArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadOne:
                            unit -= RectangleF.Intersect(stat.GetQuadOne(), player.GetRightArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadTwo:
                            unit -= RectangleF.Intersect(stat.GetQuadTwo(), player.GetRightArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadThree:
                            unit -= RectangleF.Intersect(stat.GetQuadThree(), player.GetRightArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadFour:
                            unit -= RectangleF.Intersect(stat.GetQuadFour(), player.GetRightArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadOutOne:
                            unit -= RectangleF.Intersect(stat.GetQuadTwo(), player.GetRightArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadFour(), player.GetRightArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadThree(), player.GetRightArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadOutTwo:
                            unit -= RectangleF.Intersect(stat.GetQuadOne(), player.GetRightArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadThree(), player.GetRightArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadFour(), player.GetRightArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadOutThree:
                            unit -= RectangleF.Intersect(stat.GetQuadOne(), player.GetRightArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadTwo(), player.GetRightArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadFour(), player.GetRightArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.QuadOutFour:
                            unit -= RectangleF.Intersect(stat.GetQuadOne(), player.GetRightArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadThree(), player.GetRightArmShape()) * stat.CollisionRatio;
                            unit -= RectangleF.Intersect(stat.GetQuadTwo(), player.GetRightArmShape()) * stat.CollisionRatio;
                            break;
                        case CollisionShape.Circle:
                            unit += RectangleF.Intersect(player.GetRightArmShape(), stat.GetCircle()) * stat.CollisionRatio;
                            break;
                    }
                    if (stat.CollisionRatio >= 1.0f) result += unit;
                    else
                    {
                        Vector3 movePlayer = unit * (stat.CollisionRatio);
                        Vector3 moveStat = unit * (1 - stat.CollisionRatio);
                        result += movePlayer;
                        stat.CollisionForce(-moveStat);
                    }
                }
            }
            foreach (Enemy e in enemies)
            {
                if (e.Health <= 0.0f) continue;
                Vector3 unit = RectangleF.Intersect(player.GetRightArmShape(), e.GetTorsoShape());
                if (unit != Vector3.Zero)
                {
                    result += unit;
                    e.PlayerDetected = true;
                }
            }
            foreach (Hostage h in hostages)
            {
                if (!h.Alive) continue;
                Vector3 unit = RectangleF.Intersect(player.GetRightArmShape(), h.GetCircle());
                result += unit;
            }
            return result;
        }
        private void GetAllStaticObjects()
        {
            staticObjects.Clear();
            foreach (GameObject obj in gameObjects)
            {
                if (obj is StaticObject stat) staticObjects.Add(stat);
            }
        }
        private void GetAllEnemies()
        {
            enemies.Clear();
            foreach (GameObject obj in gameObjects)
            {
                if (obj is Enemy e) enemies.Add(e);
            }
            TotalEnemies = enemies.Count;
        }
        private void GetAllHostages()
        {
            hostages.Clear();
            foreach (GameObject obj in gameObjects)
            {
                if (obj is Hostage h) hostages.Add(h);
            }
        }
        private void CheckStaticCollisions()
        {
            for (int i = 0; i < staticObjects.Count; i++)
            {
                StaticObject a = staticObjects[i];
                //if (a.CollisionRatio == 1.0f) continue;
                for (int j = 0; j < staticObjects.Count; j++)
                {
                    if (i == j) continue;
                    StaticObject b = staticObjects[j];
                    Vector3 result = ResolveCollision(a, b);
                    if (result == Vector3.Zero) continue;
                    Vector3 moveA = result * (1 - a.CollisionRatio);
                    Vector3 moveB = result * (1 - b.CollisionRatio);
                    a.CollisionForce(-moveA);
                    b.CollisionForce(moveB);
                    if (player.Alive)
                    {
                        if (CollidingWithPlayer(a)) player.Push(-moveA);
                        if (CollidingWithPlayer(b)) player.Push(moveB);
                        if (CollidingWithLeftArm(a)) player.PushLeftArm(-moveA);
                        if (CollidingWithLeftArm(b)) player.PushLeftArm(moveB);
                        if (CollidingWithRightArm(a)) player.PushRightArm(-moveA);
                        if (CollidingWithRightArm(b)) player.PushRightArm(moveB);
                    }
                }
            }
        }
        private Vector3 ResolveCollision(StaticObject a, StaticObject b)
        {
            switch (a.CollisionType)
            {
                case CollisionShape.Circle:
                    switch (b.CollisionType)
                    {
                        case CollisionShape.Circle:
                            return CircleF.Intersect(a.GetCircle(), b.GetCircle());

                        case CollisionShape.Rectangle:
                            return -RectangleF.Intersect(b.GetRectangle(), a.GetCircle());

                        case CollisionShape.QuadOne:
                            return -RectangleF.Intersect(b.GetQuadOne(), a.GetCircle());

                        case CollisionShape.QuadTwo:
                            return -RectangleF.Intersect(b.GetQuadTwo(), a.GetCircle());

                        case CollisionShape.QuadThree:
                            return -RectangleF.Intersect(b.GetQuadThree(), a.GetCircle());

                        case CollisionShape.QuadFour:
                            return -RectangleF.Intersect(b.GetQuadFour(), a.GetCircle());

                        case CollisionShape.QuadOutOne:
                            Vector3 force = -RectangleF.Intersect(b.GetQuadFour(), a.GetCircle());
                            force += -RectangleF.Intersect(b.GetQuadTwo(), a.GetCircle());
                            force += -RectangleF.Intersect(b.GetQuadThree(), a.GetCircle());
                            return force;
                        case CollisionShape.QuadOutTwo:
                            force = -RectangleF.Intersect(b.GetQuadThree(), a.GetCircle());
                            force += -RectangleF.Intersect(b.GetQuadFour(), a.GetCircle());
                            force += -RectangleF.Intersect(b.GetQuadOne(), a.GetCircle());
                            return force;
                        case CollisionShape.QuadOutThree:
                            force = -RectangleF.Intersect(b.GetQuadTwo(), a.GetCircle());
                            force += -RectangleF.Intersect(b.GetQuadOne(), a.GetCircle());
                            force += -RectangleF.Intersect(b.GetQuadFour(), a.GetCircle());
                            return force;
                        case CollisionShape.QuadOutFour:
                            force = -RectangleF.Intersect(b.GetQuadOne(), a.GetCircle());
                            force += -RectangleF.Intersect(b.GetQuadTwo(), a.GetCircle());
                            force += -RectangleF.Intersect(b.GetQuadThree(), a.GetCircle());
                            return force;
                    }
                    break;

                case CollisionShape.Rectangle:
                    switch (b.CollisionType)
                    {
                        case CollisionShape.Circle:
                            return RectangleF.Intersect(a.GetRectangle(), b.GetCircle());

                        case CollisionShape.Rectangle:
                            return RectangleF.Intersect(a.GetRectangle(), b.GetRectangle());

                        case CollisionShape.QuadOne:
                            return RectangleF.Intersect(a.GetRectangle(), b.GetQuadOne());

                        case CollisionShape.QuadTwo:
                            return RectangleF.Intersect(a.GetRectangle(), b.GetQuadTwo());

                        case CollisionShape.QuadThree:
                            return RectangleF.Intersect(a.GetRectangle(), b.GetQuadThree());

                        case CollisionShape.QuadFour:
                            return RectangleF.Intersect(a.GetRectangle(), b.GetQuadFour());

                        case CollisionShape.QuadOutOne:
                            Vector3 force = RectangleF.Intersect(a.GetRectangle(), b.GetQuadFour());
                            force += RectangleF.Intersect(a.GetRectangle(), b.GetQuadThree());
                            force += RectangleF.Intersect(a.GetRectangle(), b.GetQuadTwo());
                            return force;
                        case CollisionShape.QuadOutTwo:
                            force = RectangleF.Intersect(a.GetRectangle(), b.GetQuadOne());
                            force += RectangleF.Intersect(a.GetRectangle(), b.GetQuadFour());
                            force += RectangleF.Intersect(a.GetRectangle(), b.GetQuadThree());
                            return force;
                        case CollisionShape.QuadOutThree:
                            force = RectangleF.Intersect(a.GetRectangle(), b.GetQuadOne());
                            force += RectangleF.Intersect(a.GetRectangle(), b.GetQuadFour());
                            force += RectangleF.Intersect(a.GetRectangle(), b.GetQuadTwo());
                            return force;
                        case CollisionShape.QuadOutFour:
                            force = RectangleF.Intersect(a.GetRectangle(), b.GetQuadOne());
                            force += RectangleF.Intersect(a.GetRectangle(), b.GetQuadThree());
                            force += RectangleF.Intersect(a.GetRectangle(), b.GetQuadTwo());
                            return force;
                    }
                    break;
            }
            return Vector3.Zero;
        }
        private void CheckBulletCollisions()
        {
            List<Bullet> activeBullets = new List<Bullet>();
            foreach (GameObject obj in gameObjects)
            {
                if (obj is Bullet bullet) if (!bullet.Collided) activeBullets.Add(bullet);
                
            }
            foreach(StaticObject stat in staticObjects)
            {
                if (stat.HasBulletCollision)
                {
                    switch (stat.CollisionType)
                    {
                        case CollisionShape.Rectangle:
                            for (int i = 0; i < activeBullets.Count; i++)
                            { 
                                if (RectangleF.TryGetPOI(stat.GetRectangle(), activeBullets[i].GetRectangle(), out Vector2 POI))
                                    CollideBullet(POI, activeBullets[i].GetHashCode());
                            }
                            break;
                        case CollisionShape.QuadOne:
                            for (int i = 0; i < activeBullets.Count; i++)
                            {
                                if (RectangleF.TryGetPOI(stat.GetQuadOne(), activeBullets[i].GetRectangle(), out Vector2 POI))
                                    CollideBullet(POI, activeBullets[i].GetHashCode());
                            }
                            break;
                        case CollisionShape.QuadTwo:
                            for (int i = 0; i < activeBullets.Count; i++)
                            {
                                if (RectangleF.TryGetPOI(stat.GetQuadTwo(), activeBullets[i].GetRectangle(), out Vector2 POI))
                                    CollideBullet(POI, activeBullets[i].GetHashCode());
                            }
                            break;
                        case CollisionShape.QuadThree:
                            for (int i = 0; i < activeBullets.Count; i++)
                            {
                                if (RectangleF.TryGetPOI(stat.GetQuadThree(), activeBullets[i].GetRectangle(), out Vector2 POI))
                                    CollideBullet(POI, activeBullets[i].GetHashCode());
                            }
                            break;
                        case CollisionShape.QuadFour:
                            for (int i = 0; i < activeBullets.Count; i++)
                            {
                                if (RectangleF.TryGetPOI(stat.GetQuadFour(), activeBullets[i].GetRectangle(), out Vector2 POI))
                                    CollideBullet(POI, activeBullets[i].GetHashCode());
                            }
                            break;
                        case CollisionShape.QuadOutOne:
                            for (int i = 0; i < activeBullets.Count; i++)
                            {
                                if (RectangleF.TryGetPOI(stat.GetQuadFour(), activeBullets[i].GetRectangle(), out Vector2 POI))
                                {
                                    CollideBullet(POI, activeBullets[i].GetHashCode());
                                    continue;
                                }
                                if (RectangleF.TryGetPOI(stat.GetQuadTwo(), activeBullets[i].GetRectangle(), out Vector2 POI3))
                                {
                                    CollideBullet(POI3, activeBullets[i].GetHashCode());
                                    continue;
                                }
                                if (RectangleF.TryGetPOI(stat.GetQuadThree(), activeBullets[i].GetRectangle(), out Vector2 POI2))
                                    CollideBullet(POI2, activeBullets[i].GetHashCode());
                            }
                            break;
                        case CollisionShape.QuadOutTwo:
                            for (int i = 0; i < activeBullets.Count; i++)
                            {
                                if (RectangleF.TryGetPOI(stat.GetQuadOne(), activeBullets[i].GetRectangle(), out Vector2 POI))
                                {
                                    CollideBullet(POI, activeBullets[i].GetHashCode());
                                    continue;
                                }
                                if (RectangleF.TryGetPOI(stat.GetQuadFour(), activeBullets[i].GetRectangle(), out Vector2 POI3))
                                {
                                    CollideBullet(POI3, activeBullets[i].GetHashCode());
                                    continue;
                                }
                                if (RectangleF.TryGetPOI(stat.GetQuadThree(), activeBullets[i].GetRectangle(), out Vector2 POI2))
                                    CollideBullet(POI2, activeBullets[i].GetHashCode());
                            }
                            break;
                        case CollisionShape.QuadOutThree:
                            for (int i = 0; i < activeBullets.Count; i++)
                            {
                                if (RectangleF.TryGetPOI(stat.GetQuadOne(), activeBullets[i].GetRectangle(), out Vector2 POI))
                                {
                                    CollideBullet(POI, activeBullets[i].GetHashCode());
                                    continue;
                                }
                                if (RectangleF.TryGetPOI(stat.GetQuadFour(), activeBullets[i].GetRectangle(), out Vector2 POI3))
                                {
                                    CollideBullet(POI3, activeBullets[i].GetHashCode());
                                    continue;
                                }
                                if (RectangleF.TryGetPOI(stat.GetQuadTwo(), activeBullets[i].GetRectangle(), out Vector2 POI2))
                                    CollideBullet(POI2, activeBullets[i].GetHashCode());
                            }
                            break;
                        case CollisionShape.QuadOutFour:
                            for (int i = 0; i < activeBullets.Count; i++)
                            {
                                if (RectangleF.TryGetPOI(stat.GetQuadOne(), activeBullets[i].GetRectangle(), out Vector2 POI))
                                {
                                    CollideBullet(POI, activeBullets[i].GetHashCode());
                                    continue;
                                }
                                if (RectangleF.TryGetPOI(stat.GetQuadTwo(), activeBullets[i].GetRectangle(), out Vector2 POI3))
                                {
                                    CollideBullet(POI3, activeBullets[i].GetHashCode());
                                    continue;
                                }
                                if (RectangleF.TryGetPOI(stat.GetQuadThree(), activeBullets[i].GetRectangle(), out Vector2 POI2))
                                    CollideBullet(POI2, activeBullets[i].GetHashCode());
                            }
                            break;
                        case CollisionShape.Circle:
                            for (int i = 0; i < activeBullets.Count; i++)
                            {
                                if (RectangleF.TryGetPOI(activeBullets[i].GetRectangle(), stat.GetCircle(), out Vector2 POI))
                                  CollideBullet(POI, activeBullets[i].GetHashCode());
                            }
                            break;
                        case CollisionShape.None: break;
                    }
                }
            }
            foreach (Enemy e in enemies)
            {
                if (e.Health <= 0.0f) continue;
                for (int i = 0; i < activeBullets.Count; i++)
                {
                    if (activeBullets[i].Collided)
                    {
                        
                        if (Vector2.Distance(e.Position, activeBullets[i].Position) < 300)
                        {
                            if (e.State != EnemyState.Search && e.State != EnemyState.Fight)
                            {
                                CreateParticle("question", false, false, e.Position, 0);
                                e.PlayerLastSeen = e.Position;
                                e.State = EnemyState.Confused;
                            }
                        }
                        continue;
                    }
                    if (activeBullets[i].ID != e.GetHashCode() && RectangleF.TryGetPOI(activeBullets[i].GetRectangle(), e.GetTorsoShape(), out Vector2 POI))
                    {
                        CollideBullet(POI, activeBullets[i].GetHashCode());
                        createQueue.Enqueue(new Particle("blood", false, false, Textures["Blood"], POI, activeBullets[i].Rotation, 0.485f));
                        if (activeBullets[i].ID == 0)
                        {
                            e.Health -= 34;
                            e.Flash = 5;
                            if (e.Health <= 0.0f) AkimboAce._screenShake += Math.Clamp(175.0f - Vector2.Distance(e.Position, CurrentRecorder) / 10.0f, 0.0f, 175.0f);
                            else if (e.State != EnemyState.Search && e.State != EnemyState.Fight)
                            {
                                CreateParticle("question", false, false, e.Position, 0);
                                e.PlayerLastSeen = PlayerPosition;
                                e.State = EnemyState.Search;
                                e.SetSearch();
                            }
                        }
                    }
                }
            }
            foreach (Hostage h in hostages)
            {
                if (!h.Alive) continue;
                for (int i = 0; i < activeBullets.Count; i++)
                {
                    if (RectangleF.TryGetPOI(activeBullets[i].GetRectangle(), h.GetCircle(), out Vector2 POI))
                    {
                        CollideBullet(POI, activeBullets[i].GetHashCode());
                        createQueue.Enqueue(new Particle("blood", false, false, Textures["Blood"], POI, activeBullets[i].Rotation, 0.485f));
                        h.Alive = false;
                        _slowMo = 0.15f;
                        AkimboAce._screenShake += Math.Clamp(75.0f - Vector2.Distance(h.Position, CurrentRecorder) / 10.0f, 0.0f, 75.0f);
                        if (GameStatus == "none") GameStatus = "Game Over: A hostage was killed!";
                    }
                }
            }
            for (int i = 0; i < activeBullets.Count; i++)
            {
                if (player.Alive && activeBullets[i].ID != 0 && RectangleF.TryGetPOI(activeBullets[i].GetRectangle(), player.GetTorsoShape(), out Vector2 POI))
                {
                    createQueue.Enqueue(new Particle("blood", false, false, Textures["Blood"], POI, activeBullets[i].Rotation, 0.485f));
                    CollideBullet(POI, activeBullets[i].GetHashCode());
                    player.Health -= 10f;
                    AkimboAce._screenShake += 10;
                    player.Flash = 5;
                    if (player.Health <= 0.0f)
                    {
                        AkimboAce._screenShake += 65;
                        player.Alive = false;
                        player.HashOfKiller = activeBullets[i].ID;
                        _slowMo = 0.15f;
                        if (GameStatus == "none") GameStatus = "Game Over: You were killed in action!";
                    }
                }
            }
        }
        private void CollideBullet(Vector2 POI, int HashCode)
        {
            int index = FindObject(HashCode);
            if (index == -1) return;
            Bullet b = (Bullet)gameObjects[index];
            b.Tail = POI;
            b.Collided = true;
        }
        /// <summary>
        /// Adds a new player to gameObject list and assigns the playerID.
        /// </summary>
        private void AddPlayer(Vector2 position, float rotation)
        {
            if (player is null)
            {
                player = new Player(Textures, position, rotation, 0.5f);
                gameObjects.Add(player);
            }
        }
        /// <summary>
        /// Updates the in-level timer
        /// </summary>
        private void UpdateLevelTimer()
        {
            if (GameStatus == "none" && !MovementTagged)
                levelTime += _delta;
        }
    }
}
