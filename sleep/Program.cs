using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace sleep
{
    class sleep
    {
        internal void Method()
        {
            for(int i=0;i<10;i++)
            {
                Console.WriteLine(Thread.CurrentThread.Name + "is going to sleep");
                Thread.Sleep(new TimeSpan(0, 0, 10));
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            sleep s = new sleep();
            ThreadStart tstart = new ThreadStart(s.Method);
            Thread thr = new Thread(tstart);
            thr.Name = "Kalyan";
            thr.Start();
            Thread thr1 = new Thread(tstart);
            thr1.Name = "Ramu";
            thr1.Start();


        }
    }
}
