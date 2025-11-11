using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure
{
    internal class Map
    {
        /// <summary>
        /// Aanmaakt een Map object
        /// </summary>
        /// <param name="pName">naam van een map</param>
        /// <param name="pAscii">ascii art</param>
        /// <param name="pProgram">het programma, waar de map moet inzitten</param>
        public Map(string pName, string pAscii, Program pProgram) { 
            program = pProgram;
            name = pName;
            ascii = pAscii;
            main = new Main_Character(program, this);
            if (name == "Player's Cell")
            {
                main.pos_x = 9;
                main.pos_y = 16;
                main.StartPointX = 9;
                main.StartPointY = 16;
            }
        }
        public bool isLocked = false;
        public string[] lockedMapsList = {"Hall", "Medical Center", "Officer's Room"};
        Program program;
        Main_Character main;
        Location location = new Location();
        public string comingMap;
        public bool isLeft = false;
        public char[,] temporaryMap;
        public string ascii;
        public string name;
        public char[,] mapPlayable;
        //de rij met alle obstakel charakters;
        char[] obstacle = { '|', '-', '=','T','[',']'};
        //de rij met alle deur charakters;
        char[] doors = { 'M', 'H','1','2','C','D','W','O' };
        /// <summary>
        /// Past een map aan;
        /// </summary>
        public void CreateMap() 
        {
            string[] mapLines = ascii.Split('\n');
            int rows = mapLines.Length;
            int cols = mapLines[0].Length;
            char[,] grid = new char[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    grid[i, j] = mapLines[i][j];
                }
            }
            mapPlayable = grid;
        }
        /// <summary>
        /// Update een map.
        /// </summary>
        /// <exception cref="Exception"></exception>
        public void UpdateMap()
        {
            if (mapPlayable == null)
            {
                throw new Exception("Map not initialized. Ensure UpdateMap has been called before WallChecker.");
            }
            temporaryMap = (char[,])mapPlayable.Clone();
            main.Move();
            comingMap = MapDetector(main.pos_x, main.pos_y);
            temporaryMap[main.pos_x, main.pos_y] = main.sign;
        }
        /// <summary>
        /// Print een map uit.
        /// </summary>
        public void DisplayMap() {
            Console.Clear();
            for (int i = 0; i < temporaryMap.GetLength(0); i++)
            {
                for(int j = 0; j < temporaryMap.GetLength(1); j++)
                {
                    Console.Write(temporaryMap[i,j]);
                }
                Console.WriteLine();
            }
        }
        /// <summary>
        /// Checkt of er geen obstakels zijn op de komende positie.
        /// </summary>
        /// <param name="pPos_x">speler positie x</param>
        /// <param name="pPos_y">speler positie y</param>
        /// <returns></returns>
        public bool WallChecker(int pPos_x, int pPos_y)
        {
            if (pPos_x < 0 || pPos_x >= temporaryMap.GetLength(0) ||
                pPos_y < 0 || pPos_y >= temporaryMap.GetLength(1))
            {
                return true;
            }
            return obstacle.Contains(temporaryMap[pPos_x, pPos_y]);
        }
        /// <summary>
        /// Checkt of er deur karakter op de komende positie is.
        /// </summary>
        /// <param name="pPos_x">speler positie x<param</>
        /// <param name="pPos_y">speler positie y</param>
        /// <returns></returns>
        public bool DoorChecker(int pPos_x, int pPos_y)
        {
            return doors.Contains(temporaryMap[pPos_x, pPos_y]);
        }
        /// <summary>
        /// Checkt de komende positie van een speler en vergelijkt het met karakter, die map er heeft. 
        /// </summary>
        /// <param name="pPos_x">speler positie x</param>
        /// <param name="pPos_y">speler positie y</param>
        /// <returns>De naam van een map</returns>
        public string MapDetector(int pPos_x, int pPos_y)
        {
            string output = "Player's Cell";
            if (DoorChecker(pPos_x, pPos_y))
            {
                switch (temporaryMap[pPos_x, pPos_y])
                {
                    case 'C':
                        output = "Player's Cell";
                        break;
                    case 'H':
                        output = "Hall";
                        break;
                    case 'D':
                        output = "Dining Room";
                        break;
                    case 'O':
                        output = "Officer's Room";
                        break;
                    case 'M':
                        output = "Medical Center";
                        break;
                    case '1':
                        output = "Watch Tower (Level 1)";
                        break;
                    case 'W':
                        output = "Watch Tower (Level 1)";
                        break;
                    case '2':
                        output = "Watch Tower (Level 2)";
                        break;
                }
            }
            return output;
        }
        /// <summary>
        /// Checkt wat voor locatie moet gebruikt gaan worden;
        /// </summary>
        /// <param name="pPos_x">speler positie x</param>
        /// <param name="pPos_y">speler positie y</param>
        /// <returns></returns>
        public bool LocationChecker(int pPos_x, int pPos_y)
        {
            return location.sign == temporaryMap[pPos_x, pPos_y];
        }
        /// <summary>
        /// Neemt een x en y positie en retourneert het.
        /// </summary>
        /// <returns>Speler positie</returns>
        public int[] GetMainCharacterPosition()
        {
            int[] result = {main.pos_x, main.pos_y};
            return result;
        } 
    }
}
