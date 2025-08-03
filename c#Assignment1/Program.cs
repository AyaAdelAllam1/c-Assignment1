using System;

namespace c_Assignment1
{
    // =================== Question 1 ===================
    // Optimized Bubble Sort Using Generics
    public static class Sorter
    {
        public static void BubbleSort<T>(T[] array) where T : IComparable<T>
        {
            bool swapped;
            int n = array.Length;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    if (array[j].CompareTo(array[j + 1]) > 0)
                    {
                        // Swap elements
                        T temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;

                        swapped = true;
                    }
                }

                // If no elements were swapped in this pass, the array is sorted
                if (!swapped)
                    break;
            }
        }
    }

    // =================== Question 2 ===================
    // Generic Range<T> Class with Constraints
    public class Range<T> where T : IComparable<T>
    {
        public T Min { get; private set; }
        public T Max { get; private set; }

        public Range(T min, T max)
        {
            if (min.CompareTo(max) > 0)
                throw new ArgumentException("Min cannot be greater than Max");

            Min = min;
            Max = max;
        }

        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }

        public dynamic Length()
        {
            try
            {
                return (dynamic)Max - (dynamic)Min;
            }
            catch
            {
                throw new InvalidOperationException("Type must support subtraction to calculate length.");
            }
        }
    }

    // =================== Example Usage ===================
    class Program
    {
        static void Main(string[] args)
        {
            // === Test Bubble Sort ===
            int[] numbers = { 5, 2, 9, 1, 3 };
            Sorter.BubbleSort(numbers);
            Console.WriteLine("Sorted Numbers: " + string.Join(", ", numbers));

            // === Test Range<int> ===
            Range<int> intRange = new Range<int>(10, 20);
            Console.WriteLine("15 in range? " + intRange.IsInRange(15)); // True
            Console.WriteLine("Length: " + intRange.Length());           // 10

            // === Test Range<double> ===
            Range<double> doubleRange = new Range<double>(1.5, 4.5);
            Console.WriteLine("3.0 in range? " + doubleRange.IsInRange(3.0)); // True
            Console.WriteLine("Length: " + doubleRange.Length());            // 3.0

            // === Optional: Test Range<DateTime> ===
            Range<DateTime> dateRange = new Range<DateTime>(
                new DateTime(2023, 1, 1),
                new DateTime(2023, 1, 10)
            );
            Console.WriteLine("Date in range? " + dateRange.IsInRange(new DateTime(2023, 1, 5))); // True
            Console.WriteLine("Length (days): " + ((TimeSpan)dateRange.Length()).Days); // 9
        }
    }
}
