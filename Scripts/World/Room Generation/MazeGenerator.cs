using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DungeonGenerator;

public class MazeGenerator
{
    private Cell[,] board;
    private Vector2Int size;

    public MazeGenerator(Vector2Int size)
    {
        this.size = size;
        this.board = new Cell[size.x, size.y];
        InitializeBoard();
    }

    private void InitializeBoard()
    {
        for (int i = 0; i < size.x; i++)
        {
            for (int j = 0; j < size.y; j++)
            {
                board[i, j] = new Cell();
            }
        }
    }

    public Cell[,] GenerateMaze(Vector2Int startPos)
    {
        Vector2Int currentCell = startPos;
        Stack<Vector2Int> path = new Stack<Vector2Int>();
        int k = 0;

        while (k < 1000)
        {
            k++;
            board[currentCell.x, currentCell.y].visited = true;

            if (currentCell.x == size.x - 1 && currentCell.y == size.y - 1)
            {
                break;
            }

            List<Vector2Int> neighbors = CheckNeighbors(currentCell);

            if (neighbors.Count == 0)
            {
                if (path.Count > 0)
                {
                    currentCell = path.Pop();
                }
                else
                {
                    break;
                }
            }
            else
            {
                path.Push(currentCell);
                Vector2Int newCell = neighbors[Random.Range(0, neighbors.Count)];

                UpdateCellConnections(currentCell, newCell);
                currentCell = newCell;
            }
        }

        return board;
    }

    private List<Vector2Int> CheckNeighbors(Vector2Int cell)
    {
        List<Vector2Int> neighbors = new List<Vector2Int>();

        if (cell.y - 1 >= 0 && !board[cell.x, cell.y - 1].visited) // Up
        {
            neighbors.Add(new Vector2Int(cell.x, cell.y - 1));
        }

        if (cell.y + 1 < size.y && !board[cell.x, cell.y + 1].visited) // Down
        {
            neighbors.Add(new Vector2Int(cell.x, cell.y + 1));
        }

        if (cell.x + 1 < size.x && !board[cell.x + 1, cell.y].visited) // Right
        {
            neighbors.Add(new Vector2Int(cell.x + 1, cell.y));
        }

        if (cell.x - 1 >= 0 && !board[cell.x - 1, cell.y].visited) // Left
        {
            neighbors.Add(new Vector2Int(cell.x - 1, cell.y));
        }

        return neighbors;
    }

    private void UpdateCellConnections(Vector2Int currentCell, Vector2Int newCell)
    {
        if (newCell.x > currentCell.x) // Right
        {
            board[currentCell.x, currentCell.y].status[2] = true;
            board[newCell.x, newCell.y].status[3] = true;
        }
        else if (newCell.x < currentCell.x) // Left
        {
            board[currentCell.x, currentCell.y].status[3] = true;
            board[newCell.x, newCell.y].status[2] = true;
        }
        else if (newCell.y > currentCell.y) // Down
        {
            board[currentCell.x, currentCell.y].status[1] = true;
            board[newCell.x, newCell.y].status[0] = true;
        }
        else if (newCell.y < currentCell.y) // Up
        {
            board[currentCell.x, currentCell.y].status[0] = true;
            board[newCell.x, newCell.y].status[1] = true;
        }
    }

    public int CountVisitedCells()
    {
        int count = 0;
        for (int i = 0; i < size.x; i++)
        {
            for (int j = 0; j < size.y; j++)
            {
                if (board[i, j].visited)
                {
                    count++;
                }
            }
        }
        return count;
    }
}


