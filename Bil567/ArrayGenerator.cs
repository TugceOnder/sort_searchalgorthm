using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tugce_Onder_Bil567
{
 

    public static class ArrayGenerator
    {
        private static int[] _originalArray;

        public static int[] GetArray(int size)
        {
            if (_originalArray == null || _originalArray.Length != size)
            {
                _originalArray = new int[size];
                Random random = new Random();
                for (int i = 0; i < size; i++)
                    _originalArray[i] = random.Next(0, 10000);
            }

            return (int[])_originalArray.Clone(); // Kopyasını döner
        }
    }

}
