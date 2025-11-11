using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure
{
    internal class Item
    {
        /// <summary>
        /// Creert een Item object
        /// </summary>
        /// <param name="pName">naam van een Item object</param>
        public Item(string pName) 
        {
            name = pName;
        }
        public string name;
    }

}
