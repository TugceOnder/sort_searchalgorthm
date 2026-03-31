using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tugce_Onder_Bil567.search_algoritm
{
    public static class LinearSearch
    {
        public static int Search(int[] array, int target)
        {
            for (int i = 0; i < array.Length; i++)
                if (array[i] == target)
                    return i;

            return -1;
        }
    }

}
