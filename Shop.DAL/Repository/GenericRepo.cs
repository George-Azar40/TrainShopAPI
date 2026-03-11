using Azure.Core;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Shop.DAL.Data;
using Shop.DAL.DTO.Response;
using Shop.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.DAL.Repository
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {

        private readonly ApplicationDbContext _context;
        public GenericRepo(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<T> Create(T entity)
        {
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        public async Task<List<T>> DeleteAllProducts()
        {
            var item = await _context.Set<T>().ToListAsync();

            _context.RemoveRange(item);
            await _context.SaveChangesAsync();

            return item.Adapt<List<T>>();
        }

        public async Task<List<T>> GetAllProducts(string[]? includes = null)
        {
            IQueryable<T> querry = _context.Set<T>();
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    querry = querry.Include(include);
                }
            }
            return await querry.ToListAsync();
        }

        public async Task<T?> GetOne(System.Linq.Expressions.Expression<Func<T, bool>> item, string[]? includes = null)
        {
            IQueryable<T> querry = _context.Set<T>();
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    querry = querry.Include(include);
                }
            }
            return await querry.FirstOrDefaultAsync(item);
        }
    }


}
