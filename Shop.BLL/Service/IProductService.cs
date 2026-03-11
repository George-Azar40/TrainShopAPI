using Shop.DAL.DTO.Request;
using Shop.DAL.DTO.Response;
using Shop.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Shop.BLL.Service
{
    public interface IProductService
    {
        Task<ProductResponse> Create(ProductRequest request);
        Task<List<ProductResponse>> GetAllProducts();
        Task<List<ProductResponse>> DeleteAllProducts();

        Task<ProductResponse> GetOne(Expression<Func<Product, bool>> item);
    }
}
