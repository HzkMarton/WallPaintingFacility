using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace WallPaintingFacility.Models
{
    internal class Stats
    {
        public int Steps { get; set; }
        public Stopwatch Stopper { get; set; }
        public Stats() {
            this.Steps = 0;
            this.Stopper = new Stopwatch();

        }
    }   
}
