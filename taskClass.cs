using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bestPratices
{
    internal class taskClass
    {

        public void demo1()
        {
            for (int i = 0; i <= 10; i++)
                Console.WriteLine("Method 1 called " + i);
            Thread.Sleep(1000);
        }

        public void demo2()
        {
            for (int i = 0; i <= 10; i++)
                Console.WriteLine("Method 2 called " + i);
            Thread.Sleep(1000);
        }

        MyClass m = new MyClass();
        int n = m.num;

    }

    class MyClass
    {
        int num;
    }

    interface mn
    {
        public static void str(string s);
    }
}
