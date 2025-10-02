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
        string blackbackgroundColor;

        float _displaysizex;
        float _displaysizey;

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
                    Color pixel = _map.pixels[i * _map.Width + j];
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
                    Color pixel = _map.pixels[i * _map.Width + j];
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

        public void printmap(float posx, float posy)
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

                    Color pixel = _map.pixels[(i + _stuckcamy) * _map.Width + (j + _stuckcamx)];
                    _r = pixel.R;
                    _g = pixel.G;
                    _b = pixel.B;


                    text = "\x1b[48;2;" + _r + ";" + _g + ";" + _b + "m" + "  ";

                    if (j == posx && i == posy) //hard coded player
                    {
                        _r = 255;
                        _g = 0;
                        _b = 0;


                        text = "\x1b[48;2;" + _r + ";" + _g + ";" + _b + "m" + "°°"; 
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
            Color pixel = _map.pixels[(int)pos.Y * _map.Width + (int)pos.X];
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
