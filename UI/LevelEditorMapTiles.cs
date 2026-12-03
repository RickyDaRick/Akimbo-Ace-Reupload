using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Akimbo_Ace.UI
{
    internal class LevelEditorMapTiles
    {

        Texture2D wallTexture;
        Texture2D floorTexture;

        /// <summary>
        /// Constructor for a levelEditorMapTile
        /// </summary>
        /// <param name="floor">Default background of the tile</param>
        public LevelEditorMapTiles(Texture2D floor)
        {

            wallTexture = null;
            floorTexture = floor;
        }

        /// <summary>
        /// Access to get and set the wallTexture
        /// </summary>
        public Texture2D WallTexture { get { return wallTexture; } set { wallTexture = value; } }

        /// <summary>
        /// Access to get and set the floor texture
        /// </summary>
        public Texture2D FloorTexture { get {return floorTexture; } set { floorTexture = value; } }

        /// <summary>
        /// The rotation fo the wall.
        /// </summary>
        public float Rotate { get; set; }

    }
}
