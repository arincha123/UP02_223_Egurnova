using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Toys
{
    public partial class Products
    {
        public ImageSource CoverPathImg
        {
            get
            {
                string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
                string targetPath = string.IsNullOrWhiteSpace(PhotoPath)
                    ? Path.Combine(imagesDir, "picture.png")
                    : Path.Combine(imagesDir, PhotoPath);

                if (!File.Exists(targetPath))
                    targetPath = Path.Combine(imagesDir, "picture.png");

                if (!File.Exists(targetPath)) return null;

                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad; // Отпускаем файл
                bmp.UriSource = new Uri(targetPath, UriKind.Absolute);
                bmp.EndInit();
                return bmp;
            }
        }

        public bool DiscountMore15 => Discount > 15;
        public bool DiscountIsExist => Discount > 0;
        public decimal ReducePrice => DiscountIsExist? Price - ((Price*Discount)/100) : Price;
        public bool ProdOutOfStock => QuantityInStock == 0;

        
    }
}
