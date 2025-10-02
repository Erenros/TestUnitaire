using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace ConsoleApp2
{
    internal class Map
    {
        public Map()
        {
            Pixels = new List<Color> { };
        }

        public int Height {get; set;}
        public int Width { get; set; }

        public List<Color> Pixels { get; private set; }

        public void AddPixel(Color pixel)
        {
            Pixels.Add(pixel);
        }
    }
}
