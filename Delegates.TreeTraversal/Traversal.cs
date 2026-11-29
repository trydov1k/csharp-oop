namespace Delegates.TreeTraversal;

public static class Traversal
{
    public static IEnumerable<TValue> Traverse<TNode, TValue>(
        TNode node,
        Func<TNode, IEnumerable<TValue>> getValues,
        Func<TNode, IEnumerable<TNode>> getChildren
    )
    {
        if (node is null)
            yield break;

        foreach (var value in getValues(node))
            yield return value;

        foreach (var child in getChildren(node))
        foreach (var value in Traverse(child, getValues, getChildren))
            yield return value;
    }

    public static IEnumerable<Product> GetProducts(ProductCategory root)
    {
        return Traverse(
            root,
            productCategory => productCategory.Products,
            productCategory => productCategory.Categories
        );
    }

    public static IEnumerable<Job> GetEndJobs(Job root)
    {
        return Traverse(
            root,
            job => new[] { job }.Where(job => job.Subjobs.Count == 0),
            job => job.Subjobs
        );
    }

    public static IEnumerable<T> GetBinaryTreeValues<T>(BinaryTree<T> root)
    {
        return Traverse(
            root,
            binaryTree => new[] { binaryTree }
                .Where(tree => tree.Left is null && tree.Right is null)
                .Select(tree => tree.Value),
            binaryTree => [binaryTree.Left, binaryTree.Right]
        );
    }
}