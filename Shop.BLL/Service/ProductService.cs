using Mapster;
using Shop.DAL.DTO.Request;
using Shop.DAL.DTO.Response;
using Shop.DAL.Models;
using Shop.DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Shop.BLL.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        public ProductService(IProductRepository productRepository)
        {
            _repository = productRepository;
        }

        public async Task<ProductResponse> Create(ProductRequest request)
        {
            var product = request.Adapt<Product>();

            await _repository.Create(product);
            return product.Adapt<ProductResponse>();

        }

        public async Task<List<ProductResponse>> GetAllProducts()
        {
            var products = await _repository.GetAllProducts(new string[]
            {
                nameof(Product.Translations)
            });

            return products.Adapt<List<ProductResponse>>();
        }

        public async Task<List<ProductResponse>> DeleteAllProducts()
        {
            var products = await _repository.DeleteAllProducts();
            return products.Adapt<List<ProductResponse>>();
        }

        public async Task<ProductResponse> GetOne(Expression<Func<Product,bool>> item)
        {
            var product = await _repository.GetOne(item , new string[]
            {
                nameof(Product.Translations)
            });

            return product.Adapt<ProductResponse>();
        }
        
    }
}
