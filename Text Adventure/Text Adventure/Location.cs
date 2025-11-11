using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure
{
    internal class Location
    {
        /// <summary>
        /// Represeteert een positie op de map, die kun je gebruiken.
        /// </summary>
        public Location() {}
        public char sign = '0';
        public bool isDisplayed = false;
        public bool isExamining = false;
        public bool isUsed = false;
        public bool isEmpty = false;
        public string AsciiArt;
        public bool isDisplayable = false;
        public string name { get; set; }
        public string mapName { get; set; }
        public int pos_x { get; set; }
        public int pos_y { get; set; }
        //Item, die binnen een locatie zit;
        public string itemInside { get; set; }
        public string description { get; set; }
        /// <summary>
        /// Vult de locatie aan met naam en ascii art.
        /// </summary>
        public void InitializeLocations()
        {
            string temporaryNameLocation = "";
            string temporaryLocation = "";
            Dictionary<string, string> locationsData = new Dictionary<string, string>();
            string[] lines = File.ReadAllLines("Locations.txt");
            for (int i = 0; i < lines.Length; i++)
            {
                if (temporaryLocation == "" && temporaryNameLocation == "")
                {
                    temporaryNameLocation = lines[i];
                    continue;
                }
                if (string.IsNullOrEmpty(lines[i]))
                {
                    if (temporaryNameLocation.Contains(name))
                    {
                        AsciiArt = temporaryLocation;
                    }
                    temporaryNameLocation = "";
                    temporaryLocation = "";
                    continue;
                }
                temporaryLocation += $"{lines[i]}\n";
            }
        }
    }
}
