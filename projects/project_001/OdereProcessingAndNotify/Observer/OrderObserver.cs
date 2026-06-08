using OdereProcessingAndNotify.Delivery;
using OdereProcessingAndNotify.Entities;
using OdereProcessingAndNotify.Enums;
using OdereProcessingAndNotify.Notifiers;

namespace OdereProcessingAndNotify.Observer
{
    public class OrderObserver : IObservableEntity
    {
        private Dictionary<int, IObserver> _observers;
        private List<Order> _orders;

        public OrderObserver()
        {
            _observers = new();
            _orders = new();
        } 

        public bool Subscribe(IObserver newNotifier)
        {
            return _observers.TryAdd(newNotifier.GetHashCode(), newNotifier);
        }

        public bool Unsubscribe(IObserver notifier)
        {
            return _observers.Remove(notifier.GetHashCode());
        }

        public void AddOrder(Order order)
        {
            _orders.Add(order);
        }

        public Order? GetOrder(Order order)
        {
            return _orders.Find(x => x.Id == order.Id);
        }

        public void ChangeOrderStatus(Order orderToChange, OrderStatus newStatus, ANotifier notifier)
        {
            var order = _orders.Find(x => x.Id == orderToChange.Id);

            if (order is not null)
            {
                order.OrderStatus = newStatus;
                Notify(orderToChange, newStatus, notifier);
            }
        }

        private void Notify(Order orderToChange, OrderStatus newStatus, ANotifier notifier)
        {
            string message = $"New status on order {orderToChange.Id} is {newStatus.ToString()}";
            notifier.SetMessage(message);
            foreach(var observer in _observers)
            {
                observer.Value.Recieve(notifier);
            }
        }
    }
}