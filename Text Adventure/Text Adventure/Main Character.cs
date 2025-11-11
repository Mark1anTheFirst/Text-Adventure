using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure
{
    internal class Main_Character
    {
        /// <summary>
        /// object, die een speler representeert
        /// </summary>
        /// <param name="pProgram">program, waar Main Character in zit</param>
        /// <param name="pMap">map, waar Main Character in zit</param>
        /// <param name="StartX">Startpositie x</param>
        /// <param name="StartY">Startpositie y</param>
        public Main_Character(Program pProgram, Map pMap, int StartX = 3, int StartY = 3) {
            program = pProgram;
            map = pMap;
            pos_x = StartX;
            pos_y = StartY;
            StartPointX = StartX;
            StartPointY = StartY;
            cmd = new Command(pProgram);
        }
        Program program;
        Map map;
        Command cmd;
        public char sign = '@';
        public int pos_x;
        public int pos_y;
        public int StartPointX;
        public int StartPointY;
        /// <summary>
        /// Neemt een input en beweegt de Main Character;
        /// </summary>
        public void Move()
        {
            int new_x = pos_x;
            int new_y = pos_y;
            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.W:
                    if (!map.WallChecker(pos_x - 1, pos_y))
                    {
                        new_x--;
                    }
                    break;
                case ConsoleKey.S:
                    if (!map.WallChecker(pos_x + 1, pos_y))
                    {
                        new_x++;
                    }
                    break;
                case ConsoleKey.D:
                    if (!map.WallChecker(pos_x, pos_y + 1))
                    {
                        new_y++;
                    }
                    break;
                case ConsoleKey.A:
                    if (!map.WallChecker(pos_x, pos_y - 1))
                    {
                        new_y--;
                    }
                    break;
                case ConsoleKey.E:
                    Interact();
                    return;
                case ConsoleKey.Tab:
                    program.inventory.DisplayInventory();
                    break;
            }
            if (map.temporaryMap[new_x, new_y] == 'E')
            {
                if (program.inventory.items.Contains(program.inventory.ItemFinder("main key")))
                {
                    program.playerIsEscaped = true;
                }
                else
                {
                    Console.WriteLine("The Main Exit is closed. Find the key to escape.");
                    Console.ReadKey(true);
                    new_x = pos_x;
                    new_y = pos_y;
                }
            }
            if (program.PlayerIsTied && (Math.Abs(new_y - StartPointY) >= 8 || Math.Abs(new_x - StartPointX) >= 4))
            {
                Console.WriteLine("I can't go any further with that chain. Maybe there is something i can use to take it off. ");
                Console.ReadKey();
                return;
            }
            if (map.DoorChecker(new_x, new_y))
            {
                string targetMapName = map.MapDetector(new_x, new_y);
                Map targetMap = program.MapFinder(targetMapName);
                if (targetMap.isLocked)
                {
                    Console.WriteLine("The door is closed.");
                    Console.ReadKey();
                    new_x = pos_x;
                    new_y = pos_y;
                    return;
                }
                else
                {

                    map.isLeft = true;
                    program.next = targetMap;
                }
            }
            pos_x = new_x;
            pos_y = new_y;
        }
        /// <summary>
        /// Methode, waarmee je kunt met locaties interacteren.
        /// </summary>
        void Interact()
        { 
                bool matchFound = false;
                foreach (Location l in program.locations) {
                    if (l.mapName == map.name && l.pos_x == pos_x && l.pos_y == pos_y)
                    {
                        matchFound = true;
                        l.isDisplayable = true;
                        cmd.StartCommand(l);
                        break;

                    }
                }
                if (!matchFound)
                {
                    Console.WriteLine("There's nothing to do here");
                }
                Console.ReadKey();
        }
    }
}
