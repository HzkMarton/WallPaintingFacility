using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace WallPaintingFacility.Models
{
    internal static class Assets
    {
        public static BitmapImage SpriteSheet =new BitmapImage(new Uri("Assets/Images/textures.png", UriKind.Relative));
        public static List<CroppedBitmap> Textures = new List<CroppedBitmap>();
        public static int Size = 32;
        public static int Speed = 1000;

        public static void Initialize()
        {
            for (int i = 0; i < 128; i += 32)
            {
                for (int j = 0; j < 128; j += 32)
                {
                    Textures.Add(new CroppedBitmap(SpriteSheet, new System.Windows.Int32Rect(j, i, 32, 32)));
                }
            }
        }
    }
}
