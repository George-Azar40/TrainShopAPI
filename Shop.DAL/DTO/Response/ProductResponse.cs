using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.DAL.DTO.Response
{
    public class ProductResponse
    {
        public List<ProductTranslationResponse> Translations {  get; set; } = new List<ProductTranslationResponse>();

    }
}
