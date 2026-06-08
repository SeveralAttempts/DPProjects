using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OdereProcessingAndNotify.Notifiers
{
    public class EmailNotificationCreator : ANotificationCreator
    {
        public override ANotifier CreateNotification()
        {
            return new EmailNotifier();
        }
    }
}