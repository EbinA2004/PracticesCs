using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bestPratices
{
    internal class practices
    {
        // 2) use xml command to summarize things
        /// <summary>
        /// demo1 method
        /// </summary>


        // 1) use lambda expression for simple methods
        public void demo1() => Console.WriteLine("Demo1 called");


        // 3) use params key to pass the value directly
        public void demo2(params string[] a)
        {
            Console.WriteLine(a);
        }

        // 5) named parameter


        public void add(int a=10, int b=20)
        {
            Console.WriteLine($"A + B = {a+b}");
        }










    }
}
