using Azure.Core;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Shop.DAL.Data;
using Shop.DAL.DTO.Request;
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
    public class ProductRepository : GenericRepo<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
