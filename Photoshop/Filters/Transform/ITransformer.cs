using System.Drawing;
using MyPhotoshop.Parameters;

namespace MyPhotoshop.Filters;

public interface ITransformer<TParameters>
    where TParameters : IParameters, new()
{
    Size ResultSize { get; }
    void Prepare(Size size, TParameters parameters);
    Point? MapPoint(Point newPoint);
}