using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Application.DTOs.Products
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public string ProductBrand { get; set; } = default!;
        public string ProductType { get; set; } = default!;
    }
}
