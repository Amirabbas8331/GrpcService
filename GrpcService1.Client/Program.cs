using Grpc.Net.Client;
using GrpcService1.Protos;

string address = "https://localhost:7181";
var channel = GrpcChannel.ForAddress(address);

var client = new ProductRepository.ProductRepositoryClient(channel);
var request = new ListOfProduct();
request.Products.AddRange([
    new Product
    {
        Name = "iPhone 16 Pro Max",
        Price = 13500000,
        CategoryId = 1 
    },
    new Product
    {
        Name = "Lenovo Legion 7i",
        Price = 17000000,
        CategoryId = 2 
    },
    new Product
    {
        Name = "Google Pixel 9 Pro",
        Price = 11000000,
        CategoryId = 1 
    },
    new Product
    {
        Name = "MSI Stealth 16 Studio",
        Price = 16000000,
        CategoryId = 2 
    }
]);
Console.WriteLine("Enter any key to start");
Console.ReadLine();
var result=await client.AddProductListAsync(request);
Console.WriteLine($"{result.Success}------{result.Message}");
Console.ReadLine();



/*
 
Console.WriteLine("Please enter your Id?");
 int.TryParse(Console.ReadLine(),out var id);
var response =await client.GetProductAsync(new GetProductRequestDto() { Id=id });
Console.WriteLine("******************************");
Console.WriteLine($"Id={response.Id}");
Console.WriteLine($"Name={response.Name}");
Console.WriteLine($"Price={response.Price}");
 */