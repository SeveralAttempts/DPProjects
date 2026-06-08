using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OdereProcessingAndNotify.Notifiers;

namespace OdereProcessingAndNotify.Clients
{
    public class Journal : IObserver
    {
        public void Recieve(ANotifier notifier)
        {
            Console.WriteLine($"Write to journal -> {notifier.GetMessage()}");
        }
    }
}