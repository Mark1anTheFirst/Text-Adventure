using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure
{
    internal class Command
    {
        /// <summary>
        /// Class, die verantwoodelijk voor het uitvoeren van commando's is.
        /// </summary>
        /// <param name="pProgram"></param>
        public Command(Program pProgram)
        {
            program = pProgram;
            foreach (string cmd in commands)
            {
                commandList.Add(cmd);
            }
        }
        Program program;
        public List<string> commandList = new List<string>();
        string[] commands = File.ReadAllLines("CommandList.txt");
        /// <summary>
        /// Neemt een Item en voegt die toe aan inveentory.
        /// </summary>
        /// <param name="pItemName">naam van Item</param>
        void PickUpItem(string pItemName)
        {
            if (program.inventory.possibleItems.Contains(pItemName))
            {
                bool isDubbed = false;
                foreach (Item i in program.inventory.items)
                {
                    if (i.name == pItemName)
                    {
                        isDubbed = true;
                    }
                }
                if (isDubbed)
                {
                    Console.WriteLine($"{pItemName} is already in your inventory");
                }
                else
                {
                    program.inventory.AddItem(pItemName);
                }
            }
            else
            {
                Console.WriteLine($"There is no item such as {pItemName}");
            }
        }
        /// <summary>
        /// Laat speler locatie zien.
        /// </summary>
        /// <param name="pLocation">naam van een locatie</param>
        public void Examine(Location pLocation)
        {
            if (pLocation.isDisplayable)
            {
                Console.Clear();
                for (int i = 0; i < 40; i++)
                {
                    Console.Write("-");
                }
                Console.WriteLine();
                Console.WriteLine(pLocation.AsciiArt);
                Console.WriteLine(pLocation.description);
            }
            else
            {
                Console.WriteLine("There is nothing to examine.");
            }
        }
        /// <summary>
        /// Verandert playerIsTied naar false.
        /// </summary>
        public void SawChain()
        {
            bool isMatched = false;
            foreach (Item item in program.inventory.items)
            {
                if (item.name == "fretsaw")
                {
                    isMatched = true;
                }
            }
            if (isMatched)
            {
                program.inventory.RemoveItem("fretsaw");
                program.PlayerIsTied = false;
                Console.WriteLine("You have successfully sawed the chain.");
            }
            else
            {
                Console.WriteLine("I have nothing with which i could do this.");
            }
        }
        /// <summary>
        /// Laat de speler een item gebruiken
        /// </summary>
        /// <param name="pItem">naam van Item</param>
        /// <param name="pLocation">Locatie</param>
        public void Use(string pItem, Location pLocation)
        {
            if (program.inventory.items.Contains(program.inventory.ItemFinder(pItem)))
            {
                switch (pItem)
                {
                    case "picklock":
                        if(pLocation.name == "jail door")
                        {
                            Console.WriteLine($"You have used {pItem}");
                            program.MapFinder("Hall").isLocked = false;
                            Console.WriteLine("The door is opened.");
                            program.inventory.RemoveItem(pItem);
                        }
                        else
                        {
                            Console.WriteLine($"I can't use {pItem} here.");
                        }
                        break;
                    case "bulb":
                        if (pLocation.name == "place for bulb")
                        {
                            Console.WriteLine($"You have used {pItem}");
                            pLocation.isUsed = true;
                            program.inventory.RemoveItem(pItem);
                            Console.WriteLine("The bulb is ready. I only need to turn on the light now.");

                        }
                        else
                        {
                            Console.WriteLine($"I can't use {pItem} here.");
                        }
                        break;
                    case "key":
                        if (pLocation.name == "electrical panel")
                        {
                            Console.WriteLine("I have unlocked electrical panel.");
                            program.inventory.RemoveItem(pItem);
                            pLocation.isUsed = true;

                        }
                        else
                        {
                            Console.WriteLine($"I can't use {pItem} here.");
                        }
                        break;
                    case "fuse":
                        if (pLocation.name == "electrical panel")
                        {
                            if (pLocation.isUsed)
                            {
                                Console.WriteLine("I have restored the power suply. Now I can use some devices.");
                                program.inventory.RemoveItem(pItem);
                                program.electricityIsOn = true;
                            }
                            else
                            {
                                Console.WriteLine("Electric panel is locked.");
                            }

                        }
                        else
                        {
                            Console.WriteLine($"I can't use {pItem} here.");
                        }
                        break;
                    case "ink ribbon":
                        if (pLocation.name == "typewriter")
                        {
                            program.inventory.RemoveItem(pItem);
                            string typewriterMessage = "[Document Title: 'Confession']\n\n" +
    "(The typewriter hums to life as you insert the ink ribbon. The keys clatter, moving on their own, forming a message...)\n\n" +
    "'If you are reading this, it means you’ve decided to face the truth, no matter how painful. My name—your name—is Mike, and I was once an officer of this prison. The choices I made led to this moment, and though I cannot undo them, I hope this letter gives you clarity.'\n\n" +
    "'The guilt is unbearable, but I had no other choice. That night, everything changed. It wasn’t supposed to go this far. We were chasing rumors—stories of something dangerous hidden deep within the prison walls. But the rumors were true. I found it. And in doing so, I unleashed something I couldn’t control.'\n\n" +
    "'I begged my colleague to lock me away, to erase the memories of what I had done. The amnesia potion was my escape—my chance to forget what I could no longer bear to remember. But the truth has a way of finding its way back.'\n\n" +
    "'There is more, but you must piece it together. Follow the traces of the past, and you will uncover everything. The answer lies beyond the door I swore to keep locked... until now.'\n\n" +
    "(The typewriter falls silent, the document ending abruptly as if waiting for you to act.)";

                            Console.WriteLine(typewriterMessage);
                            program.riddleCounter++;
                        }
                        else
                        {
                            Console.WriteLine($"I can't use {pItem} here.");
                        }
                        break;
                    case "dry matches":
                        if (pLocation.name == "note 4")
                        {
                            pLocation.isUsed = true;
                            Console.WriteLine("As you hold the paper closer, a faint warmth begins to radiate from it, almost imperceptible at first. Slowly, words start to form in delicate, shimmering strokes, as if the ink is being revealed by an unseen hand.\nThe once-blank surface now displays a message, the letters emerging from the paper like a hidden secret coming to light.");
                            program.inventory.RemoveItem(pItem);
                        }
                        else
                        {
                            Console.WriteLine($"I can't use {pItem} here.");
                        }
                        break;
                }
            }
            else
            {
                Console.WriteLine($"I can't find {pItem} in my inventory.");
            }
        }
        /// <summary>
        /// laat de speler terminal gebruiken.
        /// </summary>
        void UseTerminal()
        {
            string input;
            Console.Write("Password: ");
            input = Console.ReadLine();
            if (input == program.password)
            {
                Console.WriteLine("Correct. Opening the door...");
                program.MapFinder("Officer's Room").isLocked = false;

            }
            else
            {
                Console.WriteLine("Incorrect password.");
            }
        }
        /// <summary>
        /// Start het invoer van een commando.
        /// </summary>
        /// <param name="pLocation">Locatie</param>
        public void StartCommand(Location pLocation)
        {
            bool exit = false;
            while (!exit)
            {
                exit = true;
                for (int i = 0; i < 40; i++)
                {
                    Console.Write('-');
                }
                Console.WriteLine();
                Console.Write("Command:");
                string input = Console.ReadLine().ToLower();
                switch (input)
                {
                    case string s when s.StartsWith("pick up"):
                        string item = s.Substring(8);
                        if (item == pLocation.itemInside)
                        {
                            PickUpItem(item);
                        }
                        else
                        {
                            Console.WriteLine($"I can't find any {item} here.");
                        }
                        break;
                    case "examine":
                        pLocation.isExamining = true;
                        Examine(pLocation);
                        StartCommand(pLocation);
                        pLocation.isExamining = false;
                        break;
                    case string s when s.StartsWith("use "):
                        item = s.Substring(4);
                        Use(item, pLocation);
                        break;
                    case "read":
                        switch (pLocation.name)
                        {
                            case "note 1":
                                Console.WriteLine("Add and grow, watch numbers take flight,\nThe next in the sequence will come to light.\n1, 1, 2, 3, 5...");
                                break;
                            case "note 3":
                                if (program.lightIsOn)
                                {
                                    Console.WriteLine($"Now I can see something on this wall. Looks like it's number {program.GetRiddleNum()}");
                                }
                                else
                                {
                                    Console.WriteLine("I can't see anything, it's too dark here.");
                                }
                                break;
                            case "note 4":
                                if (program.LocationFinder("note 4").isUsed)
                                {
                                    Console.WriteLine("In a place where memories fade,\nFour steps once were carefully laid.\nNow lost to time, but still they stand,\nThe key to what’s left in this forsaken land.");
                                }
                                break;
                            case "table":
                                Console.WriteLine("To Myself,\nJanuary 17th, 2025\n\nIf you’re reading this, then it means I’ve done it—I’ve taken the potion. I’ve chosen to forget.\n\nYou probably don’t remember why, and maybe that’s for the best. The past is gone, erased like a shadow at dawn. But whatever happened, it’s clear to me now that I couldn't live with it. I couldn’t carry that weight anymore. So, here I am, starting fresh. You’ll have no memory of who I was, but I have to believe there’s still something worth saving in this new version of me.\r\n\r\nI don’t know what’s ahead. I don’t know who I was or what I did, but I’ve made a promise to myself: to find peace, whatever it takes. To rebuild and maybe—just maybe—to learn from whatever mistakes I made, even if I never truly know what they were.\r\n\r\nThis is my second chance. It has to be.\n\n- Me");
                                program.riddleCounter++;
                                break;
                            case "docs":
                                Console.WriteLine("Confidential Report\nPrisoner Identification: Subject X\nDate: 17th of January, 2025\nPrepared by: Warden E. Blackwell\n\nOfficer Markian was once a trusted member of this facility's security team. However, a series of troubling events led to a catastrophic incident where a group of prisoners was brutally killed during a failed escape attempt. His actions, inexplicable and devastating, left him with no choice but to request the unthinkable: to be locked in a cell and given an amnesia potion to erase his memories.\r\n\r\nThe request was granted swiftly, and Officer Markian was isolated, his past wiped away. The reason for this drastic decision remains unclear, but it is evident that he sought to escape the horrors of what he had done.");
                                program.riddleCounter++;
                                break;
                                default:
                                Console.WriteLine("There is nothing to read here.");
                                break;
                        }
                        break;
                    case "exit":
                        exit = true;
                        break;
                    case "saw the chain":
                        SawChain();
                        break;
                    case "turn on the light":
                        if (pLocation.name == "switch")
                        {
                            if (program.electricityIsOn)
                            {
                                if (program.LocationFinder("place for bulb").isUsed)
                                {
                                    program.lightIsOn = true;
                                    Console.WriteLine("The light is on. Maybe, now I can see something, I've missed before.");
                                }
                                else
                                {
                                    Console.WriteLine("Hey, why does switch not work? I should definetely look at sourse of light first.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("I haven't turned the elecrticity yet");
                            }
                        }
                        break;
                    case "enter the password":
                        UseTerminal();
                        break;
                    case "turn on the oven":
                        if (pLocation.name == "oven")
                        {
                            if (program.electricityIsOn)
                            {
                                if (program.inventory.items.Contains(program.inventory.ItemFinder("wet matches")))
                                {
                                    Console.WriteLine("I turned the oven and placed wet matches for 5 minutes to dry.");
                                    Thread.Sleep(1000);
                                    program.inventory.RemoveItem("wet matches");
                                    program.inventory.AddItem("dry matches");
                                    Console.WriteLine("Now I can use matches.");
                                }
                                else
                                {
                                    Console.WriteLine("There's no need to do this now.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("I haven't turned the electricity yet");
                            }
                        }
                        break;
                    case "drink":
                        if (pLocation.name == "potion")
                        {
                            program.riddleCounter++;                         
                            Console.WriteLine("The room is dimly lit, but a faint glow emanates from a small vial resting on a wooden table. You pick it up instinctively, a strange sense of familiarity flooding your mind. The note beside it reads: “A sip can restore what you’ve lost, but what of the cost?”\r\n\r\nYou hesitate, the words echoing in your thoughts. Something inside you knows you’ve made this decision before. The potion burns as it slides down your throat. Instantly, flashes of fragmented memories flood your senses.\r\n\r\n“You... You are the one who decided to forget,” a voice whispers, a shadowy figure fading in and out of focus. \"Why did you choose to lose it all?\"\r\n\r\nImages blur—faces you once knew, places you’ve visited. A faint vision of a dark corridor, a hidden door, and a dangerous truth you buried deep within your mind. You can almost hear the creak of a heavy door opening...");
                        }
                        break;
                    case "move wardrobe":
                        if (pLocation.name == "wardrobe")
                        {
                            Console.WriteLine("You moved the wardrobe.\nThere was something behind. Looks like it's a secret door...");
                            program.needUpdate = true;
                            program.MapFinder("Medical Center").isLocked = false;
                            return;
                        }
                        break;
                    case "hug leaf sheep slug":
                        if (pLocation.name == "slak")
                        {
                            if (!pLocation.isEmpty)
                            {
                                Console.WriteLine("The Leaf Sheep Slug was very glad, and as a token of gratitude gifted to you a fuse");
                                program.inventory.AddItem(pLocation.itemInside);
                                pLocation.isEmpty = true;
                            }
                            else
                            {
                                Console.WriteLine("You have already done everything you needed here");
                            }
                        }
                        break;
                    case "open the closet":
                        Console.WriteLine("You open the closet door, revealing its cluttered contents. Amidst the forgotten items, your eyes catch the gleam of something small and metallic.\nReaching in, you pull out a key—its shape familiar, fitting the lock of the electrical panel.");
                        program.inventory.AddItem(pLocation.itemInside);
                        break;
                    default:
                        Console.WriteLine("Undefied command. Check your input properly and try again.");
                        Console.ReadKey();
                        exit = false;
                        break;
                }
            }
        }
    }
}
