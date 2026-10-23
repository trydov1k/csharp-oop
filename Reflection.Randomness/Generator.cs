using System.Linq.Expressions;
using System.Reflection;

namespace Reflection.Randomness;

public class FromDistributionAttribute(Type distributionType, params double[] constructorArguments) : Attribute
{
    public readonly Type DistributionType = distributionType;
    public readonly double[] ConstructorArguments = constructorArguments;
}

public class Generator<TClass>
where TClass : new()
{
    private readonly RandomPropertyInitializer<TClass> _propertyInitializer = new();
    public TClass Generate(Random rnd)
    {
        var instance = new TClass();
        _propertyInitializer.Initialize(instance, rnd);
        return instance;
    }
}

public class RandomPropertyInitializer<TClass>
{
    private static readonly List<Action<TClass, Random>> PropertyInitializers = [];

    static RandomPropertyInitializer()
    {
        var properties = GetProperties();

        foreach (var property in properties)
        {
            var distribution = CreateDistribution(property);
            
            // Возможно получился overengineering, но я хотел сделать максимально эффективную реализацию
            // В моем понимании максимально эффективная - та, которая делает всю затратную работу один раз при первой инициализации
            // А потом быстро работает при генерации класса с рандомной переменной
            
            // var initializeProperty = (instance, rnd) => instance.property = distribution.Generate(rnd)
            var instanceParameter = Expression.Parameter(typeof(TClass), "instance");
            var rndParameter = Expression.Parameter(typeof(Random), "rnd");
            
            var propertyExp = Expression.Property(instanceParameter, property);

            var rndValue = Expression.Call(
                Expression.Constant(distribution),
                typeof(IContinuousDistribution).GetMethod(nameof(IContinuousDistribution.Generate)), 
                rndParameter);
            
            var propertyAssign = Expression.Assign(propertyExp, rndValue);
            
            var lambda = Expression.Lambda<Action<TClass, Random>>(propertyAssign, instanceParameter, rndParameter);
            
            PropertyInitializers.Add(lambda.Compile());
        }
    }

    private static PropertyInfo[] GetProperties()
    {
        return typeof(TClass)
            .GetProperties()
            .Where(property => property.GetCustomAttributes(typeof(FromDistributionAttribute), false).Length > 0)
            .ToArray();
    }

    private static IContinuousDistribution CreateDistribution(PropertyInfo property)
    {
        var distributionAttribute = property.GetCustomAttribute<FromDistributionAttribute>()
                                    ?? throw new ArgumentException();

        var distributionType = distributionAttribute.DistributionType;
        var constructorArguments = distributionAttribute.ConstructorArguments;

        if (!typeof(IContinuousDistribution).IsAssignableFrom(distributionType))
            throw new ArgumentException($"{distributionType.Name}");

        try
        {
            return 
                Activator.CreateInstance(distributionType, constructorArguments.Select(argument => (object)argument).ToArray()) as
                    IContinuousDistribution
                ?? throw new ArgumentException();
        }
        catch (MissingMethodException e)
        {
            throw new ArgumentException($"{distributionType.Name}", e);
        }
    }

    public void Initialize(TClass instance, Random rnd)
    {
        foreach (var initializeProperty in PropertyInitializers)
            initializeProperty(instance, rnd);
    }
}