using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        char[][,] mazes =
        {
            new char[,]
            {
                { 'S', '0', '1', '0', '0' },
                { '1', '0', '1', '0', '1' },
                { '0', '0', '0', '0', '0' },
                { '0', '1', '1', '1', '0' },
                { '0', '0', '0', 'E', '0' }
            },

            new char[,]
            {
                { 'S', '1', '1', '1', '1' },
                { '0', '0', '0', '0', '1' },
                { '1', '1', '1', '0', '1' },
                { '1', 'E', '0', '0', '1' },
                { '1', '1', '1', '1', '1' }
            },

            new char[,]
            {
                { 'S', '1', '1', '1' },
                { '1', '1', '1', '1' },
                { '1', '1', '1', '1' },
                { '1', '1', '1', 'E' }
            }
        };

        for (int i = 0; i < mazes.Length; i++)
        {
            Console.WriteLine($"\n========== TEST CASE {i + 1} ==========");
            Console.WriteLine("Original Maze:");
            PrintMaze(mazes[i]);

            bool pathFound = SolveMazeBFS(mazes[i]);

            if (pathFound)
            {
                Console.WriteLine("\nSolved Maze:");
                PrintMaze(mazes[i]);
            }
            else
            {
                Console.WriteLine("\nNo path found from S to E.");
            }
        }
    }

    static bool SolveMazeBFS(char[,] maze)
    {
        int rows = maze.GetLength(0);
        int cols = maze.GetLength(1);

        (int row, int col) start = (-1, -1);
        (int row, int col) end = (-1, -1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (maze[i, j] == 'S')
                    start = (i, j);
                else if (maze[i, j] == 'E')
                    end = (i, j);
            }
        }

        if (start == (-1, -1) || end == (-1, -1))
            return false;

        Queue<(int row, int col)> queue = new Queue<(int row, int col)>();
        bool[,] visited = new bool[rows, cols];
        (int row, int col)[,] parent = new (int, int)[rows, cols];

        queue.Enqueue(start);
        visited[start.row, start.col] = true;
        parent[start.row, start.col] = (-1, -1);

        int[] dRow = { -1, 1, 0, 0 };
        int[] dCol = { 0, 0, -1, 1 };

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current == end)
            {
                MarkPath(maze, parent, start, end);
                return true;
            }

            for (int i = 0; i < 4; i++)
            {
                int newRow = current.row + dRow[i];
                int newCol = current.col + dCol[i];

                if (IsValidMove(maze, visited, newRow, newCol))
                {
                    queue.Enqueue((newRow, newCol));
                    visited[newRow, newCol] = true;
                    parent[newRow, newCol] = current;
                }
            }
        }

        return false;
    }

    static bool IsValidMove(char[,] maze, bool[,] visited, int row, int col)
    {
        int rows = maze.GetLength(0);
        int cols = maze.GetLength(1);

        return row >= 0 && row < rows &&
               col >= 0 && col < cols &&
               !visited[row, col] &&
               maze[row, col] != '1';
    }

    static void MarkPath(char[,] maze, (int row, int col)[,] parent, (int row, int col) start, (int row, int col) end)
    {
        var current = end;

        while (current != start)
        {
            if (maze[current.row, current.col] != 'E')
            {
                maze[current.row, current.col] = '*';
            }

            current = parent[current.row, current.col];
        }
    }

    static void PrintMaze(char[,] maze)
    {
        int rows = maze.GetLength(0);
        int cols = maze.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write(maze[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}