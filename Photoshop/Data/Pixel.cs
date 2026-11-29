namespace MyPhotoshop;

public struct Pixel
{
    private double _r;
    private double _g;
    private double _b;

    public Pixel(double r, double g, double b)
    {
        R = r;
        G = g;
        B = b;
    }

    public double R
    {
        get => _r;
        set => _r = CheckValue(value);
    }

    public double G
    {
        get => _g;
        set => _g = CheckValue(value);
    }

    public double B
    {
        get => _b;
        set => _b = CheckValue(value);
    }

    public static Pixel operator *(Pixel pixel, double num)
    {
        return new Pixel(
            Trim(pixel.R * num),
            Trim(pixel.G * num),
            Trim(pixel.B * num));
    }

    public static Pixel operator *(double num, Pixel pixel)
    {
        return pixel * num;
    }

    private double CheckValue(double value)
    {
        if (value < 0 || value > 1)
            throw new ArgumentException();
        return value;
    }

    public static double Trim(double value)
    {
        return value < 0 ? 0 : value > 1 ? 1 : value;
    }
}