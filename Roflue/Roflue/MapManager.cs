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
    internal class MapManager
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
        private string blackbackgroundColor;

        private float _displaysizex;
        private float _displaysizey;

        public MapManager(int wwidth,int wheight, Map Map,float displayx,float displayy)
        {
            _height = wheight;
            _width = wwidth;
            _map = Map;

            _displaysizex = displayx;
            _displaysizey = displayy;

            blackbackgroundColor = "\x1b[48;2;0;0;0m";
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

                    if (_r == 255 && _g == 254 && _b == 255)
                    {
                        spawnPoint.X = j;
                        spawnPoint.Y = i;
                    }
                }
            }

            //Throw if spawnPoint isnt valable
            return spawnPoint;
        }

        public List<Vector2> GetEnnemySpawnPoints()
        {
            List<Vector2> spawnPoints = new List<Vector2>();

            for (int i = 0; i < _map.Height; i++)
            {
                for (int j = 0; j < _map.Width; j++)
                {
                    Color pixel = _map.Pixels[i * _map.Width + j];
                    _r = pixel.R;
                    _g = pixel.G;
                    _b = pixel.B;

                    if (_r == 254 && _g == 255 && _b == 255)
                    {
                        Vector2 spawnPoint = new Vector2();

                        spawnPoint.X = j;
                        spawnPoint.Y = i;

                        spawnPoints.Add(spawnPoint);
                    }
                }
            }

            //Throw if spawnPoint isnt valable
            return spawnPoints;
        }

        public void printmap(Vector2 posPlayer, Vector2 posEnnemy) //To change for a list if ennemy
        {
            _iposx = (int)posPlayer.X;
            _iposy = (int)posPlayer.Y;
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
                
                for (int j = _iposx - _offsetx; j < (_displaysizex + _iposx - _offsetx); j++) //Horizontal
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


                    text = "\x1b[48;2;" + _r + ";" + _g + ";" + _b + "m" + "  ";

                    if (j == _iposx && i == _iposy) //hard coded player
                    {
                        _r = 0;
                        _g = 0;
                        _b = 255;


                        text = "\x1b[48;2;" + _r + ";" + _g + ";" + _b + "m" + "°°";
                    }
                    else if (j == posEnnemy.X && i == posEnnemy.Y) //hard coded ennemy
                    {
                        _r = 255;
                        _g = 0;
                        _b = 0;


                        text = "\x1b[48;2;" + _r + ";" + _g + ";" + _b + "m" + "òó";
                    }



                        Console.Write(text);
                }
                Console.Write(blackbackgroundColor);
            }

            Console.Write("");
            Console.SetCursorPosition(0,0);
        }

        public bool HitWall(Vector2 pos)
        {
            Color pixel = _map.Pixels[(int)pos.Y * _map.Width + (int)pos.X];
            _r = pixel.R;
            _g = pixel.G;
            _b = pixel.B;

            if (_r == 18 && _g == 16 && _b == 39)
            {
                return true;
            }

            return false;
        }
    }
}
