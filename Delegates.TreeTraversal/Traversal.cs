namespace Delegates.TreeTraversal;

public static class Traversal
{
	public static IEnumerable<TValue> Traverse<TNode, TValue>(
		TNode node, 
		Func<TNode,IEnumerable<TValue>> getValues,
		Func<TNode,IEnumerable<TNode>> getChildren,
		Predicate<TNode>? shouldSelect = null
	)
	{
		shouldSelect = shouldSelect ?? (_ => true);
		
		if (node is null)
			yield break;
		
		if (shouldSelect(node))
			foreach (var value in getValues(node))
				yield return value;
		
		foreach (var child in getChildren(node))
			foreach (var value in Traverse(child, getValues, getChildren, shouldSelect))
					yield return value;
	}
	
	public static IEnumerable<Product> GetProducts(ProductCategory root)
	{
		return Traverse(
			root, 
			(productCategory) => productCategory.Products,
			(productCategory) => productCategory.Categories
			);
	}

	public static IEnumerable<Job> GetEndJobs(Job root)
	{
		return Traverse(
			root, 
			(job) => new [] { job },
			(job) => job.Subjobs,
			(job) => job.Subjobs.Count == 0
		);
	}

	public static IEnumerable<T> GetBinaryTreeValues<T>(BinaryTree<T> root)
	{
		return Traverse(
			root, 
			(binaryTree) => new [] { binaryTree.Value },
			(binaryTree) => new List<BinaryTree<T>>() {binaryTree.Left, binaryTree.Right},
			(binaryTree) => binaryTree.Left is null && binaryTree.Right is null
		);
	}
}