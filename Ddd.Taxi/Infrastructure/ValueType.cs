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
    private static readonly PropertyInfo[] _sortedProperties;

    static ValueType()
    {
        var type = typeof(T);
        _classProprties = type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance);
        _sortedProperties = _classProprties
            .OrderBy(property => property.Name)
            .ToArray();
    }

    private static bool Equals(T first, T second)
    {
        foreach (var property in _classProprties)
        {
            var firstValue = property.GetValue(first);
            var secondValue = property.GetValue(second);

            if (firstValue is null)
            {
                if (secondValue is null)
                    continue;
                return false;
            }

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

        resultString.Append(string.Join("; ", _sortedProperties
            .Select(property => $"{property.Name}: {property.GetValue(this)}")));

        resultString.Append(")");
        return resultString.ToString();
    }
}