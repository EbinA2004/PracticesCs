
using bestPratices;
using System;
using System.Threading.Tasks;



public class Class1
{
    public static void Main(String[] args)
    {
        practices p = new practices();

        // 4) use region tags to hide code and which make code looks clean.

        /*#region // this code contains demo1 and demo2 initalization

        p.demo1();

        p.demo2("india", "america", "australia", "englang");
        p.demo2();

        #endregion*/

        // p.add();


        taskClass tc = new taskClass();

        // older way to do threads

        /*Thread t1 = new Thread(tc.demo1);
        t1.Start();
        Thread t2 = new Thread(tc.demo2);
        t2.Start();*/

        Task.Run(() => { tc.demo1(); });
        Task.Run(() => { tc.demo2(); });
        Console.Read();
    }
}