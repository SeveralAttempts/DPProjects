# Тема 2. Factory Method

## Краткая идея

Factory Method выносит создание объектов в отдельный метод, позволяя подклассам или специализированным создателям решать, какой конкретный объект нужно создать.

## Проблема

Код часто начинает с прямого создания объектов через `new`. Это нормально, пока вариантов мало. Но когда появляются разные типы документов, уведомлений, платежей или экспортеров, клиентский код начинает знать слишком много о конкретных классах.

Типичный симптом:

```csharp
if (type == "email")
{
    return new EmailNotification();
}

if (type == "sms")
{
    return new SmsNotification();
}

return new PushNotification();
```

Такой код быстро расползается по проекту. Добавление нового типа требует менять несколько мест, а бизнес-логика смешивается с логикой создания объектов.

## Решение

Factory Method предлагает общий метод создания продукта. Клиент работает с абстракцией, а конкретный создатель решает, какой класс инстанцировать.

## Участники

- `Product` - общий интерфейс создаваемых объектов.
- `ConcreteProduct` - конкретная реализация продукта.
- `Creator` - объявляет фабричный метод.
- `ConcreteCreator` - переопределяет фабричный метод и создает конкретный продукт.

## Когда применять

Используй Factory Method, когда:

- заранее неизвестно, какой конкретный класс нужно создать;
- создание объекта связано с повторяющейся логикой;
- клиентский код должен зависеть от интерфейса, а не от конкретных классов;
- нужно расширять набор создаваемых объектов без переписывания основной логики.

## Когда не применять

Factory Method может быть лишним, если:

- объект создается в одном месте и вариантов не ожидается;
- создание объекта тривиально и не содержит развилок;
- простая функция-фабрика лучше соответствует стилю проекта.

## Мини-пример

```csharp
public interface INotification
{
    void Send(string message);
}

public sealed class EmailNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"Email: {message}");
    }
}

public sealed class SmsNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"SMS: {message}");
    }
}

public abstract class NotificationCreator
{
    public abstract INotification CreateNotification();

    public void Notify(string message)
    {
        INotification notification = CreateNotification();
        notification.Send(message);
    }
}

public sealed class EmailNotificationCreator : NotificationCreator
{
    public override INotification CreateNotification()
    {
        return new EmailNotification();
    }
}

public sealed class SmsNotificationCreator : NotificationCreator
{
    public override INotification CreateNotification()
    {
        return new SmsNotification();
    }
}
```

## Признаки хорошей реализации

- Клиентский код работает через общий интерфейс продукта.
- Логика выбора конкретного класса не размазана по приложению.
- Добавление нового продукта требует добавить новую реализацию, а не менять все потребители.
- Фабричный метод не превращается в огромный условный оператор без пользы.

## Типичные ошибки

- Делать фабрику ради каждого `new`.
- Смешивать Factory Method с большой статической фабрикой и считать их одним и тем же.
- Оставлять клиенту знание обо всех конкретных продуктах.
- Создавать слишком широкую иерархию создателей там, где хватило бы простой функции.

## Практический ориентир

Если ты видишь вопрос "кто должен решать, какой объект создать?", Factory Method часто рядом. Особенно если создание зависит от варианта продукта, но остальная работа с продуктом одинаковая.