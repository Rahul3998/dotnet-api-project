
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static List<string> products = new() { "Laptop", "Phone" };

    [HttpGet]
    public IEnumerable<string> Get() => products;

    [HttpPost]
    public IActionResult Post([FromBody] string product)
    {
        products.Add(product);
        return Ok(products);
    }
}
