using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.DAL.Models
{
    public class Product
    {
        public int Id { get; set; }
        public virtual List<ProductTranslations> Translations { get; set; } = new List<ProductTranslations>();
    }
}
