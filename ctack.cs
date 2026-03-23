using System;
using System.Collections.Generic;

public class StackFILO<T>
{
    private List<T> elements = new List<T>();

    public void Push(T item)
    {
        elements.Add(item);
    }

    public T Peek()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек пустой");

        return elements[elements.Count - 1];
    }

    public T Pop()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек пустой");

        T item = elements[elements.Count - 1];
        elements.RemoveAt(elements.Count - 1);
        return item;
    }

    public bool IsEmpty()
    {
        return elements.Count == 0;
    }

    public int Count()
    {
        return elements.Count;
    }
}

class Program
{
    static void Main()
    {
        StackFILO<int> stack = new StackFILO<int>();

        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        Console.WriteLine($"Верхний элемент: {stack.Peek()}"); // 3

        while (!stack.IsEmpty())
        {
            Console.WriteLine(stack.Pop());
        }
    }
}