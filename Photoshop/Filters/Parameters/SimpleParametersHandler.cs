using MyPhotoshop.Parameters;

namespace MyPhotoshop.Filters.Parameters;

public class SimpleParametersHandler<TParameters> : IParametersHandler<TParameters>
where TParameters : IParameters, new()
{
    public ParameterInfo[] GetDescription()
    {
        return typeof(TParameters)
            .GetProperties()
            .Select(property => property.GetCustomAttributes(typeof(ParameterInfo), false))
            .Where(property => property.Length > 0)
            .Select(property => property[0])
            .Cast<ParameterInfo>()
            .ToArray();
    }

    public TParameters CreateParameters(double[] values)
    {
        var parameters = new TParameters();
        var properties = parameters
            .GetType()
            .GetProperties()
            .Where(property => property.GetCustomAttributes(typeof(ParameterInfo), false).Length > 0)
            .ToArray();
        
        for (var i = 0; i < values.Length; i++)
            properties[i].SetValue(parameters, values[i], []);
        
        return parameters;
    }
}