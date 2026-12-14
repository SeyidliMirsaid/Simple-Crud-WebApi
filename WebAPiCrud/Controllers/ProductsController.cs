using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using WebAPiCrud.Entity;

namespace WebAPiCrud.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        public static ICollection<Product> products = new List<Product>()
        {
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Price = 993.99,
                Category = "Electronics",
                Stock = 10,
                CreateDate = DateTime.Now.AddDays(-30),
                IsAvailable = true
            },
            new Product
            {
                Id = 2,
                Name = "Smartphone",
                Price = 499.99,
                Category = "Electronics",
                Stock = 20,
                CreateDate = DateTime.Now.AddDays(-20),
                IsAvailable = true
            },
            new Product
            {
                Id = 3,
                Name = "Headphones",
                Price = 199.99,
                Category = "Accessories" ,
                Stock = 15,
                CreateDate = DateTime.Now.AddDays(-10),
                IsAvailable = false
            }
        };

        [HttpGet]
        public IEnumerable<Product> GetAllProducts()
        {
            return products;
        }

        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound($"There is no such a product number {id} in database");
            }
            return Ok(product);
        }

        [HttpPost]
        public IActionResult CreateProduct([FromForm] Product pro)
        {
            if (pro == null)
            {
                return BadRequest("Data has not been entered");
            }

            var newProduct = new Product
            {
                Id = products.Max(p => p.Id) + 1,
                Name = pro.Name,
                Price = pro.Price,
                Discount = pro.Discount,
                Category = pro.Category,
                Stock = pro.Stock,
                IsAvailable = pro.IsAvailable
            };
          
            products.Add(newProduct);

            return StatusCode(201, newProduct);

            //return StatusCode(StatusCodes.Status201Created, newProduct);
            //return Ok(pro);
            //return CreatedAtAction(nameof(CreateProduct), new { id = pro.Id }, pro);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var selectedProduct = products.FirstOrDefault(p => p.Id == id);
            if (selectedProduct is null)
            {
                return NotFound("The product hasn't been found");
            }
            products.Remove(selectedProduct);
            return Ok(selectedProduct);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, [FromForm] Product pro)
        {
            var selectedProduct = products.FirstOrDefault(p => p.Id == id);
            if (selectedProduct is null)
            {
                return NotFound("The product hasn't been found");
            }
            selectedProduct.Name = pro.Name;
            selectedProduct.Price = pro.Price;
            selectedProduct.Discount = pro.Discount;
            selectedProduct.Category = pro.Category;
            selectedProduct.Stock = pro.Stock;
            selectedProduct.IsAvailable = pro.IsAvailable;
            return Ok(selectedProduct);
        }
        
        [HttpGet("{TitlePr}")]
        public ActionResult<Product> Search(string TitlePr)
        {
            //var result = products.FirstOrDefault(b => b.Name.Equals(TitlePr, StringComparison.OrdinalIgnoreCase));
        
            var result = products.Where(b => b.Name.Contains(TitlePr, StringComparison.OrdinalIgnoreCase)).ToList();
            return Ok(result);
        }
    }
}

