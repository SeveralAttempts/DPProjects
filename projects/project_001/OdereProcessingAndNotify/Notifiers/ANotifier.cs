using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OdereProcessingAndNotify.Notifiers
{
    public abstract class ANotifier
    {
        protected string _message;

        public ANotifier()
        {
            _message = string.Empty;
        }

        public void SetMessage(string message)
        {
            _message = message;
        }

        public abstract string GetMessage();
    }
}