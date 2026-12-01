using System;
using System.Collections.Generic;

class Node
{
    public int Value;
    public Node Left;
    public Node Right;

    public Node(int value)
    {
        Value = value;
    }
}

class Program
{
    static Node Insert(Node root, int value)
    {
        if (root == null) return new Node(value);

        if (value < root.Value)
            root.Left = Insert(root.Left, value);
        else if (value > root.Value)
            root.Right = Insert(root.Right, value);
        // равные значения не добавляем повторно — в BST все ключи уникальны

        return root;
    }

    // in-order обход: собираем узлы ровно с одним ребёнком
    static void Collect(Node node, List<int> result)
    {
        if (node == null) return;

        Collect(node.Left, result);

        bool hasLeft = node.Left != null;
        bool hasRight = node.Right != null;
        if (hasLeft != hasRight) // ровно один из двух
            result.Add(node.Value);

        Collect(node.Right, result);
    }

    static void Main()
    {
        Node root = null;

        string line;
        while ((line = Console.ReadLine()) != null)
        {
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (string p in parts)
            {
                int x = int.Parse(p);
                if (x == 0) goto done;
                root = Insert(root, x);
            }
        }
    done:;

        var result = new List<int>();
        Collect(root, result);

        foreach (int value in result)
            Console.WriteLine(value);
    }
}
