// C# implementation of ShellSort
using System;

















Console.WriteLine("Please enter in your array");
int[] array = new int [Convert.ToInt32(Console.ReadLine())];

for (int i = 0; i < array.Length; i++)
{
    Console.WriteLine("Enter element " + (i + 1) + ": ");
    array[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("Unsorted array: ");
foreach (int i in array)
    Console.Write(i + " ");

sort(array);

Console.WriteLine("Sorted array: ");
foreach (int i in array)
    Console.Write(i + " ");
int sort(int[] arr)
    {
        int n = arr.Length;

   
    
    for (int gap = n / 2; gap > 0; gap /= 2)
        {
            
            for (int i = gap; i < n; i += 1)
            {
             
                int temp = arr[i];
                int j;
            

                for (j = i; j >= gap && arr[j - gap] > temp; j -= gap)
                    arr[j] = arr[j - gap];
                arr[j] = temp;
            
            }
        }
        return 0;
    }



