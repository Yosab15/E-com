using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.core.Interfaces
{
    public interface IUnitOfWork
    {
        public ICategoryRepositry CategoryRepositry { get;}
        public IPhotoRepositry PhotoRepositry { get;}
        public IProductReposiry ProductReposiry { get;}
        public ICustomerBasketRepositry CustomerBasket { get; }
        public IAuth Auth { get; }
    }
}
