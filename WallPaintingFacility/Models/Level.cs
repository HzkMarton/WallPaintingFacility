using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using System.Windows.Shapes;
using System.Windows.Controls;

namespace WallPaintingFacility.Models
{
    internal class Level
    {
        static int BlockSize = 100;
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int[][] Blocks { get; set; } 

        public static Level Load(string path)
        {
            return JsonSerializer.Deserialize<Level>(File.ReadAllText(path));
        }
        public List<Rectangle> Paint()
        {
            List<Rectangle> rects = new List<Rectangle>();
            for (int i = 0; i < Blocks.Length; i++)
            {
                for (int j = 0; j < Blocks[i].Length; j++)
                {
                    Rectangle rect = new Rectangle();
                    rect.Width = BlockSize;
                    rect.Height = BlockSize;
                    rect.Fill = System.Windows.Media.Brushes.Black;
                    Canvas.SetLeft(rect, j * BlockSize);
                    Canvas.SetTop(rect, i * BlockSize);
                    rects.Add(rect);
                }
            }
            return rects;
        }
        
    }
}
