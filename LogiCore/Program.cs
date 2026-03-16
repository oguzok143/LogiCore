using LogiCore.Models;
using System;
using System.Collections.Generic;
using LogiCore.Strategies;
using LogiCore.Services;

namespace LogiCore;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        Console.WriteLine("--- LogiCore Calculator ---");

        var order = new ShipmentOrder();
        Console.WriteLine("Введите вес (кг): ");
        order.Weight = ReadDouble();

        Console.WriteLine("Введите объем (м3): ");
        order.Volume = ReadDouble();
        
        Console.WriteLine("Введите расстояние (км): ");
        order.Distance = ReadInt();
    }

    private static double ReadDouble()
    {
        while (true)
        {
            if (double.TryParse(Console.ReadLine(), out var value))
                return value;
            Console.WriteLine("Неверный вводБ повторите");
        }
    }

    private static int ReadInt()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out var value))
                return value;
            Console.WriteLine("Неверный вводБ повторите");
        }
    }
}