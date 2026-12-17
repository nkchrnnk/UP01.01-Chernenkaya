using System;
using System.Windows;
using ObuvStore.Models;
using ObuvStore.Services;

namespace ObuvStore.Views
{
    public partial class OrderEditWindow : Window
    {
        public static bool IsOpen = false;

        private DatabaseService db = new DatabaseService();
        private OrdersWindow ordersWin;
        private OrderItem currentOrder;
        private int currentUserId;

        public OrderEditWindow(OrdersWindow parent, OrderItem order, int userId)
        {
            InitializeComponent();
            IsOpen = true;
            ordersWin = parent;
            currentOrder = order;
            currentUserId = userId;

            StatusBox.ItemsSource = db.GetTable("OrderStatuses").DefaultView;
            PickupPointBox.ItemsSource = db.GetPickupPoints().DefaultView;

            if (currentOrder != null)
            {
                Title = "Редактирование заказа";
                TitleTextBlock.Text = "Редактирование заказа";

                ArticleTextBox.Text = currentOrder.OrderNumber.ToString();
                StatusBox.SelectedValue = currentOrder.StatusId;
                PickupPointBox.SelectedValue = currentOrder.PickupPointId;
                OrderDatePicker.SelectedDate = currentOrder.OrderDate;
                DeliveryDatePicker.SelectedDate = currentOrder.DeliveryDate;
            }
            else
            {
                Title = "Добавление заказа";
                TitleTextBlock.Text = "Добавление заказа";
                OrderDatePicker.SelectedDate = DateTime.Today;
                DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(3);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            IsOpen = false;
            base.OnClosed(e);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(ArticleTextBox.Text.Trim(), out int orderNum) || orderNum <= 0)
            {
                MessageBox.Show("Артикул заказа должен быть положительным целым числом!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (StatusBox.SelectedValue == null || PickupPointBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите статус заказа и адрес пункта выдачи!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (OrderDatePicker.SelectedDate == null || DeliveryDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату заказа и дату выдачи!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DeliveryDatePicker.SelectedDate < OrderDatePicker.SelectedDate)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                bool isEdit = currentOrder != null;
                OrderItem item = isEdit ? currentOrder : new OrderItem();

                item.OrderNumber = orderNum;
                item.StatusId = (int)StatusBox.SelectedValue;
                item.PickupPointId = (int)PickupPointBox.SelectedValue;
                item.OrderDate = OrderDatePicker.SelectedDate.Value;
                item.DeliveryDate = DeliveryDatePicker.SelectedDate.Value;

                db.SaveOrder(item, currentUserId, isEdit);
                MessageBox.Show("Заказ успешно сохранён!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                ordersWin.RefreshOrders();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении заказа: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
