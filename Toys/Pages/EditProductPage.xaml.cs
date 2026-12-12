using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Toys.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditProductPage.xaml
    /// </summary>
    public partial class EditProductPage : Page
    {
        public Products CurProd { get; set; }
        private bool IsNew;
        private List<String> productCategories;
        private List<String> productSuppliers;
        private List<String> productManufs;
        private string _selectedImagePath = null;


        public EditProductPage(Products prod)
        {
            if (prod == null)
            {
                IsNew = true;
                CurProd = new Products();
            }
            else
            {
                IsNew = false;
                CurProd = prod;

            }

            InitializeComponent();
            DataContext = this;
            Loaded += (s, e) => Page_Loaded(s, e);

            LoadFormData();

        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (IsNew)
            {
                Path.Text = null;
                ProdName.Text = null;
                ProdDesc.Text = null;
                ProdPrice.Text = null;
                ProdUnit.Text = null;
                ProdQuant.Text = null;
                ProdDis.Text = null;


                ProdCat.SelectedItem = null;
                ProdManuf.SelectedItem = null;
                ProdSup.SelectedItem = null;
                SaveBtn.Content = "Добавить товар";


            }
            else
            {
                ProdID.Text = CurProd.Id.ToString();
                ProdID.Visibility = Visibility.Visible;
                IDTEXT.Visibility = Visibility.Visible;
                Path.Text = CurProd.PhotoPath;
                ProdName.Text = CurProd.Name;
                ProdCat.SelectedItem = ProdCat.Items.Cast<String>().FirstOrDefault(pc => CurProd.ProductCategory.Name == pc);
                ProdDesc.Text = CurProd.Description;
                ProdManuf.SelectedItem = ProdManuf.Items.Cast<String>().FirstOrDefault(pm => pm == CurProd.Manufacturer.Name);


                ProdSup.SelectedItem = ProdSup.Items.Cast<String>().FirstOrDefault(pc => pc == CurProd.Supplier.Name);
                ProdPrice.Text = CurProd.Price.ToString();
                ProdUnit.Text = CurProd.UnitOFMeasure.ToString();
                ProdQuant.Text = CurProd.QuantityInStock.ToString();
                ProdDis.Text = CurProd.Discount.ToString();
                SaveBtn.Content = "Сохранить";
            }
        }

        private void LoadFormData()
        {
            productCategories = Core.context.ProductCategory.Select(x => x.Name).ToList();
            ProdCat.ItemsSource = productCategories;

            productManufs = Core.context.Manufacturer.Select(x => x.Name).ToList();
            ProdManuf.ItemsSource = productManufs;

            productSuppliers = Core.context.Supplier.Select(x => x.Name).ToList();
            ProdSup.ItemsSource = productSuppliers;
        }

        private void AddPhotoBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "Картинки (*.png;*.jpg)|*.png;*.jpg";

            if (dialog.ShowDialog() == true)
            {
                _selectedImagePath = dialog.FileName;
                Path.Text = System.IO.Path.GetFileName(_selectedImagePath);
            }
        }

        /// <summary>
        /// Сохраняет новую картинку в папке всех обложек товаров и удаляет старую (ту, которая была у товара ранее).
        /// </summary>
        private void SaveImg()
        {
            string targetDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            if (!System.IO.Directory.Exists(targetDir))
                System.IO.Directory.CreateDirectory(targetDir);

            if (!string.IsNullOrWhiteSpace(CurProd.PhotoPath) && CurProd.PhotoPath != "picture.png")
            {
                string oldPath = System.IO.Path.Combine(targetDir, CurProd.PhotoPath);
                if (System.IO.File.Exists(oldPath))
                {
                    try
                    {
                        System.IO.File.Delete(oldPath);
                    }
                    catch (Exception)
                    {
                    }
                }
            }

            string fileName = System.IO.Path.GetFileName(_selectedImagePath);
            string destPath = System.IO.Path.Combine(targetDir, fileName);

            System.IO.File.Copy(_selectedImagePath, destPath, true);

            CurProd.PhotoPath = fileName;
        }
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(ProdName.Text))
            {
                MessageHelper.ShowWarning("Введите наименование товара.");
                ProdName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(ProdDesc.Text))
            {
                MessageHelper.ShowWarning("Введите описание товара.");
                ProdDesc.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(ProdUnit.Text))
            {
                MessageHelper.ShowWarning("Введите единицу измерения.");
                ProdUnit.Focus();
                return false;
            }

            if (ProdCat.SelectedItem == null)
            {
                MessageHelper.ShowWarning("Выберите категорию товара.");
                return false;
            }

            if (ProdManuf.SelectedItem == null)
            {
                MessageHelper.ShowWarning("Выберите производителя.");
                return false;
            }

            if (ProdSup.SelectedItem == null)
            {
                MessageHelper.ShowWarning("Выберите поставщика.");
                return false;
            }

            if (!decimal.TryParse(ProdPrice.Text, out decimal price) || price < 0)
            {
                MessageHelper.ShowWarning("Введите корректную цену (не может быть отрицательной).");
                ProdPrice.Focus();
                return false;
            }

            if (!int.TryParse(ProdQuant.Text, out int quantity) || quantity < 0)
            {
                MessageHelper.ShowWarning("Введите корректное количество на складе (не может быть отрицательным).");
                ProdQuant.Focus();
                return false;
            }

            if (!int.TryParse(ProdDis.Text, out int discount) || discount < 0)
            {
                MessageHelper.ShowWarning("Введите корректную скидку (не может быть отрицательной).");
                ProdDis.Focus();
                return false;
            }

            return true;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateFields())
                {
                    return;
                }

                if (_selectedImagePath != null)
                {
                    var bmp = new System.Windows.Media.Imaging.BitmapImage(new Uri(_selectedImagePath));
                    if (bmp.PixelWidth > 300 || bmp.PixelHeight > 200)
                    {
                        MessageHelper.ShowWarning("Размер фото не должен превышать 300x200 пикселей!");
                        return;
                    }

                    SaveImg();
                }

                
                CurProd.Name = ProdName.Text;
                CurProd.Article = "";
                CurProd.ProductCategoryId = Core.context.ProductCategory.FirstOrDefault(pc => pc.Name == ProdCat.SelectedItem.ToString()).Id;
                CurProd.Description = ProdDesc.Text;
                CurProd.ManufacturerId = Core.context.Manufacturer.FirstOrDefault(pm => pm.Name == ProdManuf.SelectedItem.ToString()).Id;
                CurProd.SupplierId = Core.context.Supplier.FirstOrDefault(pc => pc.Name == ProdSup.SelectedItem.ToString()).Id;
                CurProd.Price = Decimal.Parse(ProdPrice.Text);
                CurProd.UnitOFMeasure = ProdUnit.Text;
                CurProd.QuantityInStock = int.Parse(ProdQuant.Text);
                CurProd.Discount = int.Parse(ProdDis.Text);

                if (IsNew)
                {
                    Core.context.Products.Add(CurProd);
                }

                Core.context.SaveChanges();
                MessageHelper.ShowInfo("Все изменения сохранены");
                NavigationService.Navigate(new MainPage());

            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.Message);
            }

            
        }

        private void DelBtn_Click(object sender, RoutedEventArgs e)
        {
            bool isInOrder = Core.context.ProductsInOrder.Any(p => p.ProductId == CurProd.Id);

            if (isInOrder)
            {
                MessageHelper.ShowError("Этот товар присутствует в заказе, удалить его нельзя.");
                return;
            }

            var res = MessageBox.Show("Вы уверены, что хотите удалить товар", "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res == MessageBoxResult.Yes)
            {
                CurProd.isFrozen = true;
                Core.context.SaveChanges();
                NavigationService.Navigate(new MainPage());
            }
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainPage());
        }

    }
}
