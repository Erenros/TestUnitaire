using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static FF7_Temporary.EntityManager;

namespace FF7_Temporary
{
    internal class Grid
    {
        public Grid(int width, int height)
        {
            _width = width;
            _height = height;
            _grid = new char[width, height];
            InitGrid(width, height);
        }

        public int _width{ get; set; }
        public int _height{ get; set; }
        private char _verticalWall = '|';
        private char _case = '|';
        private char _horizontalWall = '-';
        private char[,] _grid;

        public void InitGrid(int width, int height)
        {
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    _grid[x, y] = ' ';
                }
            }
        }

        public void PlaceEntity(int x, int y, char symbol)
        {
            if (x >= 0 && x < _width && y >= 0 && y < _height)
                _grid[y, x] = symbol;
        }

        public void Draw()
        {
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    //Console.Write(_grid[x,y]);
                }
                    //Console.WriteLine();
            }
        }

        public void UpdateGrid(Dictionary<entityType, Entity> entities)
        {
            foreach (var entity in entities.Values)
            {
                int gx = (int)entity.Pos.X;
                int gy = (int)entity.Pos.Y;

                PlaceEntity(gx, gy, entity.Symbol);
            }
            Draw();
        }
    }
}
