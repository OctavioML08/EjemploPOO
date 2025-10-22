//P1_Molina_Alejandro/Magaña_Octavio
class ProductBatch
{
    private string _name = "";
    public string Name
    {
        get { return _name; }
        set
        {
            _name = value;
        }
    }

    private int _id;
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    private int _quantity;
    public int Quantity
    {
        get { return _quantity; }
        set { _quantity = value; }
    }

    public ProductBatch CreatePalet(Inventory<Product> inventory)
    {
        bool complete = false;
        ProductBatch palet = new ProductBatch();
        while (!complete)
        {
            Console.Write("Enter the batch name: ");
            palet.Name = Console.ReadLine();
            if (!string.IsNullOrEmpty(palet.Name) && !int.TryParse(palet.Name, out _))
            {
                complete = true;
            }
            else
            {
                Console.WriteLine("Error. Enter a valid product name:");
            }
        }
        complete = false;
        Console.WriteLine("Available products in inventory:");
        inventory.ShowAllProducts();
        while (!complete)
        {
            Console.Write("Enter the product ID from the list above: ");
            string line = Console.ReadLine();
            if (!string.IsNullOrEmpty(line) && int.TryParse(line, out int number))
            {
                bool idExists = CheckIfIdExists(inventory, number);

                if (idExists)
                {
                    palet.Id = number;
                    complete = true;
                    Console.WriteLine($"Pallet will be created for product with ID: {number}");
                }
                else
                {
                    Console.WriteLine($"Product with ID {number} does not exist in inventory.");
                    Console.WriteLine("Please enter a valid product ID from the list:");
                }
            }
            else
            {
                Console.WriteLine("Error. Enter a valid product ID (number):");
            }
        }
        complete = false;
        while (!complete)
        {
            Console.Write("Enter the quantity: ");
            string line = Console.ReadLine();
            if (!string.IsNullOrEmpty(line) && int.TryParse(line, out int number) && number > 0)
            {
                palet.Quantity = number;
                complete = true;
            }
            else
            {
                Console.WriteLine("Error. Enter a valid quantity greater than 0:");
            }
        }

        return palet;
    }

    private bool CheckIfIdExists(Inventory<Product> inventory, int id)
    {
        for (int i = 0; i < inventory.Count; i++)
        {
            if (inventory.Products[i] is Product product && product.Id == id)
            {
                return true;
            }
        }
        return false;
    }

    public void ShowBatch()
    {
        Console.WriteLine($"Batch Name: {Name}");
        Console.WriteLine($"Product ID: {Id}");
        Console.WriteLine($"Quantity: {Quantity}");
        Console.WriteLine("------------------");
        Console.WriteLine();
    }
}