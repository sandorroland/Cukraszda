using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cukraszda.Models
{
    public class Cake
    {
        public string Name { get;private set; }
        public int Price { get;private set; }

        public Cake(string row) 
        {
            string[] temp = row.Split(';');
            Name = temp[0];
            Price = int.Parse(temp[1]);
        }
    }
}
