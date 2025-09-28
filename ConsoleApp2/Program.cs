using System;
using System.Collections.Generic;
using System.Threading;

class SnakeGame
{
    enum Direction { Up, Down, Left, Right }
    Direction currentDirection = Direction.Right;

    List<(int x, int y)> snake = new List<(int x, int y)>();
    (int x, int y) food;

    int width = 20, height = 10;

    public SnakeGame()
    {
        snake.Add((width / 2, height / 2));
        GenerateFood();
    }

    void GenerateFood()
    {
        Random rnd = new Random();
        food = (rnd.Next(width), rnd.Next(height));
    }

    public void Run()
    {
        while (true)
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.UpArrow) currentDirection = Direction.Up;
                else if (key == ConsoleKey.DownArrow) currentDirection = Direction.Down;
                else if (key == ConsoleKey.LeftArrow) currentDirection = Direction.Left;
                else if (key == ConsoleKey.RightArrow) currentDirection = Direction.Right;
            }

            MoveSnake();
            Draw();

            Thread.Sleep(200);
        }
    }

    void MoveSnake()
    {
        var head = snake[0];
        (int x, int y) newHead = head;

        switch (currentDirection)
        {
            case Direction.Up: newHead.y--; break;
            case Direction.Down: newHead.y++; break;
            case Direction.Left: newHead.x--; break;
            case Direction.Right: newHead.x++; break;
        }

        snake.Insert(0, newHead);
        if (newHead == food)
        {
            GenerateFood();
        }
        else
        {
            snake.RemoveAt(snake.Count - 1);
        }
    }

    void Draw()
    {
        Console.Clear();
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (snake.Contains((x, y)))
                    Console.Write("O");
                else if ((x, y) == food)
                    Console.Write("X");
                else
                    Console.Write(".");
            }
            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main()
    {
        var game = new SnakeGame();
        game.Run();
    }
}
