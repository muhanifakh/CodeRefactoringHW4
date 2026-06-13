using AutoServiceApp.Models;

namespace AutoServiceApp.Services;

public class PartService
{
    public Part Add(List<Part> parts, string name, string article, decimal price, int stock)
    {
        var p = new Part { Name = name, Article = article, Price = price, Stock = stock };
        parts.Add(p);
        return p;
    }

    public void Update(Part part, string name, string article, decimal price, int stock)
    {
        part.Name = name;
        part.Article = article;
        part.Price = price;
        part.Stock = stock;
    }

    public void Delete(Part p, List<Part> parts) => parts.Remove(p);
}