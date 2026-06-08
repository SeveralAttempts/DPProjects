using OdereProcessingAndNotify.Clients;
using OdereProcessingAndNotify.Delivery;
using OdereProcessingAndNotify.Entities;
using OdereProcessingAndNotify.Enums;
using OdereProcessingAndNotify.Notifiers;
using OdereProcessingAndNotify.Observer;

OrderObserver observer = new();

Order order1 = new(Guid.NewGuid(), new SelfPickup(), OrderStatus.Proccessing);
Order order2 = new(Guid.NewGuid(), new ExpressDelivery(), OrderStatus.Proccessing);
Order order3 = new(Guid.NewGuid(), new StandardDelivery(), OrderStatus.Proccessing);

IObserver analytics = new Analytics();
IObserver client = new OrderClient();
IObserver journal = new Journal();
IObserver storage = new Storage();

EmailNotificationCreator emailCreator = new();
SmsNotificationCreator smsCreator = new();

observer.AddOrder(order1);
observer.AddOrder(order2);
observer.AddOrder(order3);

observer.Subscribe(analytics);
observer.Subscribe(client);
observer.Subscribe(journal);
observer.Subscribe(storage);

observer.ChangeOrderStatus(order2, OrderStatus.Done, emailCreator.CreateNotification());
observer.ChangeOrderStatus(order3, OrderStatus.Done, smsCreator.CreateNotification());

observer.Unsubscribe(client);
observer.Unsubscribe(journal);
observer.Unsubscribe(storage);

observer.ChangeOrderStatus(order1, OrderStatus.Interrupted, emailCreator.CreateNotification());