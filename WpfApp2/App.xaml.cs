using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows.Threading;
using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;

namespace WpfApp2;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private void App_OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        var metroWindow = Current.MainWindow as MetroWindow;
        metroWindow.ShowMessageAsync(
            "Nieoczekiwany wyjątek",
            "Wystąpił błąd: "
            + Environment.NewLine
            + e.Exception.Message);
        e.Handled = true;
    }
}