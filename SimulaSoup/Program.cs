
(string dishType, string mainIngredient, string seasoning) dish;

dish.dishType = getDishType().ToString();
dish.mainIngredient = getMainIngredient().ToString();
dish.seasoning = getSeasoning().ToString();

Console.WriteLine($"You have chosen a {dish.seasoning} {dish.mainIngredient} {dish.dishType}.");

Type getDishType()
{
    Console.WriteLine("What type of dish would you like? (0. Soup, 1. Stew, 2. Gumbo)");

    while (true)
    {
        int optionChosen = int.Parse(Console.ReadLine());
        if (optionChosen >= 0 && optionChosen <= 2)
        {
            return (Type)optionChosen;
        }
        Console.WriteLine("Invalid option. Please choose 0, 1, or 2.");
    }
}
MainIngredient getMainIngredient()
{
    Console.WriteLine("What main ingredient would you like? (0. Mushrooms, 1. Chicken, 2. Carrots, 3. Potatoes)");
    while (true)
    {
        int optionChosen = int.Parse(Console.ReadLine());
        if (optionChosen >= 0 && optionChosen <= 3)
        {
            return (MainIngredient)optionChosen;
        }
        Console.WriteLine("Invalid option. Please choose 0, 1, 2, or 3.");
    }

}
Seasoning getSeasoning()
{
    Console.WriteLine("What seasoning would you like? (0. Spicy, 1. Salty, 2. Sweet)");
    while (true)
    {
        int optionChosen = int.Parse(Console.ReadLine());
        if (optionChosen >= 0 && optionChosen <= 2)
        {
            return (Seasoning)optionChosen;
        }
        Console.WriteLine("Invalid option. Please choose 0, 1, or 2.");
    }
}

enum Type { Soup, Stew, Gumbo }
enum MainIngredient { Mushrooms, Chicken, Carrots, Potatoes}
enum Seasoning { Spicy, Salty, Sweet }

