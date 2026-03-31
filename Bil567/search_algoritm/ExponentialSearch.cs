using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tugce_Onder_Bil567.search_algoritm
{
    public static class ExponentialSearch
    {
        public static int Search(int[] array, int target)
        {
            if (array[0] == target)
                return 0;

            int i = 1;
            while (i < array.Length && array[i] <= target)
                i *= 2;

            return BinarySearchHelper(array, i / 2, Math.Min(i, array.Length - 1), target);
        }

        private static int BinarySearchHelper(int[] array, int left, int right, int target)
        {
            while (left <= right)
            {
                int mid = (left + right) / 2;
                if (array[mid] == target)
                    return mid;
                if (array[mid] < target)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }
    }

}
