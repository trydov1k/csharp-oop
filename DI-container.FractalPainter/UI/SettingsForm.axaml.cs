using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.PropertyGrid.Controls;

namespace FractalPainting.UI;

public partial class SettingsForm : Window
{
    private Button? closeButton;
    private PropertyGrid? settingsGrid;

    public SettingsForm(object settings)
    {
        InitializeComponent();
        Title = "Настройки";
        if (settingsGrid != null)
            settingsGrid.SelectedObject = settings;
        if (closeButton != null)
            closeButton.Click += (_, __) => CloseButtonClicked();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);

        settingsGrid = this.FindNameScope()?.Find<PropertyGrid>("Settings");
        closeButton = this.FindNameScope()?.Find<Button>("CloseButton");
    }

    public void CloseButtonClicked()
    {
        Close();
    }
}