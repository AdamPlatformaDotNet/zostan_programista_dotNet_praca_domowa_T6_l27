using System.Windows;
using System.Windows.Input;
using WpfApp2.Commands;

namespace WpfApp2.ViewModels;

public class SettingsViewModel : BaseViewModel
{
    public ICommand CloseCommand { get; set; }
    public ICommand ConfirmCommand { get; set; }

    public SettingsViewModel()
    {
        CloseCommand = new RelayCommand(Close);
        ConfirmCommand = new RelayCommand(Confirm);
    }
    
    private void Close(object obj)
    {
        CloseWindow(obj as Window);
    }

    private void CloseWindow(Window window)
    {
        window.Close();
    }

    private void Confirm(object obj)
    {
        CloseWindow(obj as Window);
    }
}