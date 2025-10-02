using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;


namespace ConsoleApp2
{
    internal class ImageParser
    {
        private Map _result;
        private Bitmap _img;
        
        public Map Parse(string imagepath) 
        {
            string DirectoryPath = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);

            _result = new Map();
            _img = new(DirectoryPath + imagepath);

            if (_img == null)
            { 
                //null except couldnt find imagepath
            }

            for (int i = 0; i < _img.Width; i++)
            {
                for (int j = 0; j < _img.Height; j++)
                {
                    Color pixel = _img.GetPixel(j, i);

                    _result.AddPixel(pixel);
                }
            }

            _result.Height = _img.Height;
            _result.Width = _img.Width;

            return _result;
        }
    }
}
