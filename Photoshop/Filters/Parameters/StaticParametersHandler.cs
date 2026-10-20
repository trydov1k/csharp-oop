using System.Reflection;
using MyPhotoshop.Parameters;

namespace MyPhotoshop.Filters.Parameters;

public class StaticParametersHandler<TParameters> : IParametersHandler<TParameters>
    where TParameters : IParameters, new()
{
    private static readonly PropertyInfo[] _properties;
    private static readonly ParameterInfo[] _descriptions;

    static StaticParametersHandler()
    {
        _properties = typeof(TParameters)
            .GetProperties()
            .Where(property => property.GetCustomAttributes(typeof(ParameterInfo), false).Length > 0)
            .ToArray();
        
        _descriptions = typeof(TParameters)
            .GetProperties()
            .Select(property => property.GetCustomAttributes(typeof(ParameterInfo), false))
            .Where(property => property.Length > 0)
            .Select(property => property[0])
            .Cast<ParameterInfo>()
            .ToArray();
    }
    
    public ParameterInfo[] GetDescription()
    {
        return _descriptions;
    }

    public TParameters CreateParameters(double[] values)
    {
        var parameters = new TParameters();

        if (_properties.Length != values.Length)
            throw new ArgumentException();
        
        for (var i = 0; i < _properties.Length; i++)
            _properties[i].SetValue(parameters, values[i], []);
        
        return parameters;
    }
}