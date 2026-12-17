using System;

namespace ObuvStore.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderNumber { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public int PickupPointId { get; set; }
        public string PickupAddress { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }

        public string OrderDateText => OrderDate.ToString("dd.MM.yyyy");
        public string DeliveryDateText => DeliveryDate.ToString("dd.MM.yyyy");
    }
}
