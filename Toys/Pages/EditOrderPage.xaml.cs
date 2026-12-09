using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для EditOrderPage.xaml
    /// </summary>
    public partial class EditOrderPage : Page
    {
        private Order curOrder {  get; set; }
        private bool isNew;
        private List<String> ordStats;
        private List<String> ordPoints;
        public EditOrderPage(Order order)
        {
            if (order == null)
            {
                isNew = true;
                curOrder = new Order();
            }
            else
            {
                isNew = false;
                curOrder = order;
            }
            
            InitializeComponent();
            DataContext = this;

            LoadOrder();
        }

        /// <summary>
        /// Выводим информацию о имеющихся ПВЗ и статусах заказа, а также в зависимости от того изменяем или создаём новый загружаем информацию о заказе.
        /// </summary>
        private void LoadOrder()
        {
            ordStats = Core.context.OrderStatus.Select(os => os.Name).ToList();
            OrdStat.ItemsSource = ordStats;

            ordPoints = Core.context.PickupPoint.Select(op => op.Name).ToList();
            OrdAdres.ItemsSource = ordPoints;


            if (isNew)
            {
                OrdName.Text = null;
                OrdAdres.SelectedItem = null;
                OrdStat.SelectedIndex = 0;
                OrderDate.SelectedDate = DateTime.Now;
                DeliveryDate.SelectedDate = null;

                SaveBtn.Content = "Добавить заказ";
            }
            else
            {
                OrdName.Text = curOrder.Article;
                OrdStat.SelectedItem = OrdStat.Items.Cast<String>().FirstOrDefault(os => os == curOrder.OrderStatus.Name);
                OrdAdres.SelectedItem = OrdAdres.Items.Cast<String>().FirstOrDefault(oa => oa == curOrder.PickupPoint.Name);
                OrderDate.SelectedDate = curOrder.OrderDate;
                DeliveryDate.SelectedDate = curOrder.DeliveryDate;

                SaveBtn.Content = "Сохранить";
            }

        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (OrderDate.SelectedDate == null)
            {
                MessageHelper.ShowWarning("Пожалуйста, выберите дату заказа");
                return;
            }

            if (DeliveryDate.SelectedDate == null)
            {
                MessageHelper.ShowWarning("Пожалуйста, выберите дату выдачи");
                return;
            }

            if (DeliveryDate.SelectedDate < OrderDate.SelectedDate)
            {
                MessageHelper.ShowWarning("Дата выдачи не может быть раньше даты заказа");
                return;
            }
            try
            {
                curOrder.Article = OrdName.Text;
                curOrder.OrderDate = OrderDate.SelectedDate.Value;
                curOrder.DeliveryDate = DeliveryDate.SelectedDate.Value;

                string selectedStatus = OrdStat.SelectedItem?.ToString();
                string selectedAddress = OrdAdres.SelectedItem?.ToString();

                if (selectedStatus != null)
                {
                    curOrder.OrderStatusId = Core.context.OrderStatus.FirstOrDefault(x => x.Name == selectedStatus)?.Id ?? 0;
                }

                if (selectedAddress != null)
                {
                    curOrder.PickupPointId = Core.context.PickupPoint.FirstOrDefault(x => x.Name == selectedAddress)?.Id ?? 0;
                }

                if (isNew)
                {
                    Core.context.Order.Add(curOrder);
                }

                Core.context.SaveChanges();

                MessageHelper.ShowInfo("Все изменения сохранены");
                NavigationService.Navigate(new OrderPage());
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.Message);
            }
        }

        private void DelBtn_Click(object sender, RoutedEventArgs e)
        {
            var res = MessageBox.Show("Вы уверены, что хотите удалить заказ", "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res == MessageBoxResult.Yes)
            {
                curOrder.isFrozen = true;
                Core.context.SaveChanges();
                NavigationService.Navigate(new OrderPage());

            }
        }
    }
}
