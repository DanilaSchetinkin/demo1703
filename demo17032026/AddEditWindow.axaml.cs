using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using demo17032026.Models;
using System.Linq;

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
        PullComboBox();
        var ctx = new SchetinkinContext();
    }

    public void PullComboBox()
    {
        var ctx = new SchetinkinContext();
        BoxManufacturer.ItemsSource = ctx.Proizvoditels.Select(x=>x.ProizvoditelName).ToList(); 
    }
}