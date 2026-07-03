using Laboratorio16B.Models;
using Laboratorio16B.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MiApi.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private static readonly List<Product> products = new()
        {
            new Product { Id = 1, Name = "Laptop", Price = 3500 },
            new Product { Id = 2, Name = "Mouse", Price = 80 },
            new Product { Id = 3, Name = "Keyboard", Price = 150 }
        };

        // Público
        [HttpGet]
        [AllowAnonymous]
        public List<Product> GetProducts()
        {
            return products;
        }

        // Requiere autenticación
        [HttpGet("featured")]
        [Authorize]
        public List<Product> GetFeaturedProducts()
        {
            return products.Where(p => p.Price >= 100).ToList();
        }

        // Solo Administrador
        [HttpGet("inventory")]
        [Authorize(Roles = "Administrator")]
        public InventoryResponse GetInventory()
        {
            return new InventoryResponse
            {
                TotalProducts = products.Count,
                Products = products
            };
        }
    }

}