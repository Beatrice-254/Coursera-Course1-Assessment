using System;

public class InventoryManager
{
    static string[] productNames = new string[5];
    static double[] productPrices = new double[5];
    static int[] stockQuantities = new int[5];
    static int productCount = 0;

    public static void Main(string[] args)
    {
        string option = "";

        while (option != "5")
        {
            Console.WriteLine("\nINVENTORY MANAGEMENT SYSTEM");
            Console.WriteLine("(1) Add Product");
            Console.WriteLine("(2) Sell Product");
            Console.WriteLine("(3) Restock Product");
            Console.WriteLine("(4) View Inventory");
            Console.WriteLine("(5) Exit");
            Console.Write("Choose an option: ");

            option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    AddProduct();
                    break;
                case "2":
                    SellProduct();
                    break;
                case "3":
                    RestockProduct();
                    break;
                case "4":
                    ViewInventory();
                    break;
                case "5":
                    Console.WriteLine("Exiting Inventory System. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    // Add product
    static void AddProduct()
    {
        if (productCount >= productNames.Length)
        {
            Console.WriteLine("Inventory is full.");
            return;
        }

        Console.Write("Enter product name: ");
        productNames[productCount] = Console.ReadLine();

        Console.Write("Enter product price: ");
        productPrices[productCount] = double.Parse(Console.ReadLine());

        Console.Write("Enter stock quantity: ");
        stockQuantities[productCount] = int.Parse(Console.ReadLine());

        productCount++;
        Console.WriteLine("Product added successfully.");
    }

    // Sell product
    static void SellProduct()
    {
        Console.Write("Enter product name to sell: ");
        string name = Console.ReadLine();

        for (int i = 0; i < productCount; i++)
        {
            if (productNames[i] == name)
            {
                Console.Write("Enter quantity to sell: ");
                int qty = int.Parse(Console.ReadLine());

                if (qty <= stockQuantities[i])
                {
                    stockQuantities[i] -= qty;
                    Console.WriteLine("Product sold successfully.");

                    if (stockQuantities[i] == 0)
                        RemoveProduct(i);
                }
                else
                {
                    Console.WriteLine("Insufficient stock.");
                }
                return;
            }
        }

        Console.WriteLine("Product not found.");
    }

    // Restock product
    static void RestockProduct()
    {
        Console.Write("Enter product name to restock: ");
        string name = Console.ReadLine();

        for (int i = 0; i < productCount; i++)
        {
            if (productNames[i] == name)
            {
                Console.Write("Enter quantity to restock: ");
                int qty = int.Parse(Console.ReadLine());

                stockQuantities[i] += qty;
                Console.WriteLine("Stock updated successfully.");
                return;
            }
        }

        Console.WriteLine("Product not found.");
    }

    // View inventory
    static void ViewInventory()
    {
        if (productCount == 0)
        {
            Console.WriteLine("Inventory is empty.");
            return;
        }

        Console.WriteLine("\nCURRENT INVENTORY:");
        for (int i = 0; i < productCount; i++)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine("Product Name: " + productNames[i]);
            Console.WriteLine("Price: " + productPrices[i]);
            Console.WriteLine("Stock: " + stockQuantities[i]);
        }
    }

    // Remove product
    static void RemoveProduct(int index)
    {
        for (int i = index; i < productCount - 1; i++)
        {
            productNames[i] = productNames[i + 1];
            productPrices[i] = productPrices[i + 1];
            stockQuantities[i] = stockQuantities[i + 1];
        }

        productCount--;
        Console.WriteLine("Product removed from inventory (stock is zero).");
    }
}
