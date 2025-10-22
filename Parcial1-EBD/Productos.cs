using System.Diagnostics;

//P1_Molina_Alejandro/Magaña_Octavio
class Product
{
    private string _name = "";
    public string Name
    {
        get { return _name; }
        set
        {
            if (string.IsNullOrEmpty(value) || int.TryParse(value, out _))
            {
                throw new Exception("The name cannot be empty or a number.");
            }
            _name = value;
        }
    }

    private int _id;

    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    private decimal _price;
    public decimal Price
    {
        get { return _price; }
        set
        {
            if (value < 0)
            {
                throw new Exception("El precio no puede ser negativo.");
            }
            _price = value;
        }
    }

    private int _stock;
    public int Stock
    {
        get { return _stock; }
        set
        {
            if (value < 0)
            {
                _stock = 0;
                throw new Exception("La cantidad no puede ser negativa.");
            }
            _stock = value;
        }
    }

    private int GenerateId()
    {
        Random random = new Random();
        return random.Next(10000, 100001);
    }

    private bool IdisAlreadyUse(int id, List<Product> productsList)
    {
        if (productsList is null)
        {
            return false;
        }
        foreach (Product product in productsList)
        {
            if (product.Id == id && product is not null)
            {
                return true;
            }
        }
        return false;
    }
    public Product CreateProduct(List<Product> productsList)
    {
        bool processCompleted = false;
        Product newProduct = new Product();
        while (!processCompleted)
        {
            try
            {
                Console.WriteLine("Enter the product name:");
                string name = Console.ReadLine();
                newProduct.Name = name;
                processCompleted = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        processCompleted = false;
        while (!processCompleted)
        {
            try
            {
                Console.WriteLine("Enter the product price:");
                string priceInput = Console.ReadLine();
                decimal price = decimal.Parse(priceInput);
                newProduct.Price = price;
                processCompleted = true;
            }
            catch (FormatException)
            {
                Console.WriteLine("The price must be a number.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        processCompleted = false;
        while (!processCompleted)
        {
            try
            {
                Console.WriteLine("Enter the product stock:");
                string stockInput = Console.ReadLine();
                int stock = int.Parse(stockInput);
                newProduct.Stock = stock;
                processCompleted = true;
            }
            catch (FormatException)
            {
                Console.WriteLine("The stock must be a number.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        int possibleId = GenerateId();
        bool idInUse = IdisAlreadyUse(possibleId, productsList);
        if (!idInUse)
        {
            newProduct._id = possibleId;
        }
        else
        {
            while (idInUse)
            {
                possibleId = GenerateId();
                idInUse = IdisAlreadyUse(possibleId, productsList);
            }
            newProduct.Id = possibleId;
        }
        return newProduct;
    }

    public void ShowProduct()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Price: {Price}");
        Console.WriteLine($"Stock: {Stock}");
        Console.WriteLine("------------------");
        Console.WriteLine();

    }

}