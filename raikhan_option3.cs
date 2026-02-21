using System;

class Program
{
    static void Main()
    {

        Console.Write("Enter Meal Name: ");
        string mealName = Console.ReadLine();

        Console.Write("Enter Price per Meal: ");
        double pricePerMeal = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Quantity: ");
        int quantity = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Drink Price: ");
        double drinkPrice = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Number of Drinks: ");
        int numberOfDrinks = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter First Letter of Table Zone: ");
        char tableZone = Convert.ToChar(Console.ReadLine());

        Console.Write("Is Combo Meal (true/false): ");
        bool isCombo = Convert.ToBoolean(Console.ReadLine());


        double mealCost = pricePerMeal * quantity;
        double drinkCost = drinkPrice * numberOfDrinks;
        double totalCost = mealCost + drinkCost;


        Console.WriteLine("\n----- ENTERED VALUES -----");
        Console.WriteLine("Meal Name: " + mealName);
        Console.WriteLine("Price per Meal: " + pricePerMeal);
        Console.WriteLine("Quantity: " + quantity);
        Console.WriteLine("Drink Price: " + drinkPrice);
        Console.WriteLine("Number of Drinks: " + numberOfDrinks);
        Console.WriteLine("Table Zone: " + tableZone);
        Console.WriteLine("Is Combo Meal: " + isCombo);


        Console.WriteLine("\n----- CALCULATED RESULTS -----");
        Console.WriteLine("Meal Cost: " + mealCost);
        Console.WriteLine("Drink Cost: " + drinkCost);
        Console.WriteLine("Total Cost: " + totalCost);
    }
}
