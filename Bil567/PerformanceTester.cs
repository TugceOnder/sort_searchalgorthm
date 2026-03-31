using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tugce_Onder_Bil567.search_algoritm;
using Tugce_Onder_Bil567.sort_algoritmalar;

namespace Tugce_Onder_Bil567
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;

    namespace Tugce_Onder_Bil567
    {
        public class PerformanceResult
        {
            public string Algorithm { get; set; }
            public long TimeMs { get; set; }
        }

        public class PerformanceTester
        {
            public static List<PerformanceResult> Results = new();

            public static void RunSelectedAlgorithms(int n)
            {
                Results.Clear();

                int[] originalArray = ArrayGenerator.GetArray(n);

                Console.WriteLine($"\nDizi boyutu: {n}");
                Console.WriteLine(new string('-', 40));

                TestSort("Merge Sort", arr => MergeSort.Sort(arr, 0, arr.Length - 1), originalArray);
                TestSort("Heap Sort", HeapSort.Sort, originalArray);
                TestSort("Quick Sort", arr => QuickSort.Sort(arr, 0, arr.Length - 1), originalArray);
                TestSort("Selection Sort", SelectionSort.Sort, originalArray);

                // Arama algoritmaları için sıralı dizi gerekiyor
                int[] sortedArray = (int[])originalArray.Clone();
                Array.Sort(sortedArray);

                Console.WriteLine("\nArama Algoritmaları (-1 aranıyor):");
                TestSearch("Binary Search", BinarySearch.Search, sortedArray, -1);
                TestSearch("Exponential Search", ExponentialSearch.Search, sortedArray, -1);
            }

            private static void TestSort(string name, Action<int[]> sortMethod, int[] originalArray)
            {
                int[] array = (int[])originalArray.Clone();
                Stopwatch sw = Stopwatch.StartNew();
                sortMethod(array);
                sw.Stop();

                long ms = sw.ElapsedMilliseconds;
                Console.WriteLine($"{name,-20} Süre: {ms,6} ms");

                Results.Add(new PerformanceResult { Algorithm = name, TimeMs = ms });
            }

            private static void TestSearch(string name, Func<int[], int, int> searchMethod, int[] array, int target)
            {
                Stopwatch sw = Stopwatch.StartNew();
                int result = searchMethod(array, target);
                sw.Stop();

                long ticks = sw.ElapsedTicks;
                Console.WriteLine($"{name,-20} Süre: {ticks,8} ticks | Sonuç: {(result == -1 ? "Bulunamadı" : $"Index {result}")}");

                Results.Add(new PerformanceResult { Algorithm = name, TimeMs = ticks });
            }
        }
    }


}
