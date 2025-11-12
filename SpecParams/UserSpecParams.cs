using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session17Api.SpecificationParams
{
    public class UserSpecParams 
    {
        private const int MaxSize = 15;

        private int pagesize = 5;
        public int PageIndex { set; get; } = 1;
        public int PageSize
        {
            get { return pagesize; }
            set { pagesize = value > MaxSize ? MaxSize : value; }
        }

      
       
        public string? SearchName { get; set; }
    }
}
