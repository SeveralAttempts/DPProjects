using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OdereProcessingAndNotify.Notifiers;

namespace OdereProcessingAndNotify.Clients
{
    public class OrderClient : IObserver
    {
        public void Recieve(ANotifier notifier)
        {
            Console.WriteLine($"Client got notification {notifier.GetMessage()}");
        }
    }
}