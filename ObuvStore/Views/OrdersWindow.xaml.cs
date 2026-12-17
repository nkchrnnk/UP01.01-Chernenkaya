using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ObuvStore.Models;

namespace ObuvStore.Views
{
    public partial class OrdersWindow : Window
    {
        private AppUser user;
        private OrderItem selectedOrder;

        public OrdersWindow(AppUser currentUser)
        {
            InitializeComponent();
            user = currentUser;

            UserFullNameTextBlock.Text = user.FullName;
            Title = "Список заказов — " + user.RoleName;

            if (user.RoleName == "Администратор")
            {
                AdminPanel.Visibility = Visibility.Visible;
            }

            RefreshOrders();
        }

        public void RefreshOrders()
        {
            try
            {
                using (var db = new ObuvDB_ChernenkayaEntities2())
                {
                    var list = db.Orders.Select(o => new OrderItem
                    {
                        Id = o.Id,
                        OrderNumber = o.OrderNumber,
                        StatusId = o.OrderStatusId,
                        StatusName = o.OrderStatuses.Name,
                        PickupPointId = o.PickupPointId,
                        PickupAddress = o.PickupPoints.PostalCode + ", " + o.PickupPoints.City + ", " + o.PickupPoints.Street + ", " + (o.PickupPoints.Building ?? ""),
                        OrderDate = o.OrderDate,
                        DeliveryDate = o.DeliveryDate
                    }).ToList();

                    foreach (var item in list)
                    {
                        item.PickupAddress = item.PickupAddress.TrimEnd(',', ' ');
                    }

                    OrdersListView.ItemsSource = list;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrderEditWindow.IsOpen)
            {
                MessageBox.Show("Окно добавления/редактирования заказа уже открыто!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            new OrderEditWindow(this, null, user.Id).Show();
        }

        private void OrdersListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var item = OrdersListView.SelectedItem as OrderItem;
            if (item == null) return;
            selectedOrder = item;

            if (user.RoleName != "Администратор") return;

            if (OrderEditWindow.IsOpen)
            {
                MessageBox.Show("Нельзя открыть два окна редактирования заказа одновременно!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            new OrderEditWindow(this, item, user.Id).Show();
        }

        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedOrder == null)
            {
                MessageBox.Show("Сначала выберите заказ из списка!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show("Удалить заказ №" + selectedOrder.OrderNumber + "?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new ObuvDB_ChernenkayaEntities2())
                    {
                        var order = db.Orders.Find(selectedOrder.Id);
                        if (order != null)
                        {
                            db.Orders.Remove(order);
                            db.SaveChanges();
                        }
                    }
                    selectedOrder = null;
                    RefreshOrders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления заказа: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            new ProductsWindow(user).Show();
            Close();
        }
    }
}
