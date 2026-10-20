using MyPhotoshop.Parameters;

namespace MyPhotoshop.Filters.Parameters;

public static class ParametersExtensions
{
    /// <summary>
    /// Метод, возвращающий информацию о настройках
    /// </summary>
    /// <returns>возвращает массив ParameterInfo[] - информация о настройках</returns>
    public static ParameterInfo[] GetDescription(this IParameters parameters)
    {
        return parameters
            .GetType()
            .GetProperties()
            .Select(property => property.GetCustomAttributes(typeof(ParameterInfo), false))
            .Where(property => property.Length > 0)
            .Select(property => property[0])
            .Cast<ParameterInfo>()
            .ToArray();
    }

    /// <summary>
    /// Метод, устанавливающий поля класса в соответствие с массивом переданных величин
    /// </summary>
    /// <param name="parameters"></param>
    /// <param name="values"></param>
    public static void Parse(this IParameters parameters, double[] values)
    {
        var properties = parameters
            .GetType()
            .GetProperties()
            .Where(property => property.GetCustomAttributes(typeof(ParameterInfo), false).Length > 0)
            .ToArray();
        
        for (var i = 0; i < values.Length; i++)
            properties[i].SetValue(parameters, values[i], []);
    }
}