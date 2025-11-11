using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;

namespace Text_Adventure
{
    internal class Menu
    {
        //Menu class constructor;
        public Menu() {
            //class, die media kan spelen;
            SoundPlayer player = new SoundPlayer("background_menu.wav");
            //speelt een audio bestand in lusvormige cyclus;
            player.PlayLooping();
        }

        public bool isExit = false;
        int index = 0;
        string logo = File.ReadAllText("Logo.txt");
        //de lijst met menu opties;
        List<string> options = new List<string>();
        public bool menuIsDisplaying = true;
        /// <summary>
        /// Creert een menu.
        /// </summary>
        public void CreateMenu()
        {
            options.Add("Start");
            options.Add("Controls");
            options.Add("Exit");
        }
        /// <summary>
        /// Methode, die input van een speler checkt en menu updatet.
        /// </summary>
        public void UpdateMenu()
        {
            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    index--;
                    break;
                case ConsoleKey.DownArrow:
                    index++;
                    break;
                case ConsoleKey.Enter:
                    switch (index)
                    {
                        case 0:
                            menuIsDisplaying = false;
                            break;
                        case 1:
                            Controls();
                            break;
                        case 2:
                            bool choiceIsMade = false;
                            while (!choiceIsMade)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Are you sure you want to exit the game?\nYes/No");
                                string input = Console.ReadLine().ToLower();
                                if (input == "yes")
                                {
                                    Environment.Exit(0);
                                }
                                else if (input == "no")
                                {
                                    choiceIsMade = true;
                                }
                                else
                                {
                                    Console.WriteLine("Wrong Input");
                                }
                            }
                            break;
                    }

                    break;
            }
            if (index > options.Count - 1)
            {
                index = 0;
            }
            else if (index < 0)
            {
                index = options.Count - 1;
            }
        }
        /// <summary>
        /// Print de game menu uit.
        /// </summary>
        public void DisplayMenu()
        {
            Console.Clear();
            Console.ForegroundColor= ConsoleColor.Yellow;
            Console.WriteLine("\t\tMENU");
            Console.ResetColor();
            for (int i = 0; i < options.Count; i++)
            {
                if (i == index)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($">{options[i]}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine(options[i]);
                }
            }
        }
        /// <summary>
        /// Print een logo van een spel uit;
        /// </summary>
        public void DisplayLogo()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(logo);
            Console.ReadKey(true);
            Console.Clear();
            Console.ResetColor();
        }
        /// <summary>
        /// Print uit alle controls en commands.
        /// </summary>
        public void Controls()
        {
            bool isExit = false;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("--------------CONTROLS--------------");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nKeys:\n");
            Console.ResetColor();
            Console.WriteLine("W -> Up\nA -> Left\nS -> Down\nD -> Right\nTab -> Inventory\nE -> Interact");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nCommand List:\n");
            Console.ResetColor();
            Console.WriteLine("1.pick up (item);\n2. exit\n3. examine\n4. use(item)\n5. read\n6. saw the (item)\n7. turn on the (object)\n8. drink\n9. move (object)\n10. hug (object)\n11. open the (object)\n12. enter the password\n\nPress \"Esc\" to exit to Main Menu");
            while (!isExit)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Escape)
                {
                    isExit = true;
                }
            }
        }

    }
}
