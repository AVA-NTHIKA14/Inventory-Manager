# Inventory Manager

A console-based inventory management system built with C# that allows users to track items, quantities, and prices.

## Project Description

This project demonstrates advanced C# programming concepts including object-oriented programming with classes and objects, collections using List for dynamic data storage, loop structures like for, while, and foreach, methods with parameters and return types, and encapsulation with private and public members.

## Class Structure

### Program Class
The entry point of the application containing the main menu loop.

Main methods include:
- Main - Application entry point with main loop
- DisplayMenu - Shows menu options to user
- AddNewItem - Handles adding new items
- UpdateItemQuantity - Updates item quantities
- RemoveExistingItem - Removes items from inventory
- SearchForItem - Searches for specific items

### Item Class
Represents a single inventory item with properties for Name, Quantity, and Price. The constructor initializes these values when creating a new item object. Methods include GetTotalValue which calculates the total value as quantity times price, and Display which shows formatted item information.

### Inventory Class
Manages the collection of all items using a private List. Public methods handle adding items, viewing all items, updating quantities, removing items, and searching for items. Private helper methods include FindItemByName for case-insensitive searches and CalculateTotalInventoryValue for calculating total inventory worth.

## Sample Output

```
===========================================
    INVENTORY MANAGEMENT SYSTEM
===========================================

--- MAIN MENU ---
1. Add New Item
2. View All Items
3. Update Item Quantity
4. Remove Item
5. Search Item
6. Exit

Enter your choice: 1

--- ADD NEW ITEM ---
Enter item name: Laptop
Enter quantity: 10
Enter price per unit: 999.99

Item 'Laptop' added successfully.
```

When viewing all items:
```
--- INVENTORY LIST ---
----------------------------------------------------------------------
Laptop               | Qty:    10 | Price: $  999.99 | Total: $   9999.90
Mouse                | Qty:    50 | Price: $   25.50 | Total: $   1275.00
Keyboard             | Qty:    30 | Price: $   75.00 | Total: $   2250.00
----------------------------------------------------------------------

Total Inventory Value: $13524.90
Total Items: 3
```

## What I Learned

### Loops
I used while loops in the main menu to keep the program running until the user exits. The foreach loop was useful for iterating through items when displaying or calculating totals. Understanding when to use break statements to exit loops was important for program flow.

### Methods
Creating reusable methods for specific tasks like AddNewItem and UpdateItemQuantity helped organize the code better. I learned how to use parameters to pass data to methods and implement return types to get data back from methods. The difference between void methods and methods that return values became clear through practice.

### Classes and Objects
Encapsulation using private fields and public methods helps protect data. Properties with get and set allow controlled access to data. Constructors initialize objects with starting values. The interaction between Program, Inventory, and Item classes demonstrates how objects work together in a larger system.

### Collections
Using List allows for dynamic arrays that can grow and shrink as needed. Adding items with Add, removing items with Remove, and checking list size with Count are fundamental operations I practiced.

### Additional Concepts
String formatting using string interpolation and format specifiers makes output more readable. Case-insensitive comparison using StringComparison.OrdinalIgnoreCase improves user experience. Converting user input with Convert.ToInt32 and Convert.ToDouble handles different data types. Separating concerns into different methods and classes makes the code more maintainable.


## Future Enhancements

Possible improvements include saving inventory to file using JSON or CSV, loading inventory from file on startup, adding categories for items, implementing low stock warnings, adding search by price range, generating inventory reports, adding item images or descriptions, and creating a GUI version using WPF or Avalonia.

## Technologies Used

- Language: C# 10.0 
- Framework: .NET 6.0 
- IDE:  VS Code

