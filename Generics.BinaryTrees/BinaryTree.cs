using System.Collections;

namespace Generics.BinaryTrees;

public class BinaryTree<TValue>() : IEnumerable<TValue>
    where TValue : IComparable<TValue>
{
    private bool _isEmpty = true;

    public BinaryTree(TValue value) : this()
    {
        Value = value;
        _isEmpty = false;
    }

    public TValue Value { get; private set; }
    public BinaryTree<TValue>? Left { get; private set; }
    public BinaryTree<TValue>? Right { get; private set; }

    public IEnumerator<TValue> GetEnumerator()
    {
        return ReturnInOrder(this).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void Add(TValue value)
    {
        if (_isEmpty)
        {
            Value = value;
            _isEmpty = false;
            return;
        }

        AddLinear(value);
    }

    private void AddLinear(TValue value)
    {
        var tmp = this;
        while (true)
        {
            if (IsLessOrEqual(value, tmp.Value))
            {
                if (tmp.Left is null)
                {
                    tmp.Left = new BinaryTree<TValue>(value);
                    break;
                }

                tmp = tmp.Left;
                continue;
            }

            if (tmp.Right is null)
            {
                tmp.Right = new BinaryTree<TValue>(value);
                break;
            }

            tmp = tmp.Right;
        }
    }

    private static bool IsLessOrEqual(TValue value1, TValue value2)
    {
        return value1.CompareTo(value2) <= 0;
    }

    private static IEnumerable<TValue> ReturnInOrder(BinaryTree<TValue>? tree)
    {
        if (tree is null || tree._isEmpty)
            yield break;
        foreach (var value in ReturnInOrder(tree.Left))
            yield return value;
        yield return tree.Value;
        foreach (var value in ReturnInOrder(tree.Right))
            yield return value;
    }
}

public static class BinaryTree
{
    public static BinaryTree<T> Create<T>(params T[] values) where T : IComparable<T>
    {
        var tree = new BinaryTree<T>();
        foreach (var value in values)
            tree.Add(value);
        return tree;
    }
}