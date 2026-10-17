namespace Delegates.TreeTraversal;

public static class UniversalClass
{
	public static IEnumerable<TValue> UniversalMethod<TList, TValue>(
		TList root, 
		Func<TList,IEnumerable<TValue>> takeValue,
		Func<TList,IEnumerable<TList>> takeNext,
		Predicate<TList> condition
		)
	{
		var result = new List<TValue>();
		
		if (condition(root))
			result.AddRange(takeValue(root));
		
		foreach (var productCategory in takeNext(root))
			result.AddRange(UniversalMethod(productCategory, takeValue, takeNext, condition));
		
		return result;
	}
}


public static class Traversal
{
	public static IEnumerable<Product> GetProducts(ProductCategory root)
	{
		return UniversalClass.UniversalMethod(
			root, 
			(root) => root.Products,
			(root) => root.Categories,
			(root) => true
			);
	}

	public static IEnumerable<Job> GetEndJobs(Job root)
	{
		return UniversalClass.UniversalMethod(
			root, 
			(root) => new [] { root },
			(root) => root.Subjobs,
			(root) => root.Subjobs.Count == 0
		);
	}

	public static IEnumerable<T> GetBinaryTreeValues<T>(BinaryTree<T> root)
	{
		return UniversalClass.UniversalMethod(
			root, 
			(root) => new [] { root.Value },
			(root) => new List<BinaryTree<T>>() {root.Left, root.Right},
			(root) => root.Left is null && root.Right is null
		);
	}
}