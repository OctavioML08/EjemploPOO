using System.Collections;
using System.Data;
using System.Text.Json;
using System.IO;

//P1_Molina_Alejandro/Magaña_Octavio
class Stack<T>
{
    private int _top;
    public int Top
    {
        get { return _top; }
        set { _top = value; }
    }

    private T[] _productStack;
    public T[] ProductStack
    {
        get { return _productStack; }
        set { _productStack = value; }
    }

    private string _filePath;
    private string _originalFilePath = "DataJson/pedidos.JSON";
    private string _tempFilePath = "DataJson/tempPedidos.JSON";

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

    public Stack()
    {
        ProductStack = new T[100];
        Top = -1;
        InitializeTemporaryFiles();
        _filePath = _tempFilePath;
    }

    public void Push(T product)
    {
        if (Top >= ProductStack.Length - 1)
        {
            throw new Exception("The stack is full.");
        }
        ProductStack[++Top] = product;
    }

    public T Pop()
    {
        if (IsEmpty())
        {
            throw new Exception("The stack is empty.");
        }
        T product = ProductStack[Top];
        ProductStack[Top--] = default(T);
        return product;
    }

    public bool IsEmpty() => _top == -1;

    public int Count()
    {
        return Top + 1;
    }

    public T Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("The stack is empty");
        }
        return ProductStack[Top];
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
                    T[]? loadedItems = JsonSerializer.Deserialize<T[]>(jsonString);
                    if (loadedItems != null)
                    {
                        _top = -1;
                        if (loadedItems.Length > ProductStack.Length)
                        {
                            ProductStack = new T[loadedItems.Length * 2];
                        }
                        for (int i = 0; i < loadedItems.Length; i++)
                        {
                            if (loadedItems[i] != null)
                            {
                                Push(loadedItems[i]);
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading JSON data from stack: {ex.Message}");
        }
    }

    public void SaveJson()
    {
        try
        {
            if (IsEmpty())
            {
                File.WriteAllText(_filePath, "[]");
                return;
            }
            T[] itemsToSave = new T[Count()];
            for (int i = 0; i < Count(); i++)
            {
                itemsToSave[i] = ProductStack[i];
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(itemsToSave, options);
            File.WriteAllText(_filePath, jsonString);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving JSON data from stack: {ex.Message}");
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
            Console.WriteLine($"Error saving batches changes: {ex.Message}");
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

            Top = -1;
            ProductStack = new T[100];
            LoadJson();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading original batches data: {ex.Message}");
        }
    }
}