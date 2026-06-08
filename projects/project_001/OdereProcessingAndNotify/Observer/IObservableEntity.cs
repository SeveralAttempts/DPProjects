using OdereProcessingAndNotify.Notifiers;

namespace OdereProcessingAndNotify.Observer
{
    public interface IObservableEntity
    {
        public bool Subscribe(IObserver newNotifier);
        public bool Unsubscribe(IObserver notifier);
    }
}