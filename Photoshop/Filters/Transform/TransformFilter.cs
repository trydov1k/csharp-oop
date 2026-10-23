using System.Drawing;
using MyPhotoshop.Parameters;

namespace MyPhotoshop.Filters.Transform;

public class TransformFilter : TransformFilter<EmptyParameters>
{
    public TransformFilter(string name, Func<Size, Size> sizeTransformer, Func<Point, Size, Point> pointTransformer)
        : base(name, new FreeTransformer(sizeTransformer, pointTransformer))
    {
    }
}