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
            pixels = new List<Color> { };
        }

        public int Height;
        public int Width;

        public List<Color> pixels;

        public void AddPixel(Color pixel)
        {
            pixels.Add(pixel);
        }
    }
}
