
using System.Reflection.Metadata;
using System.IO;
using System.Text.Json;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

//P1_Molina_Alejandro/Magaña_Octavio
class Inventory<T> where T : class, new()
{
    private Queue<Product> _ordersQueue;
    public Queue<Product> OrdersQueue
    {
        get { return _ordersQueue; }
        set { _ordersQueue = value; }
    }

    private Stack<ProductBatch> _batchStack;

    public Stack<ProductBatch> BatchStack
    {
        get { return _batchStack; }
        set { _batchStack = value; }
    }

    private int _count;
    public int Count
    {
        get { return _count; }
        private set
        {
            if (value > Capacity)
            {
                throw new Exception("The count cannot be more than capacity.");
            }
            _count = value;
        }
    }

    private int _capacity;
    public int Capacity
    {
        get { return _capacity; }
        private set
        {
            if (value <= 0)
            {
                throw new Exception("The capacity cannot be equal o less than 0.");
            }
            _capacity = value;
        }
    }

    private T[] _products;

    public T[] Products
    {
        get { return _products; }
        set
        {
            if (value is null)
            {
                throw new Exception("The products list cannot be null.");
            }
            _products = value;
        }
    }

    private string _filePath;
    private string _originalFilePath = "DataJson/products.JSON";
    private string _tempFilePath = "DataJson/tempProductos.JSON";
    public string filePath
    {
        get { return _filePath; }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new Exception("The file path cannot be null or empty.");
            }
            _filePath = value;
        }
    }

    private void InitializeTemporaryFiles()
    {
        try
        {
            string directory = "DataJson";
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (File.Exists(_originalFilePath))
            {
                File.Copy(_originalFilePath, _tempFilePath, true);
            }
            else
            {
                File.WriteAllText(_originalFilePath, "[]");
                File.WriteAllText(_tempFilePath, "[]");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing temporary files for batches: {ex.Message}");
        }
    }

    private void LoadJson()
    {
        try
        {
            if (File.Exists(filePath))
            {
                string jsonString = File.ReadAllText(filePath);
                if (!string.IsNullOrEmpty(jsonString))
                {
                    T[]? loadedProducts = JsonSerializer.Deserialize<T[]>(jsonString);
                    if (loadedProducts != null)
                    {
                        Count = 0;
                        while (Capacity < loadedProducts.Length)
                        {
                            Resize();
                        }
                        for (int i = 0; i < loadedProducts.Length; i++)
                        {
                            if (loadedProducts[i] != null)
                            {
                                Products[i] = loadedProducts[i];
                                Count++;
                            }
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("The file does not exist.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading JSON data: {ex.Message}");
        }
    }

    public void LoadOriginalData()
    {
        try
        {
            if (File.Exists(_originalFilePath))
            {
                File.Copy(_originalFilePath, _tempFilePath, true);
                Console.WriteLine("Original data copied to temporary file.");
            }
            Count = 0;
            Products = new T[Capacity];
            LoadJson();
            Console.WriteLine("Products reloaded from original data.");
            if (OrdersQueue != null)
            {
                OrdersQueue.LoadOriginalData();
            }

            if (BatchStack != null)
            {
                BatchStack.LoadOriginalData();
            }

            Console.WriteLine("All original data reloaded successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading original data: {ex.Message}");
        }
    }

    private void SaveJson()
    {
        try
        {
            T[] productsToSave = new T[Count];
            for (int i = 0; i < Count; i++)
            {
                productsToSave[i] = Products[i];
            }
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(productsToSave, options);
            File.WriteAllText(filePath, jsonString);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving JSON data: {ex.Message}");
        }
    }

    public void SaveChanges()
    {
        try
        {
            SaveJson();
            if (File.Exists(_tempFilePath))
            {
                File.Copy(_tempFilePath, _originalFilePath, true);
                Console.WriteLine("Changes saved permanently to products.JSON");
            }
            if (OrdersQueue != null)
            {
                OrdersQueue.SaveChanges();
            }
            if (BatchStack != null)
            {
                BatchStack.SaveChanges();
            }
            Console.WriteLine("All changes saved successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving changes: {ex.Message}");
        }
    }

    public Inventory()
    {
        Capacity = 50;
        Products = new T[Capacity];
        Count = 0;
        InitializeTemporaryFiles();
        filePath = _tempFilePath;
        LoadJson();
        OrdersQueue = new Queue<Product>();
        OrdersQueue.LoadJson();
        BatchStack = new Stack<ProductBatch>();
        BatchStack.LoadJson();
    }

    public void Resize()
    {
        Capacity *= 2;
        T[] newListProducts = new T[Capacity];
        for (int i = 0; i < Count; i++)
        {
            newListProducts[i] = Products[i];
        }
        Products = newListProducts;
    }

    public void AddProduct(T product)
    {
        if (Count == Capacity)
        {
            Resize();
        }
        if (product is null)
        {
            throw new Exception("The product cannot be null.");
        }
        Products[Count] = product;
        Count++;
        SaveJson();
    }

    public Product Find()
    {
        bool isValidId = false;
        int idSearched = 0;
        bool idFound = false;
        while (!isValidId)
        {
            Console.WriteLine("Enter the product id:");
            string id = Console.ReadLine();
            if (int.TryParse(id, out idSearched))
            {
                isValidId = true;
            }
            else
            {
                Console.WriteLine("The value entered is not valid.");
            }
        }
        for (int i = 0; i < Count; i++)
        {
            if (Products[i] is Product products)
            {
                if (products.Id == idSearched)
                {
                    Console.WriteLine("Product found:");
                    products.ShowProduct();
                    idFound = true;
                    return products;
                }
            }
        }
        if (!idFound)
        {
            Console.WriteLine("The product with the id entered was not found.");
        }
        return null;
    }

    public void ShowAllProducts()
    {
        for (int i = 0; i < Count; i++)
        {
            if (Products[i] is Product products)
            {
                products.ShowProduct();
            }
        }
        Console.WriteLine("All products:"+Count);
    }

    public void UpdateStock()
    {
        var productToUpdate = Find();
        if (productToUpdate is not null)
        {
            bool processCompleted = false;
            while (!processCompleted)
            {
                try
                {
                    Console.WriteLine("Enter the new stock value:");
                    string stockInput = Console.ReadLine();
                    int newStock = int.Parse(stockInput);
                    productToUpdate.Stock = newStock;
                    processCompleted = true;
                    Console.WriteLine("Stock updated successfully.");
                    SaveJson();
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
        }
    }

    public void RemoveProduct()
    {
        int CountToRemove = -1;
        var productToRemove = Find();
        if (productToRemove is not null)
        {
            for (int i = 0; i < Count; i++)
            {
                if (Products[i] is Product products)
                {
                    if (products.Id == productToRemove.Id)
                    {
                        CountToRemove = i;
                        break;
                    }
                }
            }
            if (CountToRemove != -1)
            {
                bool isValidOption = false;
                Console.WriteLine("Are you sure you want to remove this product?");
                Console.WriteLine("1. Yes");
                Console.WriteLine("2. No");
                Console.WriteLine("Select an option:");
                string option = Console.ReadLine();
                while (!isValidOption)
                {
                    if (option == "1")
                    {
                        isValidOption = true;
                        for (int i = CountToRemove; i < Count - 1; i++)
                        {
                            Products[i] = Products[i + 1];
                        }
                        Products[Count - 1] = default(T);
                        Count--;
                        Console.WriteLine("The product was removed successfully.");
                        SaveJson();
                    }
                    else if (option == "2")
                    {
                        Console.WriteLine("The product was not removed.");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("The option selected is not valid. Please select a valid option:");
                        option = Console.ReadLine();
                    }
                }
            }
        }
    }

    public void RemoveAllProducts()
    {
        bool isValidOption = false;
        Console.WriteLine("Are you sure you want to remove all products?");
        Console.WriteLine("1. Yes");
        Console.WriteLine("2. No");
        Console.WriteLine("Select an option:");
        string option = Console.ReadLine();
        while (!isValidOption)
        {
            if (option == "1")
            {
                isValidOption = true;
                Products = new T[Capacity];
                Count = 0;
                Console.WriteLine("All products were removed successfully.");
                SaveJson();
            }
            else if (option == "2")
            {
                Console.WriteLine("The products were not removed.");
                return;
            }
            else
            {
                Console.WriteLine("The option selected is not valid. Please select a valid option:");
                option = Console.ReadLine();
            }
        }
    }

    private int GetPivote(T[] productsList, int low, int high)
    {
        if (productsList[high] is not Product pivot)
        {
            throw new Exception("QuickSort only works with Product objects");
        }

        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            if (productsList[j] is Product currentProduct)
            {
                if (currentProduct.Id < pivot.Id)
                {
                    i++;
                    T temp = productsList[i];
                    productsList[i] = productsList[j];
                    productsList[j] = temp;
                }
            }
        }
        T tempPivote = productsList[i + 1];
        productsList[i + 1] = productsList[high];
        productsList[high] = tempPivote;

        return i + 1;
    }

    private void QuickSort(T[] productsList, int low, int high)
    {
        if (low < high)
        {
            int pivot = GetPivote(productsList, low, high);
            QuickSort(productsList, low, pivot - 1);
            QuickSort(productsList, pivot + 1, high);
        }
    }

    public void SortProducts()
    {
        Console.WriteLine("Do you want to sort the products by id?");
        Console.WriteLine("1. Yes");
        Console.WriteLine("2. No");
        Console.WriteLine("Select an option:");
        string option = Console.ReadLine();
        bool isValidOption = false;
        while (!isValidOption)
        {
            if (option == "1")
            {
                isValidOption = true;
                QuickSort(Products, 0, Count - 1);
                Console.WriteLine("Products sorted successfully.");
                SaveJson();
            }
            else if (option == "2")
            {
                isValidOption = true;
                Console.WriteLine("Products were not sorted.");
            }
            else
            {
                Console.WriteLine("The option selected is not valid. Please select a valid option:");
                option = Console.ReadLine();
            }
        }
    }

    public void NewOrder()
    {
        if (Count == 0)
        {
            Console.WriteLine("There are no products in the inventory to create an order.");
            return;
        }
        ShowAllProducts();
        var productSearched = Find();
        if (productSearched is not null)
        {
            Console.WriteLine("Enter the quantity to order:");
            string quantityInput = Console.ReadLine();
            bool isValid = false;
            int quantity = 0;
            while (!isValid)
            {
                int.TryParse(quantityInput, out quantity);
                if (quantity > 0 && quantity <= productSearched.Stock)
                {
                    Product orderedProduct = new Product
                    {
                        Id = productSearched.Id,
                        Name = productSearched.Name,
                        Price = productSearched.Price,
                        Stock = quantity
                    };
                    productSearched.Stock -= quantity;
                    SaveJson();
                    OrdersQueue.Enqueue(orderedProduct);
                    OrdersQueue.SaveJson();
                    Console.WriteLine("Order created successfully.");
                    isValid = true;
                }
                else
                {
                    Console.WriteLine("The quantity must be a number greater than 0. Please enter a valid quantity:");
                    quantityInput = Console.ReadLine();
                }
            }
        }
    }

    public void ShowAllOrders()
    {
        OrdersQueue.ShowQueue();
    }

    public void ProcessOrder()
    {
        if (OrdersQueue.IsEmpty())
        {
            Console.WriteLine("No orders pending.");
            return;
        }

        Product nextOrder = OrdersQueue.Peek();
        Console.WriteLine("Order:");
        Console.WriteLine($"Product:{nextOrder.Name}");
        Console.WriteLine($"ID:{nextOrder.Id}");
        Console.WriteLine($"Price:{nextOrder.Price}");
        Console.WriteLine($"Quantity:{nextOrder.Stock}");
        Console.WriteLine($"Total:${nextOrder.Price * nextOrder.Stock}");

        Console.WriteLine("Process this order?");
        Console.WriteLine("1.Yes");
        Console.WriteLine("2.No");
        string option = Console.ReadLine();
        bool isValidOption = false;
        while (!isValidOption)
        {
            if (option == "1")
            {
                isValidOption = true;
                for (int i = 0; i < Count; i++)
                {
                    if (Products[i] is Product products)
                    {
                        if (products.Id == nextOrder.Id)
                        {
                            if (products.Stock < 0)
                            {
                                products.Stock = 0;
                            }
                            break;
                        }
                    }
                }
                OrdersQueue.Dequeue();
                OrdersQueue.SaveJson();
                SaveJson();
                Console.WriteLine("Order processed successfully.");
            }
            else if (option == "2")
            {
                isValidOption = true;
                Console.WriteLine("The order was not processed.");
            }
            else
            {
                Console.WriteLine("The option selected is not valid. Please select a valid option:");
                option = Console.ReadLine();
            }
        }
    }

    // Métodos para agregar a la clase Inventory<T>

    public void ReceiveMerchandise()
    {
        Console.WriteLine("Creating a new merchandise batch:");
        ProductBatch batch = new ProductBatch();
        if (this is Inventory<Product> productInventory)
        {
            ProductBatch createdBatch = batch.CreatePalet(productInventory);

            if (createdBatch != null)
            {
                try
                {
                    if (BatchStack == null)
                    {
                        BatchStack = new Stack<ProductBatch>();
                    }

                    BatchStack.Push(createdBatch);
                    BatchStack.SaveJson();
                    Console.WriteLine("Batch received and stacked");
                    Console.WriteLine($"Batch details - Name: {createdBatch.Name}, ID: {createdBatch.Id}, Quantity: {createdBatch.Quantity}");
                    Console.WriteLine($"Total batches waiting: {BatchStack.Count()}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Error creating batch. Operation canceled.");
            }
        }
        else
        {
            Console.WriteLine("This inventory type is not compatible with Product batches.");
        }
    }

    public void RestockFromMerchandise()
    {
        if (BatchStack == null || BatchStack.IsEmpty())
        {
            Console.WriteLine("No merchandise batches waiting.");
            return;
        }

        try
        {
            ProductBatch topBatch = BatchStack.Peek();
            Console.WriteLine($"Batch at top of stack:");
            Console.WriteLine($"Name: {topBatch.Name}");
            Console.WriteLine($"ID: {topBatch.Id}");
            Console.WriteLine($"Quantity: {topBatch.Quantity}");

            Console.WriteLine("Do you want to process this batch?: ");
            Console.WriteLine("1.Yes");
            Console.WriteLine("2.No");
            string option = Console.ReadLine();
            bool isValidOption = false;
            while (!isValidOption)
            {

                if (option == "1")
                {
                    ProductBatch batchToProcess = BatchStack.Pop();
                    BatchStack.SaveJson();

                    bool productFound = false;
                    for (int i = 0; i < Count; i++)
                    {
                        if (Products[i] is Product product && product.Id == batchToProcess.Id)
                        {
                            int previousStock = product.Stock;
                            product.Stock += batchToProcess.Quantity;
                            Console.WriteLine($"Stock updated for '{product.Name}':");
                            Console.WriteLine($"Previous stock: {previousStock}");
                            Console.WriteLine($"Added quantity: {batchToProcess.Quantity}");
                            Console.WriteLine($"Current stock: {product.Stock}");
                            productFound = true;
                            break;
                        }
                    }

                    if (!productFound)
                    {
                        Console.WriteLine($"Product with ID {batchToProcess.Id} not found in inventory.");
                        Console.WriteLine("Creating new product from batch information...");

                        if (Count == Capacity)
                        {
                            Resize();
                        }

                        decimal price = 0;
                        bool validPrice = false;
                        while (!validPrice)
                        {
                            Console.Write("Enter the price for this new product: ");
                            string priceLine = Console.ReadLine();
                            if (!string.IsNullOrEmpty(priceLine) && decimal.TryParse(priceLine, out price) && price >= 0)
                            {
                                validPrice = true;
                            }
                            else
                            {
                                Console.WriteLine("Error. Enter a valid price (0 or greater):");
                            }
                        }

                        Product newProduct = new Product
                        {
                            Name = batchToProcess.Name,
                            Id = batchToProcess.Id,
                            Price = price,
                            Stock = batchToProcess.Quantity
                        };

                        Products[Count] = (T)(object)newProduct;
                        Count++;

                        Console.WriteLine($"New product created and added to inventory:");
                        Console.WriteLine($"Name: {newProduct.Name}");
                        Console.WriteLine($"ID: {newProduct.Id}");
                        Console.WriteLine($"Price: ${newProduct.Price}");
                        Console.WriteLine($"Initial stock: {newProduct.Stock}");
                    }

                    SaveJson();
                    Console.WriteLine($"Remaining batches waiting: {BatchStack.Count()}");
                }
                else
                {
                    Console.WriteLine("Operation canceled.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Remember {ex.Message}");
        }
    }

    public void ShowMerchandiseStack()
    {
        if (BatchStack == null || BatchStack.IsEmpty())
        {
            Console.WriteLine("No batches waiting.");
            return;
        }

        Console.WriteLine($"Total batches waiting: {BatchStack.Count()}");

        try
        {
            ProductBatch topBatch = BatchStack.Peek();
            Console.WriteLine($"Next batch to process (top of stack):");
            Console.WriteLine($"Name: {topBatch.Name}");
            Console.WriteLine($"ID: {topBatch.Id}");
            Console.WriteLine($"Quantity: {topBatch.Quantity}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

