using Mission3Project;
// Intro Text
bool running = true;
List<FoodItem> inventory = new List<FoodItem>();
while (running)
{
    Console.WriteLine("1. Add Food Items");
    Console.WriteLine("2. Delete Food Items");
    Console.WriteLine("3. Print List of Current Food Items");
    Console.WriteLine("4. Exit the Program");

    int input;
    int count = 0;
    if (int.TryParse(Console.ReadLine(), out input) && input > 0 && input < 5)
    {
        if (input == 1)
        {
            Console.WriteLine("You selected 1. Add Food Item!");
            Console.WriteLine("Name: ");
            string name = Console.ReadLine();
            Console.WriteLine("Category: ");
            string category = Console.ReadLine();
            int quantity;
            Console.WriteLine("Quantity: ");
            while (!int.TryParse(Console.ReadLine(), out quantity))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer: ");
            }

            DateTime expirationDate;
            Console.WriteLine("Date (MM/DD/YYYY): ");
            while (!DateTime.TryParse(Console.ReadLine(), out expirationDate))
            {
                Console.WriteLine("Invalid input. Please enter a valid date: ");
            }

            FoodItem food = new FoodItem(name, category, quantity, expirationDate);
            inventory.Add(food);
        }
        else if (input == 2)
        {
            foreach (var food in inventory)
            {
                count++;
                Console.WriteLine($"{count}. {food.Name} ({food.Quantity})");
            }

            count = 0;
            int choice;
            Console.WriteLine("Select the number that you would like to delete (type 0 to go to main menu): ");
            while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > inventory.Count)
            {
                if (choice == 0) goto EndOfLoops;
                Console.WriteLine("Invalid input. Please enter a valid integer: ");
            }

            inventory.RemoveAt(choice-1);
            choice = 0;
        }
        else if (input == 3)
        {
            foreach (var food in inventory)
            {
                count++;
                Console.WriteLine(
                    $"{count}. Name: {food.Name},Category: {food.Category}, Quantity: {food.Quantity}, Expiration Date: {food.ExpirationDate})");
            }
        }
        else if (input == 4)
        {
            running = false;
        }
        EndOfLoops: ;
    }
}