using System.Drawing;
using MyPhotoshop.Parameters;

namespace MyPhotoshop.Filters.Transform;

public class FreeTransformer : ITransformer<EmptyParameters>
{
    private readonly Func<Size, Size> SizeTransformer;
    private readonly Func<Point, Size, Point> PointTransformer;

    private Size _oldSize;

    public FreeTransformer(Func<Size, Size> sizeTransformer, Func<Point, Size, Point> pointTransformer)
    {
        SizeTransformer = sizeTransformer;
        PointTransformer = pointTransformer;
    }
    public void Prepare(Size size, EmptyParameters parameters)
    {
        _oldSize = size;
        ResultSize = SizeTransformer(size);
    }

    public Size ResultSize { get; private set; }
    public Point? MapPoint(Point newPoint)
    {
        return PointTransformer(newPoint, _oldSize);
    }
}