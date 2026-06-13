using System;
namespace ConsoleFoodStore;

public class Program
{
    public static void Main(string[] args)
    {
        
        string[] items = {"Apple","Banana","Oranges","Mango","Pineapple"};
        
        int[] qty = new int[items.Length];

        for (int i = 0; i < qty.Length; i++)
        {
            Console.Write($"Please Enter the Quantity of  {items[i]}: ");
            qty[i] = Convert.ToInt32(Console.ReadLine());
        }
        //Display
        Console.WriteLine("\nInventory");
        for (int i = 0; i < items.Length; i++)
        {
            Console.WriteLine($"{items[i]} : {qty[i]}");
        }

        //Update Inventory

        Console.WriteLine("\n Enter The Sales Information");

        for (int i = 0; i < items.Length; i++)
        {
            Console.WriteLine($"Quantites of {items[i]} sold :");
            int sold = Convert.ToInt32(Console.ReadLine());

            //Update The Quantity According to The Sales Information
            qty[i] -= sold;

        }

        //Display Updated Inventory 
        Console.WriteLine("\nDisplay Updated Inventory");

        for (int i = 0; i < items.Length; i++)
        {
            Console.WriteLine($"{items[i]} : {qty[i]}");
        }

    }

   
}