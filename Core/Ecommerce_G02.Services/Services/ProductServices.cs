using AutoMapper;
using Ecommerce_G02.Abstractions.IServices;
using Ecommerce_G02.Domain.Contacts.IUOW;
using Ecommerce_G02.Domain.Models.Products;
using Ecommerce_G02.Shared.DTOs.ProductsDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_G02.Services.Services
{
    public class ProductServices(IUnitOfWork _UnitOfWork,IMapper _Mapper) : IproductServices
    {
        public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
        {
            var repo=_UnitOfWork.GetReposatory<ProductBrand,int>();
            var Brands = await  repo.GetAllAsync();
           var BrandsDto= _Mapper.Map<IEnumerable<ProductBrand>,IEnumerable<BrandDto>>(Brands);
            return BrandsDto;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductAsync()
        {
            var products = await _UnitOfWork.GetReposatory<Product, int>().GetAllAsync();
            var ProductsDto = _Mapper.Map<IEnumerable<Product>, IEnumerable<ProductDto>>(products);
            return ProductsDto;
        }

        public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
        {
            var types = await _UnitOfWork.GetReposatory<ProductType, int>().GetAllAsync();
            var typedto = _Mapper.Map<IEnumerable<ProductType>, IEnumerable<TypeDto>>(types);
            return typedto;
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {

            var product = await _UnitOfWork.GetReposatory<Product, int>().GetByIdAsync(id);
            var productdto = _Mapper.Map<Product,ProductDto>(product);
            return productdto;

        }
    }
}
