using OdereProcessingAndNotify.Delivery;
using OdereProcessingAndNotify.Enums;

namespace OdereProcessingAndNotify.Entities
{
    public class Order
    {
        public Guid Id { get; init; }
        public IDeliveryStrategy Delivery { get; init; }
        public OrderStatus OrderStatus { get; set; }

        public Order(Guid id, IDeliveryStrategy strategy, OrderStatus status)
        {
            Id = id;
            Delivery = strategy;
            OrderStatus = status;
        }
    }
}