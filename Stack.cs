using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6._2._1
{
    public class Stack
    {
        private int[] arr;
        private int top;
        private int capacity;

        public Stack(int size)
        {
            arr = new int[size];
            capacity = size;
            top = -1;
        }

        public void Push(int item)
        { 
            if (top == capacity - 1)
            {
                Console.WriteLine("Stack Overflow");
                return;
            }
            arr[++top] = item;
            Console.WriteLine($"{item} pushed to stack");
        }

        public int Pop()
        {
            if (top == -1)
            {
                Console.WriteLine("Stack is empty");
                return -1;
            }
            return arr[top--];
        }

        public void Print()
        {
            if (top == -1)
            {
                Console.WriteLine("Stack is empty");
                return;
            }
            Console.WriteLine("Stack elements:");
            for (int i = top; i >= 0; i--)
            {
                Console.WriteLine(arr[i] + " ");
                Console.WriteLine();
            }

        }
    }
}
