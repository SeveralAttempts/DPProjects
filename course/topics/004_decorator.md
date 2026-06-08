# Тема 4. Decorator

## Краткая идея

Decorator позволяет динамически добавлять объекту новое поведение, оборачивая его в другой объект с тем же интерфейсом.

## Проблема

Иногда объекту нужны дополнительные возможности в разных сочетаниях. Например, текстовый отчет может быть:

- обычным;
- с шифрованием;
- со сжатием;
- с логированием;
- со сжатием и шифрованием одновременно.

Если решать это наследованием, количество классов быстро растет: `EncryptedReport`, `CompressedReport`, `EncryptedCompressedReport` и так далее.

## Решение

Decorator использует композицию. Есть базовый интерфейс, конкретный объект и обертки, которые реализуют тот же интерфейс. Обертка хранит ссылку на другой объект этого интерфейса, делегирует ему работу и добавляет свое поведение до или после делегирования.

## Участники

- `Component` - общий интерфейс.
- `ConcreteComponent` - базовая реализация.
- `Decorator` - базовая обертка, хранящая компонент.
- `ConcreteDecorator` - конкретное дополнительное поведение.

## Когда применять

Используй Decorator, когда:

- нужно добавлять поведение объектам в разных комбинациях;
- наследование создает слишком много вариантов классов;
- дополнительное поведение должно включаться во время выполнения;
- важно сохранить общий интерфейс объекта.

## Когда не применять

Decorator может быть лишним, если:

- есть один простой вариант поведения;
- порядок оберток трудно понять и контролировать;
- объект и так имеет ясную конфигурацию без роста наследования;
- дополнительные возможности лучше выразить параметрами или отдельным pipeline.

## Мини-пример

```csharp
public interface IDataSource
{
    void Write(string data);
    string Read();
}

public sealed class FileDataSource : IDataSource
{
    private string _data = string.Empty;

    public void Write(string data)
    {
        _data = data;
    }

    public string Read()
    {
        return _data;
    }
}

public abstract class DataSourceDecorator : IDataSource
{
    protected readonly IDataSource Wrappee;

    protected DataSourceDecorator(IDataSource wrappee)
    {
        Wrappee = wrappee;
    }

    public virtual void Write(string data)
    {
        Wrappee.Write(data);
    }

    public virtual string Read()
    {
        return Wrappee.Read();
    }
}

public sealed class EncryptionDecorator : DataSourceDecorator
{
    public EncryptionDecorator(IDataSource wrappee) : base(wrappee)
    {
    }

    public override void Write(string data)
    {
        Wrappee.Write($"encrypted({data})");
    }

    public override string Read()
    {
        return $"decrypted({Wrappee.Read()})";
    }
}
```

## Практический ориентир

Если вопрос звучит как "как добавить объекту возможность, не меняя его класс и не создавая взрыв наследования?", Decorator часто рядом.