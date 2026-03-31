using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

using Bil567;
using Tugce_Onder_Bil567.Tugce_Onder_Bil567;

namespace Bil567
{
    class Program
    {
        static void Main()
        {


            Console.Write(" N =  1000 ");
            PerformanceTester.RunSelectedAlgorithms(1000);
            Console.Write(" N =  10000 ");

            PerformanceTester.RunSelectedAlgorithms(10000);

            Console.Write(" N =  100000 ");
            PerformanceTester.RunSelectedAlgorithms(100000);


            Console.Write(" N =  1000000 ");
            PerformanceTester.RunSelectedAlgorithms(1000000);

        }
    }
}



