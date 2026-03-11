using Shop.DAL.DTO.Response;
using Shop.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Shop.DAL.Repository
{
    public interface IGenericRepo<T> where T : class
    {
        Task<T> Create(T entity);
        Task<List<T>> GetAllProducts(string[]? includes = null);
        Task<List<T>> DeleteAllProducts();
        Task<T?> GetOne(Expression<Func<T, bool>> item, string[]? includes = null);
    }
}
