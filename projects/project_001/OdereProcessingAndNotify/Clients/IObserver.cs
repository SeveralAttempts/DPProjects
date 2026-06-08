using System.Data;

namespace OdereProcessingAndNotify.Notifiers
{
    public interface IObserver
    {
        void Recieve(ANotifier notifier);
    }
}