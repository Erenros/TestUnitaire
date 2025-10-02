using ConsoleApp2;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Roflue
{
    internal class MapRenderer
    {
        private int _width;
        private int _height;
        private Map _map;

        private int _iposx;
        private int _iposy;
        private int _offsetx;
        private int _offsety;
        private int _stuckcamx;
        private int _stuckcamy;

        private byte _r;
        private byte _g;
        private byte _b;

        private string text;
        private string basebackgroundColor;

        private float _displaysizex;
        private float _displaysizey;

        public MapRenderer(int wwidth,int wheight, Map Map,float displayx,float displayy)
        {
            _height = wheight;
            _width = wwidth;
            _map = Map;

            _displaysizex = displayx;
            _displaysizey = displayy;

            basebackgroundColor = "\x1b[48;2;0;0;0m";
        }

        public Vector2 GetPlayerSpawnPoint()
        {
            Vector2 spawnPoint = new Vector2();

            for (int i = 0; i < _map.Height; i++)
            {
                for (int j = 0; j < _map.Width; j++)
                {
                    Color pixel = _map.Pixels[i * _map.Width + j];
                    _r = pixel.R;
                    _g = pixel.G;
                    _b = pixel.B;

                    if (_r == 0 && _g == 255 && _b == 255)
                    {
                        spawnPoint.X = j;
                        spawnPoint.Y = i;
                    }
                }
            }

            //Throw if spawnPoint isnt valable
            return spawnPoint;
        }

        public void printgame(float posx, float posy)
        {
            _iposx = (int)posx;
            _iposy = (int)posy;
            _offsetx = (int)(_displaysizex / 2);
            _offsety = (int)(_displaysizey / 2);
            _stuckcamx = 0;
            _stuckcamy = 0;

            _r = 0;
            _g = 0;
            _b = 0;

            for (int i = _iposy - _offsety; i < (_displaysizey + _iposy - _offsety); i++) //Vertical
            {
                Console.SetCursorPosition((int)(_width / 4), (int)(_height / 4) + (i - _iposy + _offsety));
                
                for (int j = _iposx - _offsetx; j < (_displaysizex + posx - _offsetx); j++) //Horizontal
                {
                    if (i < 0)
                    {
                        _stuckcamy = Math.Abs(i);
                    }

                    if (j < 0)
                    {
                        _stuckcamx = Math.Abs(j);
                    }

                    Color pixel = _map.Pixels[(i + _stuckcamy) * _map.Width + (j + _stuckcamx)];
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
