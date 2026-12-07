using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public List<Products> products;
        public List<String> sort;
        public List<String> filt;
        public List<Products> SearchedList;
        public MainPage()
        {
            InitializeComponent();
            Loaded += Page_Loaded;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            products = Core.context.Products.Where(p => p.isFrozen == false).ToList();
            ProdList.ItemsSource = products;

            sort = new List<String>()
            {
                "Без сортировки",
                "По возрастанию",
                "По убыванию",
                "По цене",
                "По действующей скидке"
            };
            SortBox.ItemsSource = sort;

            filt = new List<string>()
            {
                "Все диапазоны",
                "0-11,99%",
                "12-18,99%",
                ">19%"
            };

            FiltrBox.ItemsSource = filt;

            FiltrBox.SelectedIndex = 0;
            SortBox.SelectedIndex = 0;

            if (UserData.curUser != null && (UserData.curUser.RoleId == 1 || UserData.curUser.RoleId == 2))
            {
                SearchPanel.Visibility = Visibility.Visible;
            }

            if (UserData.curUser != null && UserData.curUser.RoleId == 1)
            {
                AddProd.Visibility = Visibility.Visible;
                OrderBtn.Visibility = Visibility.Visible;
            }

            RefreshList();
        }
        //private void PageLoad()
        //{
        //    products = Core.context.Products.Where(p => p.isFrozen == false).ToList();
        //    ProdList.ItemsSource = products;

        //    suppliers = Core.context.Supplier.Select(x => x.Name).ToList();
        //    suppliers.Insert(0, "Все поставщики");
        //    FiltrBox.ItemsSource = suppliers;

        //    sort = new List<String>()
        //    {
        //        "Без сортировки",
        //        "По возрастанию",
        //        "По убыванию",
        //        "По цене"
        //    };
        //    SortBox.ItemsSource = sort;

        //    FiltrBox.SelectedIndex = 0;
        //    SortBox.SelectedIndex = 0;

        //    if (UserData.curUser != null && (UserData.curUser.RoleId == 1 || UserData.curUser.RoleId == 2))
        //    {
        //        SearchPanel.Visibility = Visibility.Visible;
        //    }

        //    if (UserData.curUser != null && UserData.curUser.RoleId == 1)
        //    {
        //        AddProd.Visibility = Visibility.Visible;
        //        OrderBtn.Visibility = Visibility.Visible;
        //    }

        //    RefreshList();
        //}
        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            UserData.curUser = null;
            NavigationService.Navigate(new AuthPage());
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            GlobalSearch();
        }

        private void FiltrBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            GlobalSearch();
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            GlobalSearch();
        }

        public void GlobalSearch()
        {
            var SearchedText = SearchBox.Text;
            SearchedList = products;

            if (!string.IsNullOrEmpty(SearchedText))
            {
                SearchedList = SearchedList.Where(l => l.Name.ToLower().Contains(SearchedText.ToLower()) 
                                                    || l.ProductCategory.Name.ToLower().Contains(SearchedText.ToLower())
                                                    || l.Description.ToLower().Contains(SearchedText.ToLower())
                                                    || l.Manufacturer.Name.ToLower().Contains(SearchedText.ToLower())
                                                    || l.Supplier.Name.ToLower().Contains(SearchedText.ToLower())
                                                    ).ToList();
            }

            if (SortBox.SelectedItem is string SortType && SortType != "Без сортировки")
            {
                switch (SortType)
                {
                    case "По возрастанию":
                        SearchedList = SearchedList.OrderBy(l => l.QuantityInStock).ToList();
                        break;
                    case "По убыванию":
                        SearchedList = SearchedList.OrderByDescending(l => l.QuantityInStock).ToList();
                        break;
                    case "По цене":
                        SearchedList = SearchedList.OrderBy(l => l.Price).ToList();
                        break;
                    case "По действующей скидке":
                        SearchedList = SearchedList.OrderBy(l => l.Discount).ToList();
                        break;

                }
            }
            if (FiltrBox.SelectedItem is string FiltrType && FiltrType != "Все диапазоны")
            {
                //SearchedList = SearchedList.Where(s => s.Supplier.Name.ToLower() == FiltrType.ToLower()).ToList();
                switch (FiltrType)
                {
                    case "0-11,99%":
                        SearchedList = SearchedList.Where(f => f.Discount > 0 && f.Discount<11.99).ToList();
                        break;
                    case "12-18,99%":
                        SearchedList = SearchedList.Where(f => f.Discount > 12 && f.Discount < 18.99).ToList();
                        break;
                    case ">19%":
                        SearchedList = SearchedList.Where(f => f.Discount > 19).ToList();
                        break;

                }
            }


            ProdList.ItemsSource = SearchedList;

        }

        private void AddProd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditProductPage(null));

        }

        private void RefreshList()
        {
            ProdList.Items.Refresh();
        }

        private void OrderBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderPage());
        }

        private void ProdList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (UserData.curUser != null && UserData.curUser.RoleId == 1)
            {

                ListBox listBox = sender as ListBox;
                Products editpr = listBox.SelectedItem as Products;

                if (editpr != null)
                {
                    NavigationService.Navigate(new EditProductPage(editpr));

                }
            }
        }

    }
}
