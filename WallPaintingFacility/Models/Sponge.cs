using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WallPaintingFacility.Models
{
    internal class Sponge
    {
        public int X {  get; set; }
        public int Y { get; set; }
        public Rectangle Texture { get; set; }
        public bool isMoving { get; set; }

        public Sponge(int x, int y)
        {
            this.X = x;
            this.Y = y;
            this.isMoving = false;
            this.Texture = new Rectangle();
            this.Texture.Height = 32;
            this.Texture.Width = 32;
            Canvas.SetTop(this.Texture, Y*32);
            Canvas.SetLeft(this.Texture, X*32);
            var cropped = new CroppedBitmap(Assets.SpriteSheet, new System.Windows.Int32Rect(96, 96, 32, 32));
            this.Texture.Fill = new ImageBrush(cropped)
            {
                Stretch = Stretch.Fill,

            };
        }

        public async Task MoveLeft(Level level, Canvas gameCanvas)
        {
            this.isMoving = true;
            int[] line = level.Blocks[Y];
            while (X - 1 > -1 && line[X - 1] <= 0)
            {
                X--;
                await MoveSponge(X * 32, 0, true);
                PaintRect(level, gameCanvas);
                level.Blocks[Y][X] = -1;
            }
            this.isMoving = false;
        }

        public async Task MoveRight(Level level, Canvas gameCanvas)
        {
            this.isMoving = true;
            int[] line = level.Blocks[Y];
            while(X+1 < line.Length && line[X+1] <= 0)
            {
                X++;
                await MoveSponge(X * 32, 0, true);
                PaintRect(level, gameCanvas);
                level.Blocks[Y][X] = -1;
            }
            this.isMoving = false;
        }

        public async Task MoveUp(Level level, Canvas gameCanvas)
        {
            this.isMoving = true;
            while (Y-1 > -1 && level.Blocks[Y-1][X] <= 0)
            {
                Y--;
                await MoveSponge(0, Y * 32, false);
                PaintRect(level, gameCanvas);
                level.Blocks[Y][X] = -1;
            }
            this.isMoving = false;
        }

        public async Task MoveDown(Level level, Canvas gameCanvas)
        {
            this.isMoving = true;
            while (Y + 1 <level.Blocks.Length && level.Blocks[Y+1][X] <= 0)
            {
                Y++;
                await MoveSponge(0, Y * 32, false);
                PaintRect(level, gameCanvas);
                level.Blocks[Y][X] = -1;
            }
            this.isMoving = false;
        }
        public void PaintRect(Level level, Canvas gameCanvas)
        {
            int ChildToPaint = Y * level.TileX + X;
            Rectangle r = gameCanvas.Children[ChildToPaint] as Rectangle;
            r.Fill = Brushes.Red;
        }
        private Task MoveSponge(double toX, double toY, bool isHorizontal)
        {
            double fromX = Canvas.GetLeft(this.Texture);
            double fromY = Canvas.GetTop(this.Texture);
            double distance = isHorizontal? Math.Abs(toX - fromX) : Math.Abs(toY - fromY);
            Duration duration = new Duration(TimeSpan.FromSeconds(distance/Assets.Speed));

            var tcs = new TaskCompletionSource<bool>();
            if (isHorizontal)
            {
                var animX = new DoubleAnimation(fromX, toX, duration);
                animX.Completed += (s, e) => tcs.SetResult(true);
                this.Texture.BeginAnimation(Canvas.LeftProperty, animX);
            }
            else
            {
                var animY = new DoubleAnimation(fromY, toY, duration);
                animY.Completed += (s, e) => tcs.SetResult(true);
                this.Texture.BeginAnimation(Canvas.TopProperty, animY);
            }
            return tcs.Task;
        }

    }
}
