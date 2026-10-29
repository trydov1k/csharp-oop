using System.Reflection;
using System.Text;

namespace Ddd.Taxi.Infrastructure;

/// <summary>
///     Базовый класс для всех Value типов.
/// </summary>
public abstract class ValueType<T>
    where T : class
{
    private static readonly PropertyInfo[] _classProprties;

    static ValueType()
    {
        var type = typeof(T);
        _classProprties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
    }

    private static bool Equals(T first, T second)
    {
        foreach (var property in _classProprties)
        {
            var firstValue = property.GetValue(first);
            var secondValue = property.GetValue(second);

            if (firstValue is null)
                return secondValue is null;

            if (!firstValue.Equals(secondValue))
                return false;
        }

        return true;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not T other)
            return false;

        if (this is not T first)
            return false;

        if (other is null)
            return false;

        return Equals(first, other);
    }

    public override int GetHashCode()
    {
        var totalHash = 0;

        foreach (var property in _classProprties)
            totalHash = HashCode.Combine(totalHash, property.GetValue(this).GetHashCode());

        return totalHash;
    }

    public bool Equals(T? second)
    {
        if (this is not T first)
            return false;

        if (second is null)
            return false;

        return Equals(first, second);
    }

    public override string ToString()
    {
        var resultString = new StringBuilder();
        resultString.Append($"{typeof(T).Name}(");

        Array.Sort(_classProprties, (property1, property2) => property1.Name.CompareTo(property2.Name));
        foreach (var property in _classProprties) resultString.Append($"{property.Name}: {property.GetValue(this)}; ");
        resultString.Remove(resultString.Length - 2, 2); // Удаляем последнюю "; "
        resultString.Append(")");
        return resultString.ToString();
    }
}