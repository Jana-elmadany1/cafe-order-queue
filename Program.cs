using System;
using System.Collections.Generic;

class Program
{
    static Queue<string> orders = new Queue<string>();

    static void AddOrder(string name, string item)
    {
        if (name == "" || item == "")
        {
            Console.WriteLine("Rejected: customer name and item are required.");
            return;
        }

        string order = name + " - " + item;
        orders.Enqueue(order);
        Console.WriteLine("Added: " + order);
    }

    static void ServeOrder()
    {
        if (orders.Count == 0)
        {
            Console.WriteLine("No orders waiting.");
            return;
        }

        string currentOrder = orders.Dequeue();
        Console.WriteLine("Served: " + currentOrder);
    }

    static void ShowOrders()
    {
        Console.WriteLine("Waiting orders: " + orders.Count);

        if (orders.Count == 0)
        {
            Console.WriteLine("Queue is empty.");
            return;
        }

        int i = 1;
        foreach (string order in orders)
        {
            Console.WriteLine(i + ". " + order);
            i++;
        }
    }

    static void Main()
    {
        // 1) Add three orders and display the waiting list
        AddOrder("Sara", "Latte");
        AddOrder("Omar", "Espresso");
        AddOrder("Mona", "Croissant");
        ShowOrders();

        Console.WriteLine();

        // 2) Serve one order, add a fourth, then display updated list and count
        ServeOrder();
        AddOrder("Ali", "Tea");
        ShowOrders();

        Console.WriteLine();

        // 3) Serve remaining orders, then try serving once more from empty queue
        ServeOrder();
        ServeOrder();
        ServeOrder();
        ServeOrder();

        Console.WriteLine();

        // 4) Try adding an order with a blank customer name or item
        AddOrder("", "Coffee");
        AddOrder("Nadia", "");
    }
}