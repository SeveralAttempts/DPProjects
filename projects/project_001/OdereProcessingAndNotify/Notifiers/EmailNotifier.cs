using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OdereProcessingAndNotify.Notifiers
{
    public class EmailNotifier : ANotifier
    {
        public override string GetMessage()
        {
            return $"FromEmail: {_message}";
        }
    }
}