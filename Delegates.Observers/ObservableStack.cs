using System.Text;

namespace Delegates.Observers;

public class StackOperationsLogger
{
    private readonly StringBuilder _log = new();

    public void SubscribeOn<T>(ObservableStack<T> stack)
    {
        stack.OnChanged += eventData => _log.Append(eventData);
    }

    public string GetLog()
    {
        return _log.ToString();
    }
}

public class ObservableStack<T>
{
    private readonly List<T> data = new();
    public event Action<StackEventData<T>> OnChanged;

    public void Push(T obj)
    {
        data.Add(obj);
        OnChanged?.Invoke(new StackEventData<T> { IsPushed = true, Value = obj });
    }

    public T Pop()
    {
        if (data.Count == 0)
            throw new InvalidOperationException();
        var result = data[data.Count - 1];
        OnChanged?.Invoke(new StackEventData<T> { IsPushed = false, Value = result });
        // data.RemoveAt(data.Count - 1); В исходном коде этого не было, но по смыслу должно быть
        return result;
    }
}