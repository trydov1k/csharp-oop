using System.Linq.Expressions;
using System.Reflection;
using MyPhotoshop.Parameters;

namespace MyPhotoshop.Filters.Parameters;

public class ExpressionsParametersHandler<TParameters> : IParametersHandler<TParameters>
where TParameters : IParameters, new()
{
    private static readonly ParameterInfo[] _descriptions;
    private static readonly Func<double[], TParameters> _parser;

    static ExpressionsParametersHandler()
    {
        _descriptions = typeof(TParameters)
            .GetProperties()
            .Select(property => property.GetCustomAttributes(typeof(ParameterInfo), false))
            .Where(property => property.Length > 0)
            .Select(property => property[0])
            .Cast<ParameterInfo>()
            .ToArray();
        
        var properties = typeof(TParameters)
            .GetProperties()
            .Where(property => property.GetCustomAttributes(typeof(ParameterInfo), false).Length > 0)
            .ToArray();

        var arg = Expression.Parameter(typeof(double[]), "values");

        var bindings = new List<MemberBinding>();
        for (int i = 0; i < properties.Length; i++)
        {
            var binding = Expression.Bind(
                properties[i],
                Expression.ArrayIndex(
                    arg,
                    Expression.Constant(i))
            );
            bindings.Add(binding);
        }
        
        var body = Expression.MemberInit(
            Expression.New(typeof(TParameters).GetConstructor(new Type[0])), 
            bindings
            );
        
        var lambda = Expression.Lambda<Func<double[], TParameters>>(
            body, 
            arg
            );
        
        _parser = lambda.Compile();
    }
    
    public ParameterInfo[] GetDescription()
    {
        return _descriptions;
    }

    public TParameters CreateParameters(double[] values)
    {
        return _parser(values);
    }
}