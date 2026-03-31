using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tugce_Onder_Bil567.search_algoritm
{
    using System;

    public static class JumpSearch
    {
        public static int Search(int[] arr, int x)
        {
            int n = arr.Length;
            int step = (int)Math.Floor(Math.Sqrt(n));

            int prev = 0;
            while (arr[Math.Min(step, n) - 1] < x)
            {
                prev = step;
                step += (int)Math.Floor(Math.Sqrt(n));
                if (prev >= n) return -1;
            }

            while (arr[prev] < x)
            {
                prev++;
                if (prev == Math.Min(step, n)) return -1;
            }

            return (arr[prev] == x) ? prev : -1;
        }
    }

}
