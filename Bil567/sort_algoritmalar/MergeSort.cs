using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tugce_Onder_Bil567.sort_algoritmalar
{
    public static class MergeSort
    {
        public static void Sort(int[] array, int left, int right)
        {
            if (left < right)
            {
                int mid = (left + right) / 2;
                Sort(array, left, mid);
                Sort(array, mid + 1, right);
                Merge(array, left, mid, right);
            }
        }

        private static void Merge(int[] array, int left, int mid, int right)
        {
            int[] leftArr = array[left..(mid + 1)];
            int[] rightArr = array[(mid + 1)..(right + 1)];

            int i = 0, j = 0, k = left;

            while (i < leftArr.Length && j < rightArr.Length)
            {
                if (leftArr[i] <= rightArr[j])
                    array[k++] = leftArr[i++];
                else
                    array[k++] = rightArr[j++];
            }

            while (i < leftArr.Length)
                array[k++] = leftArr[i++];

            while (j < rightArr.Length)
                array[k++] = rightArr[j++];
        }
    }

}
