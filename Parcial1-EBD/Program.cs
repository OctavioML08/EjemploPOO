//P1_Molina_Alejandro/Magaña_Octavio
class Program
{
    static void Main(string[] args)
    {
        bool isRunning = true;
        Inventory<Product> inventoryList = new Inventory<Product>();
        while (isRunning)
        {
            Console.WriteLine("-----Welcome to your inventory manager system-----");
            Console.WriteLine("Select a option:");
            Console.WriteLine("1. Add a product");
            Console.WriteLine("2.Show all products");
            Console.WriteLine("3.Find a product by id");
            Console.WriteLine("4.Update product stock");
            Console.WriteLine("5.Delete a product");
            Console.WriteLine("6.Sort prducts");
            Console.WriteLine("7.Create order");
            Console.WriteLine("8.Show all orders");
            Console.WriteLine("9.Process order");
            Console.WriteLine("10.Receive merchandise");
            Console.WriteLine("11.View the batches");
            Console.WriteLine("12.Restock by the batch");
            Console.WriteLine("13.Save Json");
            Console.WriteLine("14.Load json");
            Console.WriteLine("15.Exit");

            string option = Console.ReadLine() ?? "";
            int optionSelected = int.Parse(option);
            switch (optionSelected)
            {
                case 1:
                    Console.WriteLine("---Add a product---");
                    Product product = new Product();
                    List<Product> validProducts = new List<Product>();
                    for (int i = 0; i < inventoryList.Count; i++)
                    {
                        if (inventoryList.Products[i] is Product p)
                        {
                            validProducts.Add(p);
                        }
                    }
                    product = product.CreateProduct(validProducts);
                    inventoryList.AddProduct(product);
                    Console.WriteLine("The product was added successfully.");
                    break;
                case 2:
                    Console.WriteLine("---Products in inventory---");
                    inventoryList.ShowAllProducts();
                    break;
                case 3:
                    Console.WriteLine("---Find method---");
                    inventoryList.Find();
                    break;
                case 4:
                    Console.WriteLine("---Update stock method---");
                    inventoryList.UpdateStock();
                    break;
                case 5:
                    bool isDeleting = false;
                    Console.WriteLine("---Delete product method---");
                    while (!isDeleting)
                    {
                        Console.WriteLine("Select an option:");
                        Console.WriteLine("1.Delete by id");
                        Console.WriteLine("2.Delete all products");
                        Console.WriteLine("3.Exit");
                        Console.WriteLine("Enter your option:");
                        string deleteOption = Console.ReadLine();
                        if (int.TryParse(deleteOption, out int deleteSelected))
                        {
                            switch (deleteSelected)
                            {
                                case 1:
                                    inventoryList.RemoveProduct();
                                    isDeleting = true;
                                    break;
                                case 2:
                                    inventoryList.RemoveAllProducts();
                                    isDeleting = true;
                                    break;
                                case 3:
                                    isDeleting = true;
                                    break;
                                default:
                                    Console.WriteLine("The option selected is not valid.");
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("The value entered is not valid.");
                        }
                    }
                    break;
                case 6:
                    Console.WriteLine("---Sort products method---");
                    inventoryList.SortProducts();
                    break;
                case 7:
                    Console.WriteLine("---Create order method---");
                    inventoryList.NewOrder();
                    break;
                case 8:
                    Console.WriteLine("---All orders---");
                    inventoryList.ShowAllOrders();
                    break;
                case 9:
                    Console.WriteLine("---Process order method---");
                    inventoryList.ProcessOrder();
                    break;
                case 10:
                    Console.WriteLine("---Recieve merchandise method---");
                    inventoryList.ReceiveMerchandise();
                    break;
                case 11:
                    Console.WriteLine("---All batches---");
                    inventoryList.ShowMerchandiseStack();
                    break;
                case 12:
                    Console.WriteLine("---Restock by the batch method");
                    inventoryList.RestockFromMerchandise();
                    break;
                case 13:
                    Console.WriteLine("---SaveJson method---");
                    Console.WriteLine("Are you sure you want to save all changes?");
                    Console.WriteLine("1.Yes");
                    Console.WriteLine("2.No");
                    Console.WriteLine("Select an option");
                    string select = Console.ReadLine();
                    if (select == "1")
                    {
                        inventoryList.SaveChanges();
                    }
                    else
                    {
                        Console.WriteLine("Operation canceled");
                    }
                    break;
                case 14:
                    Console.WriteLine("---LoadJson method---");
                    Console.WriteLine("Are you sure you want to load all changes?");
                    Console.WriteLine("1.Yes");
                    Console.WriteLine("2.No");
                    Console.WriteLine("Select an option");
                    select = Console.ReadLine();
                    if (select == "1")
                    {
                        inventoryList.LoadOriginalData();
                    }
                    else
                    {
                        Console.WriteLine("Operation canceled");
                    }
                    break;
                case 15:
                    isRunning = false;
                    Console.WriteLine("GoodBye :)");
                    break;
                default:
                    Console.WriteLine("The option selected is not valid.");
                    break;
            }
        }
    }
}