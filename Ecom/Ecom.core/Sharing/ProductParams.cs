using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.core.Sharing
{
    public class ProductParams
    {
        //int? CatrgoryId, int pageSize, int pageNumber, string sort = "Name"
        public string sort { get; set; } = "Name";
        public int? CategoryId { get; set; }
        public string? Search { get; set; }
        public int maxPageSize { get; set; } = 6;
        private int _pageSize=3;

        public int pageSize
        {
            get { return _pageSize; }
            set { _pageSize= value>maxPageSize?maxPageSize:value; }
        }
        public int pageNumber { get; set; } = 1;


    }
}
