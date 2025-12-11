/*
Nathan Hillhouse
10/24/2025
Lab 9 - Maze 2
Attempt 2

Attempt 1: https://github.com/CS1400-Snow-College/lab-9-maze-2-NateHillhouse
*/

//Note: This week has been difficult, so this assignment was more difficult than it should have been

Random rand = new Random();


string[] maprows = File.ReadAllLines("./maze.txt");
char playercharacter = '█';
char[,] grid = new char[maprows.Length,maprows[0].Length];

//Transfer data into grid
for (int i = 0; i < maprows.Length; i++) for (int j = 0; j < maprows[0].Length; j++) grid[i,j] = maprows[i][j];
(int x, int y) playerlocation = (0,0);
grid[playerlocation.x, playerlocation.y] = playercharacter;

Console.CursorVisible = false;
(int x, int y) location = (0,0);
DrawGrid();
do
{   
    
    ConsoleKey key = Console.ReadKey(true).Key;
    Console.SetCursorPosition(playerlocation.x, playerlocation.y + 2); 
    Console.Write(" ");
    if (key == ConsoleKey.Escape)
    {
        Console.WriteLine("You exited the game.");
        break;
    }
    else if (key == ConsoleKey.RightArrow)
    {
        if (Collision(grid, new (playerlocation.x+1, playerlocation.y)))
        playerlocation.x = playermovement(1, playerlocation.x);
        grid[playerlocation.y, playerlocation.x] = playercharacter;
    Console.SetCursorPosition(playerlocation.x, playerlocation.y + 2); 
        Console.Write(playercharacter);

        continue;
    }
    else if (key == ConsoleKey.LeftArrow)
    {
        if (Collision(grid, new (playerlocation.x-1, playerlocation.y)))
        {
            playerlocation.x = playermovement(-1, playerlocation.x);
            grid[playerlocation.y, playerlocation.x] = playercharacter; 
            Console.SetCursorPosition(playerlocation.x, playerlocation.y + 2); 
            Console.Write(playercharacter);
        }
        continue;
    }
    else if (key == ConsoleKey.UpArrow)
    {
        if (Collision(grid, new (playerlocation.x, playerlocation.y-1)))
        {
            playerlocation.y = playermovement(-1, playerlocation.y);
            grid[playerlocation.y, playerlocation.x] = playercharacter;
            Console.SetCursorPosition(playerlocation.x, playerlocation.y + 2); 
            Console.Write(playercharacter);
        }
        continue;
    }
    else if (key == ConsoleKey.DownArrow)
    {
        if (Collision(grid, new (playerlocation.x, playerlocation.y+1)))
        {
            playerlocation.y = playermovement(1, playerlocation.y);
            grid[playerlocation.y, playerlocation.x] = playercharacter;
            Console.SetCursorPosition(playerlocation.x, playerlocation.y + 2);  
            Console.Write(playercharacter);
        }
        continue;
    }
    else Console.Write(playercharacter);


} while (true);

bool Collision(char[,] grid, (int x, int y) location)
{
    if (location.x <0 || location.y < 0 || grid[location.y, location.x] == '*') return false;
    else return true;
}

int playermovement(int movement, int location)
{
    grid[playerlocation.y, playerlocation.x] = ' ';
    location += movement;
    return location;
}
void DrawGrid()
{    
    Console.Clear();
    Console.WriteLine("Welcome to the Maze! You will use your arrow keys to navigate the maze.");
    Console.WriteLine();
    for (int i = 0; i < maprows.Length; i++)
    {
        for (int j = 0; j < maprows[0].Length; j++)
        {
            Console.Write(grid[i,j]);
        }
        Console.WriteLine();
    }
}