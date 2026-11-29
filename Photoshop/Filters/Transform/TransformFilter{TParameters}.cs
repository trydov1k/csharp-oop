using System.Drawing;
using MyPhotoshop.Filters;
using MyPhotoshop.Parameters;

namespace MyPhotoshop;

public class TransformFilter<TParameters> : ParametrizedFilter<TParameters>
    where TParameters : IParameters, new()
{
    private readonly string _name;
    private readonly ITransformer<TParameters> _transformer;

    public TransformFilter(string name, ITransformer<TParameters> transformer)
    {
        _name = name;
        _transformer = transformer;
    }

    public override string ToString()
    {
        return _name;
    }

    public override Photo Process(Photo photo, TParameters parameters)
    {
        var oldSize = new Size(photo.Width, photo.Height);
        _transformer.Prepare(oldSize, parameters);
        var newSize = _transformer.ResultSize;
        var result = new Photo(newSize.Width, newSize.Height);
        for (var x = 0; x < newSize.Width; x++)
        for (var y = 0; y < newSize.Height; y++)
        {
            var point = new Point(x, y);
            var oldPoint = _transformer.MapPoint(point);
            if (oldPoint.HasValue)
                result[x, y] = photo[oldPoint.Value.X, oldPoint.Value.Y];
        }

        return result;
    }
}