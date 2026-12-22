# Order Management System

A console application for taking orders, written in C#. The menu is read from a JSON file, and the cart is kept between runs.

[Türkçe özet](#türkçe-özet)

```text
=== ORDER MANAGEMENT SYSTEM ===
------------------------------
1 - Show menu
2 - Order
3 - List orders
4 - Remove an order
5 - Exit
6 - About
7 - Clear cart
Your choice:
```

## Features

- Lists the menu by category from `menu.json`; change the file and the menu changes
- Adds a product to the cart; adding it again raises its quantity
- Shows the cart with quantities, subtotals and the total
- Removes one item or clears the cart after asking
- Saves the cart to `cart.json` and loads it at the next start
- Handles input that is not a number, an unknown product and a menu file that cannot be read

## Run it

Needs the [.NET 8 SDK](https://dotnet.microsoft.com/download) or newer.

```bash
git clone https://github.com/cagri-yalcin/SiparisYonetimSistemi.git
cd SiparisYonetimSistemi/OrderManagementSystem
dotnet run
```

## Structure

```text
OrderManagementSystem.slnx
OrderManagementSystem/
├── Program.cs      menu loop, cart, loading and saving
├── Menu.cs         a restaurant with its categories
├── Category.cs     a category with its products
├── Product.cs      id, name, price
└── menu.json       the menu
```

## What I practised here

Object-oriented modelling, collections, reading and writing JSON with `System.Text.Json`, small methods with one job each, and
working with Git: feature branches, pull requests and version tags.

## Versions

- **v2.0:** a cart item with a quantity, totals by quantity, clearing the cart, a new format for the saved cart
- **v1.0:** menu, cart and saving

## Türkçe özet

C# ile yazılmış konsol tabanlı sipariş uygulaması. Menüyü `menu.json` dosyasından okur, sepeti adetleriyle tutar, toplamı hesaplar
ve sepeti `cart.json` dosyasına kaydedip bir sonraki açılışta geri yükler. Çalıştırmak için: `dotnet run`.

## Author

İbrahim Çağrı Yalçın · MIT licence, see [LICENSE](LICENSE)
