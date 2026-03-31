using Microsoft.AspNetCore.Mvc;
using Restaurante.Shared.DTOs;

namespace Restaurante.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<ProductoDto>> Get()
        {
            var productos = new List<ProductoDto>
            {
                new ProductoDto { Id = 1, Nombre = "Hamburguesa", Precio = 5.99m },
                new ProductoDto { Id = 2, Nombre = "Pizza", Precio = 8.50m }
            };

            return Ok(productos);
        }
    }
}