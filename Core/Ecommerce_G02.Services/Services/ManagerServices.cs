using AutoMapper;
using Ecommerce_G02.Abstractions.IServices;
using Ecommerce_G02.Domain.Contacts.IUOW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_G02.Services.Services
{
    public class ManagerServices(IMapper map, IUnitOfWork uow) : IManagerServices
    {
        private readonly Lazy<IproductServices> LazyProduct_services = new Lazy<IproductServices>(() => new ProductServices(uow, map));
        public IproductServices ProductServices => LazyProduct_services.Value;
    }
}
