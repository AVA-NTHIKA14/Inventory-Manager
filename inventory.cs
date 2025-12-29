using System;
using System.Collections.Generic;

namespace InventoryManager
{
    class Program
    {
        static void Main(string[] args)
        {
            Inventory inventory = new Inventory();
            bool running = true;

            Console.WriteLine("===========================================");
            Console.WriteLine("    INVENTORY MANAGEMENT SYSTEM");
            Console.WriteLine("===========================================");

            while (running)
            {
                DisplayMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddNewItem(inventory);
                        break;
                    case "2":
                        inventory.ViewAllItems();
                        break;
                    case "3":
                        UpdateItemQuantity(inventory);
                        break;
                    case "4":
                        RemoveExistingItem(inventory);
                        break;
                    case "5":
                        SearchForItem(inventory);
                        break;
                    case "6":
                        running = false;
                        Console.WriteLine("\nThank you for using Inventory Manager!");
                        break;
                    default:
                        Console.WriteLine("\nInvalid choice. Please enter 1-6.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void DisplayMenu()
        {
            Console.WriteLine("\n--- MAIN MENU ---");
            Console.WriteLine("1. Add New Item");
            Console.WriteLine("2. View All Items");
            Console.WriteLine("3. Update Item Quantity");
            Console.WriteLine("4. Remove Item");
            Console.WriteLine("5. Search Item");
            Console.WriteLine("6. Exit");
            Console.Write("\nEnter your choice: ");
        }

        static void AddNewItem(Inventory inventory)
        {
            Console.WriteLine("\n--- ADD NEW ITEM ---");
            Console.Write("Enter item name: ");
            string name = Console.ReadLine();

            Console.Write("Enter quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter price per unit: ");
            double price = Convert.ToDouble(Console.ReadLine());

            inventory.AddItem(name, quantity, price);
        }

        static void UpdateItemQuantity(Inventory inventory)
        {
            Console.WriteLine("\n--- UPDATE QUANTITY ---");
            Console.Write("Enter item name: ");
            string name = Console.ReadLine();

            Console.Write("Enter new quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());

            inventory.UpdateQuantity(name, quantity);
        }

        static void RemoveExistingItem(Inventory inventory)
        {
            Console.WriteLine("\n--- REMOVE ITEM ---");
            Console.Write("Enter item name to remove: ");
            string name = Console.ReadLine();

            inventory.RemoveItem(name);
        }

        static void SearchForItem(Inventory inventory)
        {
            Console.WriteLine("\n--- SEARCH ITEM ---");
            Console.Write("Enter item name to search: ");
            string name = Console.ReadLine();

            inventory.SearchItem(name);
        }
    }

    class Item
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }

        public Item(string name, int quantity, double price)
        {
            Name = name;
            Quantity = quantity;
            Price = price;
        }

        public double GetTotalValue()
        {
            return Quantity * Price;
        }

        public void Display()
        {
            Console.WriteLine($"{Name,-20} | Qty: {Quantity,5} | Price: ${Price,8:F2} | Total: ${GetTotalValue(),10:F2}");
        }
    }

    class Inventory
    {
        private List<Item> items = new List<Item>();

        public void AddItem(string name, int quantity, double price)
        {
            Item existingItem = FindItemByName(name);
            if (existingItem != null)
            {
                Console.WriteLine($"\nItem '{name}' already exists. Use Update Quantity instead.");
                return;
            }

            Item newItem = new Item(name, quantity, price);
            items.Add(newItem);
            Console.WriteLine($"\nItem '{name}' added successfully.");
        }

        public void ViewAllItems()
        {
            Console.WriteLine("\n--- INVENTORY LIST ---");

            if (items.Count == 0)
            {
                Console.WriteLine("No items in inventory.");
                return;
            }

            Console.WriteLine(new string('-', 70));
            foreach (Item item in items)
            {
                item.Display();
            }
            Console.WriteLine(new string('-', 70));

            double totalValue = CalculateTotalInventoryValue();
            Console.WriteLine($"\nTotal Inventory Value: ${totalValue:F2}");
            Console.WriteLine($"Total Items: {items.Count}");
        }

        public void UpdateQuantity(string name, int newQuantity)
        {
            Item item = FindItemByName(name);
            if (item != null)
            {
                int oldQuantity = item.Quantity;
                item.Quantity = newQuantity;
                Console.WriteLine($"\nUpdated '{name}' quantity from {oldQuantity} to {newQuantity}");
            }
            else
            {
                Console.WriteLine($"\nItem '{name}' not found.");
            }
        }

        public void RemoveItem(string name)
        {
            Item item = FindItemByName(name);
            if (item != null)
            {
                items.Remove(item);
                Console.WriteLine($"\nItem '{name}' removed from inventory.");
            }
            else
            {
                Console.WriteLine($"\nItem '{name}' not found.");
            }
        }

        public void SearchItem(string name)
        {
            Item item = FindItemByName(name);
            if (item != null)
            {
                Console.WriteLine("\n--- ITEM FOUND ---");
                item.Display();
            }
            else
            {
                Console.WriteLine($"\nItem '{name}' not found.");
            }
        }

        private Item FindItemByName(string name)
        {
            foreach (Item item in items)
            {
                if (item.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return item;
                }
            }
            return null;
        }

        private double CalculateTotalInventoryValue()
        {
            double total = 0;
            foreach (Item item in items)
            {
                total += item.GetTotalValue();
            }
            return total;
        }
    }
}
