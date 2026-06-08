using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OdereProcessingAndNotify.Notifiers
{
    public class SmsNotifier : ANotifier
    {
        public override string GetMessage()
        {
            return $"FromSms: {_message}";
        }
    }
}