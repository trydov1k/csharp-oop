using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MyPhotoshop.Filters.Transform;
using MyPhotoshop.Parameters;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;

namespace MyPhotoshop.UI;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainWindow = new MainWindow();
            mainWindow.AddFilter(new PixelFilter<EmptyParameters>(
                "Оттенки серого",
                (original, parameters) =>
                {
                    var brightness = (original.R + original.B + original.G) / 3;
                    return new Pixel(brightness, brightness, brightness);
                }));
            mainWindow.AddFilter(new PixelFilter<LighteningParameters>(
                "Осветление/затемнение",
                (pixel, parameters) => pixel * parameters.Coefficient
                ));
            mainWindow.AddFilter(new TransformFilter(
                "Повернуть против ч. с.",
                size => new Size(size.Height,  size.Width),
                (point, size) => new Point(size.Width - point.Y - 1, point.X)
                ));
            mainWindow.AddFilter(new TransformFilter(
                "Отразить по горизонтали",
                size => size,
                (point, size) => new Point(size.Width - point.X - 1, point.Y)
                ));
            
            mainWindow.AddFilter(new TransformFilter<RotationParameters>(
                "Свободное вращение", 
                new RotateTransformer()
                ));
            
            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }
}