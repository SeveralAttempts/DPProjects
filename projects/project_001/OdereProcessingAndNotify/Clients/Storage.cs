using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OdereProcessingAndNotify.Notifiers;

namespace OdereProcessingAndNotify.Clients
{
    public class Storage : IObserver
    {
        public void Recieve(ANotifier notifier)
        {
            Console.WriteLine($"Storage recieved notitfication: {notifier.GetMessage()}");
        }
    }
}