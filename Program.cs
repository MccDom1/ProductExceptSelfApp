namespace ProductExceptSelfApp { 
using System;

    class ArrayStack
    {
        private int[] stack;
        private int top;

        public ArrayStack(int capacity)
        {
            stack = new int[capacity];
            top = 0;
        }

        public bool IsEmpty() => top == 0;
        public bool IsFull() => top == stack.Length;

        public void Push(int value)
        {
            if (IsFull())
            {
                Console.WriteLine("Stack Overflow!");
                return;
            }
            stack[top++] = value;
        }

        public int? Pop()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Stack Underflow!");
                return null;
            }
            return stack[--top];
        }

        public int? Peek()
        {
            if (IsEmpty()) return null;
            return stack[top - 1];
        }

        public void Print()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Stack is empty.");
                return;
            }

            Console.Write("Top -> ");
            for (int i = top - 1; i >= 0; i--)
                Console.Write(stack[i] + " ");
            Console.WriteLine();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== WEEK 6 MINI PROGRAM =====");
                Console.WriteLine("1. Stack using Array");
                Console.WriteLine("2. Product of Array Except Self");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                    RunStack();
                else if (choice == "2")
                    RunProductExceptSelf();
                else if (choice == "3")
                    break;
                else
                    Console.WriteLine("Invalid option.");
            }
        }

        // ---------------- STACK DEMO ----------------
        static void RunStack()
        {
            Console.Write("\nEnter stack capacity: ");
            int capacity = int.Parse(Console.ReadLine());

            ArrayStack stack = new ArrayStack(capacity);

            while (true)
            {
                Console.WriteLine("\n--- Stack Menu ---");
                Console.WriteLine("1. Push");
                Console.WriteLine("2. Pop");
                Console.WriteLine("3. Peek");
                Console.WriteLine("4. Print Stack");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Enter value to push: ");
                    int value = int.Parse(Console.ReadLine());
                    stack.Push(value);
                }
                else if (choice == "2")
                {
                    int? popped = stack.Pop();
                    if (popped != null)
                        Console.WriteLine("Popped value: " + popped);
                }
                else if (choice == "3")
                {
                    int? top = stack.Peek();
                    Console.WriteLine(top == null ? "Stack is empty." : "Top value: " + top);
                }
                else if (choice == "4")
                {
                    stack.Print();
                }
                else if (choice == "5")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }
            }
        }

        // -------- PRODUCT OF ARRAY EXCEPT SELF --------
        static void RunProductExceptSelf()
        {
            Console.Write("\nEnter integers separated by spaces: ");
            string input = Console.ReadLine();

            int[] nums = Array.ConvertAll(
                input.Split(' ', StringSplitOptions.RemoveEmptyEntries),
                int.Parse
            );

            int[] result = ProductExceptSelf(nums);

            Console.WriteLine("Output: [" + string.Join(",", result) + "]");
        }

        static int[] ProductExceptSelf(int[] nums)
        {
            int n = nums.Length;
            int[] result = new int[n];

            int prefix = 1;
            for (int i = 0; i < n; i++)
            {
                result[i] = prefix;
                prefix *= nums[i];
            }

            int suffix = 1;
            for (int i = n - 1; i >= 0; i--)
            {
                result[i] *= suffix;
                suffix *= nums[i];
            }

            return result;
        }
    }
}