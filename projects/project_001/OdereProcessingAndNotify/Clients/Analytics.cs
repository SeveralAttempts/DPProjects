using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OdereProcessingAndNotify.Notifiers;

namespace OdereProcessingAndNotify.Clients
{
    public class Analytics : IObserver
    {
        public void Recieve(ANotifier notifier)
        {
            Console.WriteLine($"Recacl analytics depends on notifier {notifier.GetMessage()}");
        }
    }
}