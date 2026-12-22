/*
    Project: Order Management System
    Author:  İbrahim Çağrı Yalçın
    What:    a console application for orders that keeps its data in JSON.
    Year:    2026
*/
using System.Linq;
using System.Text.Json;
using System.IO;
using System;
using System.Collections.Generic;

class Program
{
    const string CartFilePath = "cart.json";
    const string MenuFilePath = "menu.json";
    public class CartItem
    {
        public Product? Product { get; set; }
        public int Quantity { get; set; }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Menu? menu = LoadMenu(MenuFilePath);

        if (menu == null)
        {
            return;
        }

        List<CartItem> cart;

        if (File.Exists(CartFilePath))
        {
            string cartJson = File.ReadAllText(CartFilePath);
            cart = JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }
        else
        {
            cart = new List<CartItem>();
        }

        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("=== ORDER MANAGEMENT SYSTEM ===");
            Console.WriteLine("------------------------------");
            Console.WriteLine("1 - Show menu");
            Console.WriteLine("2 - Order");
            Console.WriteLine("3 - List orders");
            Console.WriteLine("4 - Remove an order");
            Console.WriteLine("5 - Exit");
            Console.WriteLine("6 - About");
            Console.WriteLine("7 - Clear cart");
            Console.Write("Your choice: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    Console.WriteLine(menu.RestaurantName);
                    foreach (var category in menu.Categories)
                    {
                        Console.WriteLine("\n" + category.CategoryName);

                        foreach (var product in category.Products)
                        {
                            Console.WriteLine($"{product.Id} - {product.Name} - {product.Price} TL");
                        }
                    }
                    break;

                case "2":
                    AddToCart(menu, cart);
                    break;

                case "3":
                    ListCart(cart);
                    break;

                case "4":
                    RemoveFromCart(cart);
                    break;

                case "5":
                    SaveCart(cart);
                    running = false;
                    Console.WriteLine("Closing...");
                    break;

                case "6":
                    Console.WriteLine("=== ABOUT ===");
                    Console.WriteLine("Written by İbrahim Çağrı Yalçın.");
                    Console.WriteLine("A console application for orders that keeps its data in JSON.");
                    Console.WriteLine("2026");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;

                case "7":
                    ClearCart(cart);
                    break;
            }
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

    }
    static void SaveCart(List<CartItem> cart)
    {
        string cartJson = JsonSerializer.Serialize(cart);
        File.WriteAllText(CartFilePath, cartJson);
    }

    static Product? FindProduct(Menu menu, int id)
    {
        foreach (var category in menu.Categories)
        {
            foreach (var product in category.Products)
            {
                if (product.Id == id)
                    return product;
            }
        }
        return null;
    }

    static Menu? LoadMenu(string path)
    {
        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<Menu>(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine("menu.json could not be read!");
            Console.WriteLine(ex.Message);
            return null;
        }
    }

    static void AddToCart(Menu menu, List<CartItem> cart)
    {
        Console.WriteLine("Enter the product id:");

        if (int.TryParse(Console.ReadLine(), out int enteredId))
        {
            Product? selectedProduct = FindProduct(menu, enteredId);

            if (selectedProduct != null)
            {
                CartItem? existingItem = cart.Find(x => x.Product!.Id == selectedProduct.Id);

                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    cart.Add(new CartItem
                    {
                        Product = selectedProduct,
                        Quantity = 1
                    });
                }

                SaveCart(cart);
                Console.WriteLine($"{selectedProduct.Name} added to the cart!");
            }
            else
            {
                Console.WriteLine("Product not found.");
            }
        }
        else
        {
            Console.WriteLine("Invalid input.");
        }
    }

    static void ListCart(List<CartItem> cart)
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("The cart is empty.");
            return;
        }

        double total = 0;

        Console.WriteLine("=== CART ===");

        foreach (var item in cart)
        {
            if (item.Product != null)
            {
                double subtotal = item.Product.Price * item.Quantity;
                Console.WriteLine($"{item.Product.Name} (quantity: {item.Quantity}) - {subtotal} TL");
                total += subtotal;
            }
        }

        Console.WriteLine("----------------------");
        Console.WriteLine($"Total: {total:F2} TL");
        int itemCount = cart.Sum(x => x.Quantity);
        Console.WriteLine($"Number of items: {itemCount}");
    }

    static void RemoveFromCart(List<CartItem> cart)
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("The cart is empty.");
            return;
        }

        Console.WriteLine("=== CART ===");

        for (int i = 0; i < cart.Count; i++)
        {
            if (cart[i].Product != null)
            {
                Console.WriteLine($"{i + 1} - {cart[i].Product!.Name} (quantity: {cart[i].Quantity})");
            }
        }

        Console.Write("Number of the item to remove: ");

        if (int.TryParse(Console.ReadLine(), out int removeIndex))
        {
            if (removeIndex > 0 && removeIndex <= cart.Count)
            {
                cart.RemoveAt(removeIndex - 1);
                SaveCart(cart);
                Console.WriteLine("Item removed.");
            }
            else
            {
                Console.WriteLine("Invalid number.");
            }
        }
        else
        {
            Console.WriteLine("Invalid input.");
        }      
    }
    static void ClearCart(List<CartItem> cart)
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("The cart is already empty.");
            return;
        }

        Console.Write("Remove everything from the cart? (Y/N): ");
        string? answer = Console.ReadLine();

        if (answer?.Trim().ToUpperInvariant() == "Y")
        {
            cart.Clear();
            SaveCart(cart);
            Console.WriteLine("The cart is empty now.");
        }
        else
        {
            Console.WriteLine("Nothing was removed.");
        }
    }
}
