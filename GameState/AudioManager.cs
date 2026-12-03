using Akimbo_Ace.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Akimbo_Ace.GameState
{
    public class AudioManager
    {


        private static AudioManager _instance;
        /// <summary>
        /// Constructor for a singleton of AudioManager.
        /// </summary>
        public static AudioManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new AudioManager();
                }
                return _instance;
            }
        }

        SoundEffect enemyGun;
        SoundEffect enemyWalk;
        SoundEffect playerGun;
        SoundEffect playerWalk;

        List<SoundEffectInstance> soundEffectList;

        public void LoadContent(Microsoft.Xna.Framework.Content.ContentManager Content) {

            enemyGun = Content.Load<SoundEffect>("Audio/Enemy Gun");
            enemyWalk = Content.Load<SoundEffect>("Audio/Enemy Footstep");
            playerGun = Content.Load<SoundEffect>("Audio/Player Gun");
            playerWalk = Content.Load<SoundEffect>("Audio/Player Footstep");
            soundEffectList = new List<SoundEffectInstance>();
            TestAudio();
        }

        public SoundEffect EnemyGun { get { return enemyGun; } }

        public SoundEffect EnemyWalk { get { return enemyWalk; } }

        public SoundEffect PlayerWalk { get { return playerWalk; } }

        public SoundEffect PlayerGun { get { return playerGun; } }

        public List<SoundEffectInstance> SoundEffectList { get { return soundEffectList; } }


        public void Update() {

            foreach (SoundEffectInstance soundEffect in soundEffectList) {

                if (soundEffect.State == (SoundState)2) {

                    soundEffect.Dispose();
                }
            }
        }

        public void TestAudio() { 
        
            //PlayerGun.CreateInstance().Play();
        }
    }
}
