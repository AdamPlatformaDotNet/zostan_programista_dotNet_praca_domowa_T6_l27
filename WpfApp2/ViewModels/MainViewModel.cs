using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;
using WpfApp2.Commands;
using WpfApp2.Data;
using WpfApp2.Models;
using WpfApp2.Models.Domains;
using WpfApp2.Properties;

namespace WpfApp2.ViewModels;

public class MainViewModel : BaseViewModel
{
    private Repository _repo = new Repository();
    private StudentWrapper _selectedStudent { get; set; }
    public StudentWrapper SelectedStudentWrapper
    {
        get
        {
            return _selectedStudent;
        }
        set
        {
            _selectedStudent = value;
            OnPropertyChanged();
        }
    }
    
    private WindowState _windowState;
    public WindowState WindowState
    {
        get => _windowState;
        set
        {
            _windowState = value;
            OnPropertyChanged();
        }
    }
    
    private ObservableCollection<StudentWrapper> _students { get; set; }
    public ObservableCollection<StudentWrapper> Students
    {
        get
        {
            return _students;
        }
        set
        {
            _students = value;
            OnPropertyChanged();
        }
    }
    
    private int _selectedGroupId { get; set; }
    public int SelectedGroupId
    {
        get
        {
            return _selectedGroupId;
        }
        set
        {
            _selectedGroupId = value;
            OnPropertyChanged();
        }
    }
    
    private ObservableCollection<Group> _group { get; set; }
    public ObservableCollection<Group> Groups
    {
        get
        {
            return _group;
        }
        set
        {
            _group = value;
            OnPropertyChanged();
        }
    }
    
    public ICommand AddStudentCommand { get; set; }
    public ICommand EditStudentCommand { get; set; }
    public ICommand DeleteStudentCommand { get; set; }
    public ICommand RefreshStudentCommand { get; set; }
    public ICommand SettingsCommand { get; set; }
    public ICommand WindowClosingCommand { get; set; }

    public MainViewModel()
    {
        AddStudentCommand = new RelayCommand(AddEditStudent);
        EditStudentCommand = new RelayCommand(AddEditStudent, CanEditDeleteStudent);
        DeleteStudentCommand = new AsyncRelayCommand(DeleteStudent, CanEditDeleteStudent);
        RefreshStudentCommand = new RelayCommand(RefreshStudents);
        SettingsCommand = new RelayCommand(SettingsWindows);
        WindowClosingCommand = new RelayCommand(WindowClosing);

        RefreshDiary();
        InitGroup();
        
        WindowState =  Settings.Default.IsMaximize ? WindowState.Maximized : WindowState.Normal;
    }

    private void RefreshStudents(object obj)
    {
        RefreshDiary();
    }

    private void SettingsWindows(object obj)
    {
        var openSettingsWindow = new SettingsView();
        openSettingsWindow.Closed += Settings_Closed;
        openSettingsWindow.ShowDialog();
    }
    
    private void Settings_Closed(object sender, EventArgs e)
    {
        RefreshDiary();
    }
    
    private void AddEditStudent(object obj)
    {
        var addEditStudentWindow = new AddEditStudentView(obj as StudentWrapper);
        addEditStudentWindow.Closed += AddEditStudentWindow_Closed;
        addEditStudentWindow.ShowDialog();
    }

    private void AddEditStudentWindow_Closed(object sender, EventArgs e)
    {
        RefreshDiary();
    }
    
    private async Task DeleteStudent(object obj)
    {
        var metroWindow = (MetroWindow)Application.Current.MainWindow;
        var dialog = await metroWindow.ShowMessageAsync(
            "Usuwanie ucznia",
            $"Czy chcesz usunąć ?",
            MessageDialogStyle.AffirmativeAndNegative
            );

        if (dialog != MessageDialogResult.Affirmative)
        {
            return;
        }

        _repo.DeleteStudent(_selectedStudent.Id);
        RefreshDiary();
    }
    
    private bool CanEditDeleteStudent(object obj)
    {
        return SelectedStudentWrapper != null;
    }

    private void RefreshDiary()
    {
       Students = new ObservableCollection<StudentWrapper>(_repo.GetStudents(SelectedGroupId));
    }

    private void InitGroup()
    {
        var groups = _repo.GetGroups();
        groups.Insert(0, new Group { Id = 0, Name = "--Brak--" });
        Groups = new ObservableCollection<Group>(groups);
        
        SelectedGroupId = 0;
    }

    private void WindowClosing(object sender)
    {
        Settings.Default.IsMaximize = WindowState == WindowState.Maximized;
        Settings.Default.Save();
    }
}