using Avalonia.Controls;
using Avalonia.Interactivity;

namespace calculadora;

public partial class AvisoDivisionWindow : Window
{
    public AvisoDivisionWindow() => InitializeComponent();

    private void Aceptar_Click(object? sender, RoutedEventArgs e) => Close();
}
