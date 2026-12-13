using System;

class Stack<T>
{
    private T[] items;
    private int top;

    public Stack(int size)
    {
        items = new T[size];
        top = -1;
    }

    public void Push(T item)
    {
        if (top == items.Length - 1)
        {
            Console.WriteLine("Stack Overflow.");
        }
        else
        {
            top++;
            items[top] = item;
        }
    }

    public T Pop()
    {
        if (top == -1)
        {
            throw new Exception("Stack Underflow.");
        }

        T item = items[top];
        top--;

        return item;
    }

    public T Peek()
    {
        if (top == -1)
        {
            throw new Exception("Stack is empty.");
        }

        return items[top];
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Enter stack size: ");
        int size = Convert.ToInt32(Console.ReadLine());

        Stack<int> stack = new Stack<int>(size);

        Console.WriteLine("\nEnter " + size + " integer values:");

        for (int i = 0; i < size; i++)
        {
            Console.Write("Value " + (i + 1) + ": ");
            int value = Convert.ToInt32(Console.ReadLine());

            stack.Push(value);
        }

        Console.WriteLine("\nTop element: " + stack.Peek());
        Console.WriteLine("Popped element: " + stack.Pop());
        Console.WriteLine("New top element: " + stack.Peek());

        Console.ReadLine();
    }
}