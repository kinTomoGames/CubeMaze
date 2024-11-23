using UnityEngine;
using System.Collections.Generic;

namespace SGT3V.ProMaze.Runtime
{
    public class MazeGenerator
    {
        private Cell current;
        private Cell[,] cells;
        private Vector2Int size;
        private List<Cell> frontiers;

        public Cell[,] Generate(Vector2Int mazeSize)
        {
            size = mazeSize;
            cells = new Cell[size.x, size.y];

            MazeUtils.IterateCells(size, InitCell);
            MazeUtils.IterateCells(size, InitCellNeighbours);

            current = cells[0, 0];
            current.visited = true;

            frontiers = new List<Cell>();
            AddToFrontiers();

            while (frontiers.Count > 0)
            {
                Cell random = frontiers[Random.Range(0, frontiers.Count)];
                current = random;
                current.visited = true;

                CarvePath();

                AddToFrontiers();
            }

            return cells;
        }

        // Initialize the cell and set its position.
        private void InitCell(int i, int j)
        {
            cells[i, j] = new Cell();
            cells[i, j].position = new Vector2(i, j);
        }

        // Add four cardinal neighbours of the cell.
        private void InitCellNeighbours(int i, int j)
        {
            AddNeighbourAt(cells[i, j], i + 1, j);
            AddNeighbourAt(cells[i, j], i - 1, j);
            AddNeighbourAt(cells[i, j], i, j + 1);
            AddNeighbourAt(cells[i, j], i, j - 1);
        }

        // Add the neighbour if it is in the bounds of the maze.
        private void AddNeighbourAt(Cell cell, int i, int j)
        {
            if (i >= 0 && i < size.x && j >= 0 && j < size.y)
            {
                cell.Neighbours.Add(cells[i, j]);
            }
        }

        // Add neighbours of the current cell to the frontiers list.
        // Frontiers list items are to be visited.
        private void AddToFrontiers()
        {
            frontiers.Remove(current);

            foreach (var item in current.Neighbours)
            {
                if (!frontiers.Contains(item) && !item.visited)
                {
                    frontiers.Add(item);
                }
            }
        }

        // Carve wall through the random neighbour to current cell.
        private void CarvePath()
        {
            Cell neighbour = current.GetRandomNeighbour();

            Vector2 from = current.position;
            Vector2 to = neighbour.position;

            if (from.x < to.x) current.State &= ~WallState.E;
            if (from.x > to.x) neighbour.State &= ~WallState.E;
            if (from.y < to.y) current.State &= ~WallState.N;
            if (from.y > to.y) neighbour.State &= ~WallState.N;
        }
    }
}
