

Inventory inv = new Inventory();

inv.Addproduct(new Product("aaa",130m));
inv.Addproduct(new Product("bbb",150m));
inv.Addproduct(new Product("ccc",160m));
inv.Addproduct(new Product("ddd",170m));
inv.Addproduct(new Product("eee",180m));
inv.Addproduct(new Product("fff",190m));
inv.Addproduct(new Product("ggg",200m));


Console.WriteLine($"{inv.total()}");

foreach(Product p in inv.Cheaperthan(160m))
{
    Console.WriteLine($"{p.Name}");
}

try
{
    
Product prod1 = new Product("fff",-5);

}
catch(ArgumentException exe)
{
    Console.WriteLine($"{exe.Message}");
}


class Product
{
    public string Name {get; set;}

    private decimal _price;

    public decimal Price
    {
        get
        {
          return  _price;
        }
        set
        {
            if(value < 0)
            {
                throw new ArgumentException("Value cannot be negative");
            }
            _price = value;
        }
    }

    public Product(string name,decimal price)
    {
        Name = name;
        Price = price;
    }

}

class Inventory
{
    private List<Product> products = new List<Product>();

    public bool Addproduct(Product P)
    {
        if(products.Any(p=>p.Name == P.Name))
        {
            return false;
        }
        
        else
        {
            products.Add(P);
            return true;
        }
    }

    public Product? FindMovie(string name)
    {
        return products.FirstOrDefault(m=>m.Name == name);
    }

    public List<Product> Cheaperthan(decimal max)
    {
        
        var list = products.Where(m=>m.Price < max).ToList();
        return list;
    }
    public decimal total()
    {
        decimal sum = products.Sum(p=>p.Price);
        return sum;
    }

}