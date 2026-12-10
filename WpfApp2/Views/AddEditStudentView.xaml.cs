using System.Windows;
using System.Windows.Input;
using MahApps.Metro.Controls;
using WpfApp2.Commands;
using WpfApp2.Models;
using WpfApp2.ViewModels;

namespace WpfApp2;

public partial class AddEditStudentView : MetroWindow
{
    public AddEditStudentView(StudentWrapper studentWrapper = null)
    {
        InitializeComponent();
        DataContext = new AddEditStudentViewModel(studentWrapper);
    }
}