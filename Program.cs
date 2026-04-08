using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    class TArray
    {
        private double[] array;
        private int count;
        public TArray()
        {
            count = 0;
            array = new double[0];
        }
        public TArray(int size)
        {
            count = size;
            array = new double[size];
        }
        public TArray(TArray prevArray)
        {
            count = prevArray.count;
            array = new double[count];
            for (int i = 0; i < count; i++)
            {
                array[i] = prevArray.array[i];
            }

        }
        public void Input()
        {
            Console.WriteLine("Введіть " + count + " елементів");
            for (int i = 0; i < count; i++)
            {
                array[i] = Double.Parse(Console.ReadLine());
            }
        }
        public void Output()
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(i + ": " + array[i]);
            }
        }
        public double GetMax()
        {
            double max = array[0];
            for (int i = 1; i < count; i++)
            {
                if (array[i] > max)
                {
                    max = array[i];
                }
            }
            return max;
        }
        public double GetMin()
        {
            double min = array[0];
            for (int i = 1; i < count; i++)
            {
                if (array[i] < min)
                {
                    min = array[i];
                }
            }
            return min;
        }
        public void Sort()
        {
            Array.Sort(array);
        }
        public double GetSum()
        {
            double sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += array[i];
            }
            return sum;
        }
        public static TArray operator +(TArray a, TArray b)
        {
            TArray res = new TArray(a.count);
            for(int i = 0; i < a.count; i++)
            {
                res.array[i] = a.array[i] + b.array[i];
            }
            return res;
        }
        public static TArray operator -(TArray a, TArray b)
        {
            TArray res = new TArray(a.count);
            for (int i = 0; i < a.count; i++)
            {
                res.array[i] = a.array[i] - b.array[i];
            }
            return res;
        }
        public static TArray operator *(TArray a, double number)
        {
            TArray res = new TArray(a.count);
            for (int i = 0; i < a.count; i++)
            {
                res.array[i] = a.array[i] * number;
            }
            return res;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TArray arr1 = new TArray(3);
            TArray arr2 = new TArray(3);
            Console.WriteLine("Заповнення першого масиву");
            arr1.Input();
            Console.WriteLine("Заповнення другого масиву");
            arr2.Input();
            Console.Write("Масив 1: ");
            arr1.Output();
            Console.Write("Масив 2: ");
            arr2.Output();
            Console.WriteLine("Максимум 1-го масиву: " + arr1.GetMax());
            Console.WriteLine("Мінімум 1-го масиву: " + arr1.GetMin());
            Console.WriteLine("Сума 1-го масиву: " + arr1.GetSum());
            TArray copyArr = new TArray(arr1);
            copyArr.Sort();
            Console.Write("Відсортований 1-й масив: ");
            copyArr.Output();
            Console.WriteLine("Результати операторів");

            TArray sum = arr1 + arr2;
            Console.Write("Сума масивів (+): ");
            sum.Output();

            TArray diff = arr1 - arr2;
            Console.Write("Різниця масивів (-): ");
            diff.Output();

            TArray mult = arr1 * 2.0;
            Console.Write("Множення 1-го масиву на 2 (*): ");
            mult.Output();

            Console.ReadLine();
        }
    }
}
