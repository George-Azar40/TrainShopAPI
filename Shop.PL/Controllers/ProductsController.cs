using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Shop.BLL.Service;
using Shop.DAL.DTO.Request;
using Shop.DAL.DTO.Response;
using Shop.DAL.Models;
using Shop.PL.ProductTranslation;

namespace Shop.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ProductsController(IProductService productServices, IStringLocalizer<SharedResource> localizer)
        {
            _productService = productServices;
            _localizer = localizer;
        }

        //[HttpGet("Juice")]
        //public IActionResult GetJuice()
        //{
        //    return Ok(_localizer["Juice"].Value);
        //}

        //[HttpGet("Milk")]
        //public IActionResult GetMilk()
        //{
        //    return Ok(_localizer["Milk"].Value);
        //}

        //[HttpGet("Bread")]
        //public IActionResult GetBread()
        //{
        //    return Ok(_localizer["Bread"].Value);
        //}

        [HttpPost("")]
        public async Task<IActionResult> Create(ProductRequest request)
        {
            var product = await _productService.Create(request);
            


            return Ok(new
            {
                product,
                message = _localizer["Product Added"].Value
            });
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAllProduct()
        {
            var products =await _productService.GetAllProducts();

            if (products != null)
            return Ok(new
            {
                data = products,
                message = _localizer["Here Are All Products"].Value
            });
            return Ok(new
            {
                message = _localizer["There are no Products Here"].Value
            });
        }

        [HttpDelete("")]
        public async Task<IActionResult> DeleteAll()
        {
            var products = await _productService.DeleteAllProducts();

            return Ok(new
            {
                products,
                message = _localizer["All Product Deleted"].Value
            });
        }

        [HttpGet("{id}")]
        public async Task<ProductResponse> GetbyId(int id)
        {
            return  await _productService.GetOne(c => c.Id == id) ;
        }



    }
}
