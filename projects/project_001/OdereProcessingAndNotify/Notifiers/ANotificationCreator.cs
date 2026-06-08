using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OdereProcessingAndNotify.Notifiers
{
    public abstract class ANotificationCreator
    {
        public abstract ANotifier CreateNotification();
    }
}