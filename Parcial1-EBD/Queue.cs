using System.Data;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.IO;

//P1_Molina_Alejandro/Magaña_Octavio
class Queue<T>
{
    private int _count;
    public int Count
    {
        get { return _count; }
        set { _count = value; }
    }

    private int _front;
    public int Front
    {
        get { return _front; }
        set { _front = value; }
    }

    private T[] _orders;
    public T[] Orders
    {
        get { return _orders; }
        set { _orders = value; }
    }

    private string _filePath;
    private string _originalFilePath = "DataJson/ordenes.JSON";
    private string _tempFilePath = "DataJson/tempOrdenes.JSON";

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
            Console.WriteLine($"Error initializing temporary files for orders: {ex.Message}");
        }
    }

    public void LoadJson()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                string jsonString = File.ReadAllText(_filePath);
                if (!string.IsNullOrEmpty(jsonString))
                {
                    T[]? loadedProducts = JsonSerializer.Deserialize<T[]>(jsonString);
                    if (loadedProducts != null)
                    {
                        Count = 0;
                        Front = 0;
                        for (int i = 0; i < loadedProducts.Length; i++)
                        {
                            if (loadedProducts[i] != null)
                            {
                                this.Enqueue(loadedProducts[i]);
                            }
                        }
                        Console.WriteLine($"Se cargaron {Count} órdenes pendientes");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading JSON data: {ex.Message}");
        }
    }

    public void SaveJson()
    {
        try
        {
            T[] ordersToSave = ToArray();
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(ordersToSave, options);

            string directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(_filePath, jsonString);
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
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving orders changes: {ex.Message}");
        }
    }

    public void LoadOriginalData()
    {
        try
        {
            if (File.Exists(_originalFilePath))
            {
                File.Copy(_originalFilePath, _tempFilePath, true);
            }

            Count = 0;
            Front = 0;
            Orders = new T[10];
            LoadJson();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading original orders data: {ex.Message}");
        }
    }

    public T[] ToArray()
    {
        if (Count == 0)
        {
            return new T[0];
        }

        T[] result = new T[Count];
        for (int i = 0; i < Count; i++)
        {
            int index = (Front + i) % Orders.Length;
            result[i] = Orders[index];
        }
        return result;
    }

    public Queue()
    {
        Orders = new T[10];
        Count = 0;
        Front = 0;
        InitializeTemporaryFiles();
        _filePath = _tempFilePath;
    }

    private void Resize()
    {
        int newSize = Orders.Length * 2;
        T[] newOrders = new T[newSize];
        for (int i = 0; i < Count; i++)
        {
            newOrders[i] = Orders[(Front + i) % Orders.Length];
        }
        Orders = newOrders;
        Front = 0;
    }

    public void Enqueue(T product)
    {
        if (Count == Orders.Length)
        {
            Resize();
        }
        int rear = (Front + Count) % Orders.Length;
        Orders[rear] = product;
        Count++;
    }

    public T Dequeue()
    {
        if (Count == 0)
        {
            return default(T);
        }
        T firtsOrder = Orders[Front];
        Orders[Front] = default(T);
        Front = (Front + 1) % Orders.Length;
        Count--;
        return firtsOrder;
    }

    public T Peek()
    {
        if (Count == 0)
        {
            return default(T);
        }
        return Orders[Front];
    }

    public void ShowQueue()
    {
        if (Count == 0)
        {
            Console.WriteLine("No orders pending.");
            return;
        }

        for (int i = 0; i < _count; i++)
        {
            int index = (Front + i) % Orders.Length;
            Console.WriteLine($"Order {i + 1}:");
            if (Orders[index] is Product product)
            {
                Console.WriteLine($"Name:{product.Name}");
                Console.WriteLine($"Quantity:{product.Stock}");
                Console.WriteLine("---------------------------------");
            }
        }
        Console.WriteLine($"Total orders:{Count}");
    }

    public bool IsEmpty()
    {
        if (Count == 0)
        {
            return true;
        }
        return false;
    }
}