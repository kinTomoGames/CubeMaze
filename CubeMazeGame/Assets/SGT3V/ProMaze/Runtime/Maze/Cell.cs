using UnityEngine;
using System.Collections.Generic;

namespace SGT3V.ProMaze.Runtime
{
    public class Cell
    {
        public bool visited;
        public Vector2 position;
        public WallState State = WallState.All;
        public List<Cell> Neighbours = new List<Cell>();

        public Cell GetRandomNeighbour()
        {
            List<Cell> c = Neighbours.FindAll(n => n.visited);
            return c[Random.Range(0, c.Count)];
        }
    }
}
