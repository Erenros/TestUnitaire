using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace ConsoleApp2
{
    internal class ImageParser
    {
        public Map Parse(string imagepath) 
        {
            Map result = new Map();
            Bitmap img = new Bitmap(imagepath);
            for (int i = 0; i < img.Width; i++)
            {
                for (int j = 0; j < img.Height; j++)
                {
                    Color pixel = img.GetPixel(j, i);

                    result.AddPixel(pixel);

                }
            }


            result.Height = img.Height;
            result.Width = img.Width;

            return result;
        }
    }
}
