using ConsoleApp2;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Roflue
{
    internal class MapRenderer
    {
        int _width;
        int _height;
        Map _map;


        int _iposx;
        int _iposy;
        int _offsetx;
        int _offsety;
        int _stuckcamx;
        int _stuckcamy;

        byte _r;
        byte _g;
        byte _b;

        string text;
        string basebackgroundColor;

        public MapRenderer(int wwidth,int wheight, Map Map)
        {
            _height = wheight;
            _width = wwidth;
            _map = Map;

            basebackgroundColor = "\x1b[48;2;0;0;0m";
        }

        public void printgame(float sizex, float sizey, float posx, float posy)
        {

            _iposx = (int)posx;
            _iposy = (int)posy;
            _offsetx = (int)(sizex / 2);
            _offsety = (int)(sizey / 2);
            _stuckcamx = 0;
            _stuckcamy = 0;

            _r = 0;
            _g = 0;
            _b = 0;

            for (int i = _iposy - _offsety; i < (sizey + _iposy - _offsety); i++)
            {
                Console.SetCursorPosition((int)(_width / 4), (int)(_height / 4) + (i - _iposy + _offsety));
                for (int j = _iposx - _offsetx; j < (sizex + posx - _offsetx); j++)
                {
                    if (i < 0)
                    {
                        _stuckcamy = Math.Abs(i);
                    }

                    if (j < 0)
                    {
                        _stuckcamx = Math.Abs(j);
                    }

                    Color pixel = _map.pixels[(i + _stuckcamy) * _map.Width + (j + _stuckcamx)];
                    _r = pixel.R;
                    _g = pixel.G;
                    _b = pixel.B;

                    if (j == posx && i == posy) //hard coded player
                    {
                        _r = 255;
                        _g = 0;
                        _b = 0;
                    }

                    text = "\x1b[48;2;" + _r + ";" + _g + ";" + _b + "m" + "  ";
                    Console.Write(text);
                }
                Console.Write(basebackgroundColor);
            }
            Console.Write("");
            Console.SetCursorPosition(_width - 1, _height - 1);
        }
    }
}
