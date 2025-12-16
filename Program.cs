using CCP.DBContext;
using CCP.Models;
using Microsoft.EntityFrameworkCore;

namespace CCP;

public class Program
{
    private static AppDbContext db = new AppDbContext();
   

    static  void Main(string[] args)
    {

        // Ensure DB exists
        // db.Database.EnsureCreated();

        // Add at least one product
        Logging("Check if there at eleast one record");

        if (!db.Products.Any())
        {
            db.Products.Add(new Product { Name = "Phone", Stock = 1 });
            db.SaveChanges();
            Console.WriteLine("User added.");
        }

        Logging("Get the first product");
        var product = db.Products.First();


        TryDecreaseStock(product.Id, 1);


    }

    public static  bool TryDecreaseStock(long productId, int amount)
    {
        using var tx =  db.Database.BeginTransaction();

        Logging($"Get data of the prodcut with id = {productId}");
        var product = db.Products
            .Where(p => p.Id == productId)
            .First();

        if (product.Stock < amount)
            return false;

        product.Stock -= amount;

        try
        {
            Logging($"Update data of the first prodcut with id = {productId}");
            db.SaveChanges();
            tx.Commit();
            return true;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            // Someone updated the row first
            tx.Rollback();
            return false;
        }
    }

    private static void Logging(string message) {

        Console.WriteLine($"----------{message}------------------------------");
    }
}
