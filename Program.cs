Coord gridDimensions = new Coord(30, 20);
Coord snakePos = new Coord(10, 1);
Random rand = new Random();
Coord applePos = new Coord(rand.Next(1, gridDimensions.X - 1), rand.Next(1, gridDimensions.Y -1));
int frameDelayMilli = 130;
Direction movementDirection = Direction.down;
int score = 0;

List<Coord> snakePosHistory = new List<Coord>();
int tailLength = 1;

while (true)
{
    Console.WriteLine(" ");
    Console.Clear();
    Console.WriteLine("Score: " + score);
    snakePos.ApplyMovementDirection(movementDirection);
    for (int y = 0; y < gridDimensions.Y; y++)
    {
        for (int x = 0; x < gridDimensions.X; x++)
        {
            Coord CurrentCoord = new Coord(x, y);

            if (snakePos.Equals(CurrentCoord))
            {
                Console.Write("😛");
            }
            else if (snakePosHistory.Contains(CurrentCoord))
            {
                Console.Write("🍏");
            }

            else if (applePos.Equals(CurrentCoord))
            {
                Console.Write("🍎");
            }
            else if (x == 0 || y == 0 || x == gridDimensions.X - 1 || y == gridDimensions.Y - 1)
            {
                Console.Write("# ");
            }
            else
            {
                Console.Write("  ");
            }
            
        }
        Console.WriteLine();
    }
    if (snakePos.Equals(applePos))
    {
        tailLength++;
        applePos = new Coord(rand.Next(1, gridDimensions.X - 1), rand.Next(1, gridDimensions.Y -1));
        score++;
    }
    else if (snakePos.X == 0 || snakePos.Y == 0 || snakePos.X == gridDimensions.X -1 || snakePos.Y == gridDimensions.Y -1 || snakePosHistory.Contains(snakePos))
    {
        score = 0;
        tailLength = 1;
        snakePos = new Coord(10, 1);
        snakePosHistory.Clear();
        movementDirection = Direction.down;
        continue;
    }


    snakePosHistory.Add(new Coord(snakePos.X, snakePos.Y));

    if(snakePosHistory.Count > tailLength)
    {
        snakePosHistory.RemoveAt(0);
    }
    DateTime time = DateTime.Now;

    while((DateTime.Now - time).Milliseconds < frameDelayMilli)
    {
        if(Console.KeyAvailable)
        {
            ConsoleKey key = Console.ReadKey().Key;

            switch (key)
            {
                case ConsoleKey.W:
                    movementDirection = Direction.up;
                    break;
                case ConsoleKey.A:
                    movementDirection = Direction.left;
                    break;
                case ConsoleKey.D:
                    movementDirection = Direction.right;
                    break;
                case ConsoleKey.S:
                    movementDirection = Direction.down;
                    break;


            }
        }
    }
}