using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using System.Windows.Shapes;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Media;

namespace WallPaintingFacility.Models
{
    internal class Level
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int[][] Blocks { get; set; } 
        public int SpongeX {  get; set; }
        public int SpongeY {  get; set; }
        public int TileX { get; set; }
        public int TileY { get; set; }
        public Stats stats { get; set; }

        public static Level Load(string path)
        {
            return JsonSerializer.Deserialize<Level>(File.ReadAllText(path));
        }
        public void Initialize()
        {
            this.TileX = this.Blocks[0].Length;
            this.TileY = this.Blocks.Length;
            this.stats = new Stats();
        }
        public List<Rectangle> Paint()
        {
            List<Rectangle> rects = new List<Rectangle>();
            for (int i = 0; i < Blocks.Length; i++)
            {
                for (int j = 0; j < Blocks[i].Length; j++)
                {
                    Rectangle rect = new Rectangle();
                    rect.Width = Assets.Size;
                    rect.Height = Assets.Size;
                    rect.SnapsToDevicePixels = true;
                    rect.Fill = new ImageBrush(Assets.Textures[Blocks[i][j]])
                    {
                        Stretch = Stretch.Fill,
                        
                    };
                    Canvas.SetLeft(rect, j * Assets.Size);
                    Canvas.SetTop(rect, i * Assets.Size);
                    rects.Add(rect);
                }
            }
            return rects;
        }
        
    }
}
