using System.Linq.Expressions;

namespace Reflection.Differentiation;

public static class Algebra
{
    public static Expression<Func<double, double>> Differentiate(Expression<Func<double, double>> function)
    {
        var parameter = function.Parameters[0];
        var differentiated = DifferentiateExpression(function.Body);
        
        return Expression.Lambda<Func<double, double>>(
            differentiated, 
            parameter);
    }

    private static Expression DifferentiateExpression(Expression expression)
    {
        switch (expression)
        {
            case ConstantExpression:  // c' = 0
                return Expression.Constant(0.0);
            
            case ParameterExpression:  // x' = 1
                return Expression.Constant(1.0);
            
            case BinaryExpression binaryExpression:
                return DifferentiateBinaryExpression(binaryExpression);
            
            case MethodCallExpression methodCallExpression:
                return DifferentiateMethodCallExpression(methodCallExpression);
            
            default:
                throw new ArgumentException(
                    $"Не поддерживается выражение '{expression}' " +
                    $"с типом узла {expression.NodeType}");
        }
    }

    private static Expression DifferentiateBinaryExpression(BinaryExpression binaryExpression)
    {
        var left = binaryExpression.Left;
        var right = binaryExpression.Right;

        switch (binaryExpression.NodeType)
        {
            case ExpressionType.Multiply:  // (a * b)' = a' * b + a * b'
                return Expression.Add(
                    Expression.Multiply(DifferentiateExpression(left), right),
                    Expression.Multiply(left, DifferentiateExpression(right))
                );
            
            case ExpressionType.Add:  // (a + b)' = a' + b'
                return Expression.Add(
                    DifferentiateExpression(left),
                    DifferentiateExpression(right)
                );
            
            default:
                throw new ArgumentException(
                    $"Не поддерживается операция {binaryExpression.NodeType}: {binaryExpression}");
        }
    }

    private static Expression DifferentiateMethodCallExpression(MethodCallExpression methodCallExpression)
    {
        var method = methodCallExpression.Method;
        
        if (method.DeclaringType != typeof(Math))
            throw new ArgumentException(
                $"Не поддерживается метод '{method.DeclaringType?.FullName}.{method.Name}'");
        
        var methodArgument = methodCallExpression.Arguments[0];
        
        switch (method.Name)
        {
            case nameof(Math.Sin):  // sin(expression)' = cos(expression) * expression'
                return Expression.Multiply(
                    Expression.Call(
                        typeof(Math).GetMethod(nameof(Math.Cos)),
                        methodArgument),
                    DifferentiateExpression(methodArgument));
            
            case nameof(Math.Cos):  // cos(expression)' = -sin(expression) * expression'
                return Expression.Negate(
                    Expression.Multiply(
                        Expression.Call(
                            typeof(Math).GetMethod(nameof(Math.Sin)),
                            methodArgument),
                        DifferentiateExpression(methodArgument)));
            
            default:
                throw new ArgumentException(
                    $"Не поддерживается метод '{method.DeclaringType?.FullName}.{method.Name}'");
        }
    }
}