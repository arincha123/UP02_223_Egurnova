using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Toys
{
    public partial class Products
    {
        //public string CoverPath => PhotoPath == null ? "/images/picture.png" : $"/images/{PhotoPath}";

        private string _coverPathImg = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", "picture.png");
        public string CoverPathImg
        {
            get
            {
                var covPath = PhotoPath == null ? _coverPathImg : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", PhotoPath);

                return File.Exists(covPath) ? covPath : _coverPathImg;
            }
            set
            {
                _coverPathImg = value;
            }
        }

        public bool DiscountMore17 => Discount > 17;
        public bool DiscountIsExist => Discount > 0;
        public decimal ReducePrice => DiscountIsExist? Price - ((Price*Discount)/100) : Price;
        public bool ProdOutOfStock => QuantityInStock == 0;

        
    }
}
