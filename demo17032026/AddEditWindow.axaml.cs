using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace demo17032026;

public partial class AddEditWindow : Window
{
    public AddEditWindow()
    {
        InitializeComponent();
    }

    public AddEditWindow(ProductWindow productWindow)
    {
        InitializeComponent();
    }
}