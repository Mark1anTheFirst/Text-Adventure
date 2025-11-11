using System.Numerics;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Timers;
using System.ComponentModel.Design;

namespace Text_Adventure
{
    internal class Program
    {
        //De list waar alle maps worden opgeslagen;
        List<Map> maps = new List<Map>();
        //De list waar all Location objects worden gecreerd; 
        public List<Location> locations = JsonSerializer.Deserialize<List<Location>>(File.ReadAllText("LocationsConfig.json"));

        Dictionary<string, string> initializedItems = new Dictionary<string, string>();

        Menu menu = new Menu();
        //object,die de huidige map representeert;
        public Map current;
        //laat zien of current map een update nodig heeft;
        public bool needUpdate = false;
        //object,die de huidige map representeert;
        public Map next;
        //laat zien de status van electriciteit in het spel;
        public bool electricityIsOn = false;
        //wordt gebruikt om te laten zien of de licht aan is;
        public bool lightIsOn = false;
        //variabel met een wachtwoord voor de Terminal;
        public string password;
        //variabel, waar een willenkeurige getal wordt opgeslagen(van 0 tot 10);
        int num;
        //checkt het antaal opgeloste raadsels; 
        public int riddleCounter;
        //laat checken of de speler vastverbonden is;
        public bool PlayerIsTied = true;
        //laat zien of de speler ontsnapt is;
        public bool playerIsEscaped = false;
        //het creeren van een nieuwe inventory object;
        public Inventory inventory = new Inventory();
        //het woordenboek met alle maps Ascii Arts genaamd;
        public Dictionary<string, string> mapsAscii;

        /// <summary>
        /// Methode, waar de hele applicatie begint te werken.
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            //het aanmaken van een nieuwe Program object;
            Program program = new Program();
            //het oproepen van een Start metode;
            program.Start();
        }
        /// <summary>
        /// Wordt een lichaam van de hele applicatie. 
        /// </summary>
        void Start()
        {
            //het aanmaken van een nieuwe Random object(retourneert een willenkeurige getal tot 10);
            Random rnd = new Random();
            num = rnd.Next(10);
            password = "80" + num.ToString() + "4";
            //uitvoert de code voor elke element in de list(geeft een waarde aan elke element);
            foreach (Location l in locations)
            {
                l.InitializeLocations();
            }
            foreach (KeyValuePair<string, string> it in initializedItems)
            {
                Console.WriteLine("{0}", it.Key);
            }
            string currentMap = "Player's Cell";
            string nextMap = "Hall";
            //verdeelt txt bestand naar lines;
            string[] lines = File.ReadAllLines("Maps.txt");

            mapsAscii = SplitMaps(lines);

            foreach (KeyValuePair<string, string> el in mapsAscii)
            {
                Map m = new Map(el.Key, el.Value, this);
                //checkt of de map naam in lijst zit om het te locken;
                if (m.lockedMapsList.Contains(m.name))
                {
                    m.isLocked = true;
                }
                //voegt een map in de lijst toe;
                maps.Add(m);
            }

            next = MapFinder(nextMap);
            current = MapFinder(currentMap);
            //print de game logo uit;
            menu.DisplayLogo();
            //creert menu;
            menu.CreateMenu();
            while (menu.menuIsDisplaying)
            {
                menu.UpdateMenu();
                menu.DisplayMenu();
            }
            //het aanroepen van een methode;
            Intro();
            //voert de code totdat de speler ontsnapt;
            while (!playerIsEscaped)
            {
                //het aanmaken van een mapstructuur voor huidige map;
                current.CreateMap();
                //voert de code totdat de speler een map verlaat;
                while (!current.isLeft)
                {
                    //checkt of de speler ontsnapt en breekt de loop;
                    if (playerIsEscaped)
                    {
                        break;
                    }
                    //checkt of map geupdate moet worden;
                    if (needUpdate)
                    {
                        //het map ascii herschrijven;
                        current.ascii = mapsAscii["Dining Room (updated)"];
                        needUpdate = false;
                        current.CreateMap();
                    }
                    current.UpdateMap();
                    current.DisplayMap();
                }
                current.isLeft = false;
                current = next;
            }
            Ending();
        }
        /// <summary>
        /// Vindt een Map object bij de map naam.
        /// </summary>
        /// <param name="pMapName"></param>
        /// <returns>Map object met dezelfde naam</returns>
        /// <exception cref="Exception"></exception>
        public Map MapFinder(string pMapName)
        {
            Map output = null;
            foreach (Map i in maps)
            {
                if (i.name == pMapName)
                {
                    output =  i;
                }
            }
            if (output == null)
            {
                throw new Exception($"Map with name '{pMapName}' not found.");
            }
            else
            {
                return output;
            }
        }
        /// <summary>
        /// Verwerkt string array naar een wordenboek met map namen en ascii arts.
        /// </summary>
        /// <param name="pLines"></param>
        /// <returns>Woordenboek met namen en ascii arts</returns>
        public Dictionary <string, string> SplitMaps(string[] pLines)
        {
            string temporaryName = "";
            string temporary = "";
            Dictionary<string, string> shared = new Dictionary<string, string>();
            for (int i = 0; i < pLines.Length; i++)
            {
                if (temporary == "" && temporaryName == "")
                {
                    temporaryName = pLines[i];
                    continue;
                }
                if (string.IsNullOrEmpty(pLines[i]))
                {
                    //niet mijn code;
                    temporary = Regex.Replace(temporary, @"^\s*$\n|\r", string.Empty, RegexOptions.Multiline).TrimEnd();

                    shared.Add(temporaryName, temporary);
                    temporaryName = "";
                    temporary = "";
                    continue;
                }
                temporary += $"{pLines[i]}\n";
            }
            return shared;
        }
        /// <summary>
        /// Vindt een Item object in de lijst bij het naam.
        /// </summary>
        /// <param name="pLocationName">naam van Location</param>
        /// <returns></returns>
        public Location LocationFinder(string pLocationName)
        {
            Location location = new Location();
            foreach (Location l in locations)
            {
                if (l.name == pLocationName)
                {
                    location = l;
                }
            }
            return location;
        }
        /// <summary>
        /// Print een verhaal in de console;
        /// </summary>
        void Intro()
        {
            //maakt de console schoon;
            Console.Clear();
            Console.WriteLine("Darkness. The first thing you feel is the cold bite of metal around your wrist. You open your eyes to see a cracked, filthy ceiling above you. The air is heavy, stale, as if this place has been abandoned for years. Your movements are restricted — a chain keeps you firmly attached to the bed. Your head throbs, your mind blank. Who are you? How did you end up here?\r\n\r\nThe silence is suffocating, broken only by the distant drip of water echoing through the dark chamber. Instinct kicks in: you need to act. Staying here isn’t an option.\r\n\r\nYour goal is clear: find a way to escape before it’s too late and uncover the truth about who you are and why you’re here.");
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns>Willenkeurige gegenereerde getaal, die in num opgeslagen is.</returns>
        public int GetRiddleNum()
        {
            return num;
        }
        /// <summary>
        /// Print een berricht, met het spel einde.
        /// </summary>
        public void Ending()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("-----------------GAME OVER-----------------");
            if (riddleCounter == 4)
            {
                Console.WriteLine("You escaped and found answers.");
            }
            else
            {
                Console.WriteLine("You escaped, but did't revealed the truth");
            }
            Console.ResetColor();
        }
    }
}
