using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Hello
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("what is your name");
            String name = Console.ReadLine();
            Console.WriteLine("How old are you");
            String age = Console.ReadLine();
            Console.WriteLine($"Hello {name}! you are {age}year old.");


        }
    }
}