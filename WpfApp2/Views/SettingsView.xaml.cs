using System.Windows;
using MahApps.Metro.Controls;
using WpfApp2.ViewModels;

namespace WpfApp2;

public partial class SettingsView : MetroWindow
{
    public SettingsView()
    {
        InitializeComponent();
        DataContext = new SettingsViewModel();
    }
}