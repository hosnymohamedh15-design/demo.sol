using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.userdefine
{
    internal struct mystruct
    {
        //attributes
        public int id;
        //functions
        public void display()
        {
            Console.WriteLine("ID: " + id);
        }
        //properties
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        //events
    }
}
