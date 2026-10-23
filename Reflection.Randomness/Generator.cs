using System.Linq.Expressions;
using System.Reflection;

namespace Reflection.Randomness;

public class FromDistributionAttribute(Type distributionType, params int[] constructorArguments) : Attribute
{
    public readonly int[] ConstructorArguments = constructorArguments;
    public readonly Type DistributionType = distributionType;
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
        // Возможно получился overengineering, но я хотел сделать максимально эффективную реализацию
        // В моем понимании - это реализация, которая делает всю затратную работу один раз при первой инициализации
        // А потом быстро работает при генерации класса с рандомной переменной
        
        var properties = GetProperties();

        foreach (var property in properties)
        {
            var distribution = CreateDistribution(property);
            
            var lambda = GenerateInitializeLambdaExpression(property, distribution);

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
        var distributionAttribute = property.GetCustomAttribute<FromDistributionAttribute>()!;

        var distributionType = distributionAttribute.DistributionType;
        var constructorArguments = distributionAttribute.ConstructorArguments;

        if (!typeof(IContinuousDistribution).IsAssignableFrom(distributionType))
            throw new ArgumentException($"{distributionType.Name}");

        var constructor = distributionType.GetConstructors()
            .FirstOrDefault(ctor => HasSuitableParameters(ctor, constructorArguments));
        if (constructor is null)
            throw new ArgumentException(distributionType.Name);
        
        var parameters = constructor.GetParameters();
        var arguments = new object[parameters.Length];
        for (var i = 0; i < parameters.Length; i++)
        {
            arguments[i] = i < constructorArguments.Length
                ? constructorArguments[i]
                : parameters[i].DefaultValue!;
        }
        
        return (IContinuousDistribution)constructor.Invoke(arguments);
    }
    
    private static bool HasSuitableParameters(
        ConstructorInfo constructor,
        int[] arguments)
    {
        var parameters = constructor.GetParameters();

        return arguments.Length <= parameters.Length
               && parameters
                   .Skip(arguments.Length)
                   .All(parameter => parameter.HasDefaultValue);
    }

    private static Expression<Action<TClass, Random>> GenerateInitializeLambdaExpression(
        PropertyInfo property, IContinuousDistribution distribution)
    {
        // var initializeProperty = (instance, rnd) => instance.property = distribution.Generate(rnd)
        
        var instanceParameter = Expression.Parameter(typeof(TClass), "instance");
        var rndParameter = Expression.Parameter(typeof(Random), "rnd");

        var propertyExp = Expression.Property(instanceParameter, property);

        var rndValue = Expression.Call(
            Expression.Constant(distribution),
            typeof(IContinuousDistribution).GetMethod(nameof(IContinuousDistribution.Generate))!,
            rndParameter);

        var propertyAssign = Expression.Assign(propertyExp, rndValue);

        return Expression.Lambda<Action<TClass, Random>>(propertyAssign, instanceParameter, rndParameter);
    }

    public void Initialize(TClass instance, Random rnd)
    {
        foreach (var initializeProperty in PropertyInitializers)
            initializeProperty(instance, rnd);
    }
}