using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProject
{
    class Program
    {
       
        const int MapWidth = 10;
        const int MapHeight = 6;
        const int MaxLogs = 10;
        const int MaxItems = 5;

        static void Main()
        {
            
            char[,] map = new char[MapHeight, MapWidth]
            {
            { '#', '#', '#', '#', '#', '#', '#', '#', '#', '#' },
            { '#', '.', '.', '.', '#', '.', '.', '.', 'S', '#' },
            { '#', '.', '#', '.', '.', '.', '#', '.', '.', '#' },
            { '#', '.', '#', '#', '#', '.', '#', '.', '.', '#' },
            { '#', '.', '.', 'S', '.', '.', '.', '#', '.', '#' },
            { '#', '#', '#', '#', '#', '#', '#', '#', '#', '#' },
            };

            
            string[] logs = new string[MaxLogs];
            int logCount = 0;

            string[] inventory = new string[MaxItems];
            int itemCount = 0;

            int heroX = 1;
            int heroY = 1;

            Console.WriteLine("Команды: идти вверх|вниз|влево|вправо, атаковать скелета, инвентарь, логи, выход");
            Console.ForegroundColor = ConsoleColor.Green;

            bool running = true;
            while (running)
            {
                PrintMap(map, heroX, heroY);
                PrintLogs(logs, logCount);

                Console.Write("> ");
                string input = Console.ReadLine();

                
                if (string.IsNullOrEmpty(input))
                {
                    continue;
                }

                
                string[] parts = input.ToLower().Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

               
                string command = parts[0];

                if (command == "выход")
                {
                    running = false;
                    logCount = AddLog(logs, logCount, "Игра завершена.");
                }
                else if (command == "идти")
                {
                    if (parts.Length < 2)
                    {
                        logCount = AddLog(logs, logCount, "Укажите направление.");
                    }
                    else
                    {
                        Move(map, parts[1], ref heroX, ref heroY, logs, ref logCount);
                    }
                }
                else if (command == "атаковать")
                {
                    if (parts.Length < 2)
                    {
                        logCount = AddLog(logs, logCount, "Кого атаковать?");
                    }
                    else
                    {
                        Attack(map, parts[1], heroX, heroY, inventory, ref itemCount, logs, ref logCount);
                    }
                }
                else if (command == "инвентарь")
                {
                    Console.WriteLine("Инвентарь: " + string.Join(", ", inventory, 0, itemCount));
                }
                else if (command == "логи")
                {
                    PrintLogs(logs, logCount);
                }
                else
                {
                    logCount = AddLog(logs, logCount, "Неизвестная команда: " + command);
                }
            }
        }

       
        static int AddLog(string[] logs, int logCount, string message)
        {
            
            if (logCount >= logs.Length)
            {
               
                for (int i = 1; i < logs.Length; i++)
                {
                    logs[i - 1] = logs[i];
                }
                logCount = logs.Length - 1;
            }
            logs[logCount] = message;
            logCount++;
            return logCount;
        }

        static void PrintLogs(string[] logs, int logCount)
        {
            for (int i = 0; i < logCount; i++) 
            {
                Console.WriteLine("  " + logs[i]);
            }
        }

        
        static void Move(char[,] map, string direction, ref int heroX, ref int heroY, string[] logs, ref int logCount)
        {
            int dx = 0;
            int dy = 0;

            if (direction == "вверх") dy = -1;
            else if (direction == "вниз") dy = 1;
            else if (direction == "влево") dx = -1;
            else if (direction == "вправо") dx = 1;
            else
            {
                logCount = AddLog(logs, logCount, "Неизвестное направление: " + direction);
                return;
            }

            int nextX = heroX + dx;
            int nextY = heroY + dy;

            bool inside = nextX >= 0 && nextX < map.GetLength(1)
                       && nextY >= 0 && nextY < map.GetLength(0);

            if (!inside)
            {
                logCount = AddLog(logs, logCount, "Дальше края карты не пройти!");
                return; 
            }

            if (map[nextY, nextX] == '#')
            {
                logCount = AddLog(logs, logCount, "Впереди стена.");
                return;
            }

            heroX = nextX;
            heroY = nextY;
            logCount = AddLog(logs, logCount, "Герой переместился: " + direction);
        }

        
        static void Attack(char[,] map, string target, int heroX, int heroY, string[] inventory, ref int itemCount, string[] logs, ref int logCount)
        {
            if (target != "скелет")
            {
                logCount = AddLog(logs, logCount, "Вы сражаетесь с воздухом.");
                return;
            }

            
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    int cx = heroX + dx;
                    int cy = heroY + dy;

                    bool inside = cx >= 0 && cx < map.GetLength(1)
                               && cy >= 0 && cy < map.GetLength(0);

                    if (!inside || map[cy, cx] != 'S')
                    {
                        continue;
                    }

                    map[cy, cx] = '.';
                    logCount = AddLog(logs, logCount, "Скелет повержен!");

                    
                    if (itemCount < inventory.Length)
                    {
                        inventory[itemCount] = "кости";
                        itemCount++;
                        logCount = AddLog(logs, logCount, "В инвентарь добавлены кости.");
                    }
                    else
                    {
                        logCount = AddLog(logs, logCount, "Инвентарь полон — кости остались лежать.");
                    }
                    return;
                }
            }

            logCount = AddLog(logs, logCount, "Скелет не рядом с вами.");
        }

        static void PrintMap(char[,] map, int heroX, int heroY)
        {
            Console.WriteLine();

          
            for (int y = 0; y < map.GetLength(0); y++)
            {
                for (int x = 0; x < map.GetLength(1); x++)
                {
                    if (x == heroX && y == heroY)
                    {
                        Console.Write('H');
                    }
                    else
                    {
                        Console.Write(map[y, x]);
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
