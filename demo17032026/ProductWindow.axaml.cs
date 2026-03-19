using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using demo17032026.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using System.Linq;

namespace demo17032026;

public partial class ProductWindow : Window
{
    public ProductWindow()
    {
        InitializeComponent();
        
        AddButton.IsVisible = false;
        SearchBox.IsVisible = false;
        SortBox.IsVisible = false;
        FilterBox.IsVisible = false;

        StaticInfo.isAdmin = false;

        var ctx = new SchetinkinContext();
        var tovar = ctx.Tovars.Include(x => x.PostavshikNavigation).ToList();
        tovar = ctx.Tovars.Include(x => x.CategoryNameNavigation).ToList();
        tovar = ctx.Tovars.Include(x => x.TovarNameNavigation).ToList();
        tovar = ctx.Tovars.Include(x => x.ProizvoditelNameNavigation).ToList();

        TovarList.ItemsSource = tovar;

    }

    
    public ProductWindow(User user)
    {
        InitializeComponent();
        GetProduct();
        PullFilterBox();
         
        if (user.RoleId == 2)
        {
            AddButton.IsVisible = false;
        }

        var ctx = new SchetinkinContext();
        

        TextFio.Text = user.Fio;
    }

    

    public void GetProduct()
    {
        var ctx = new SchetinkinContext();
        var tovar = ctx.Tovars.Include(x => x.PostavshikNavigation).ToList();
        tovar = ctx.Tovars.Include(x => x.CategoryNameNavigation).ToList();
        tovar = ctx.Tovars.Include(x => x.TovarNameNavigation).ToList();
        tovar = ctx.Tovars.Include(x => x.ProizvoditelNameNavigation).ToList();

        switch (SortBox.SelectedIndex)
        {
            case 0:
                tovar = ctx.Tovars.OrderBy(x => x.Sklad).ToList();
                break;
            case 1:
                tovar = ctx.Tovars.OrderByDescending(x => x.Sklad).ToList();
                break;
        }

        if (SearchBox.Text != null)
        {
            tovar = ctx.Tovars.Where(x => x.TovarNameNavigation.TovarName.ToLower().Contains(SearchBox.Text.ToLower()) ||
            x.CategoryNameNavigation.CategoryName.ToLower().Contains(SearchBox.Text.ToLower()) ||
            x.Description.ToLower().Contains(SearchBox.Text.ToLower()) ||
            x.ProizvoditelNameNavigation.ProizvoditelName.ToLower().Contains(SearchBox.Text.ToLower()) ||
            x.PostavshikNavigation.PostavshikName.ToLower().Contains(SearchBox.Text.ToLower()) ||
            x.Ed.ToLower().Contains(SearchBox.Text.ToLower())).ToList();
        }



        if (FilterBox.SelectedIndex != -1 && FilterBox.SelectedIndex != 0)
        {
            tovar = ctx.Tovars.Where(x => x.PostavshikNavigation.PostavshikName == FilterBox.SelectedItem!.ToString()).ToList();
        }

        FilterBox.SelectedItem = tovar;
        TovarList.ItemsSource = tovar;


    }

    public void PullFilterBox()
    {
        var ctx = new SchetinkinContext();

        var listPostavshik = ctx.Postavshiks.Select(x => x.PostavshikName).ToList();

        listPostavshik.Add("Все");
        FilterBox.ItemsSource = listPostavshik.OrderByDescending(x => x == "Все").ToList();

    }


    private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        GetProduct();
    }

    private void SortBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        GetProduct();
    }

    private void FilterBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        GetProduct();
    }

    private void Exit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainWindow mainWindow = new MainWindow();
        mainWindow.Show();
        this.Close();

    }

    private void Add_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        AddEditWindow addEditWindow = new AddEditWindow(this);
        addEditWindow.Show();

    }

    private async void Remove_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        int idProduct = (int)(sender as Button)!.Tag!;
        var ctx = new SchetinkinContext();
        var product = ctx.Tovars.FirstOrDefault(x => x.Id == idProduct);

        var message =MessageBoxManager.GetMessageBoxStandard("Уведомление",
            "Вы хотите удалить элемент?",
            MsBox.Avalonia.Enums.ButtonEnum.YesNo,MsBox.Avalonia.Enums.Icon.Question);
        var result = await message.ShowAsync();

        if (result == MsBox.Avalonia.Enums.ButtonResult.Yes)
        {
            ctx.Tovars.Remove(product!);
            ctx.SaveChanges();

            GetProduct();
        }

    }
}