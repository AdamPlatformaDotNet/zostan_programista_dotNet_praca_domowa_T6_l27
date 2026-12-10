using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using WpfApp2.Commands;
using WpfApp2.Models;
using WpfApp2.Models.Domains;

namespace WpfApp2.ViewModels;

public class AddEditStudentViewModel : BaseViewModel
{
    private StudentWrapper _studentWrapper;
    private Repository _repo = new Repository();

    public StudentWrapper StudentWrapper
    {
        get { return _studentWrapper; }
        set
        {
            _studentWrapper = value;
            OnPropertyChanged();
        }
    }
    
    private bool _isUpdate;

    public bool IsUpdate
    {
        get { return _isUpdate; }
        set
        {
            _isUpdate = value;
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
            // InitGroup();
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
    
    
    public ICommand CloseCommand { get; set; }
    public ICommand ConfirmCommand { get; set; }

    public AddEditStudentViewModel(StudentWrapper studentWrapper = null)
    {
        
        CloseCommand = new RelayCommand(Close);
        ConfirmCommand = new RelayCommand(Confirm);

        if (studentWrapper != null)
        {
            IsUpdate = true;
            StudentWrapper = studentWrapper;
        }
        else
        {
           StudentWrapper = new StudentWrapper();
        }
        InitGroup();
        
    }
    
    private void Confirm(object obj)
    {
        if (!StudentWrapper.IsValid) return;
        if (!IsUpdate)
        {
            AddStudent();
        }
        else
        {
            UpdateStudent();
        }
        CloseWindow(obj as Window);
    }

    private void UpdateStudent()
    {
        _repo.UpdateStudent(StudentWrapper);
    }

    private void AddStudent()
    {
        _repo.AddStudent(StudentWrapper);
    }

    private void Close(object obj)
    {
        CloseWindow(obj as Window);
    }

    private void CloseWindow(Window window)
    {
        window.Close();
    }
    
    private void InitGroup()
    {
        var groups = _repo.GetGroups();
        Groups = new ObservableCollection<Group>(groups);
        
        // SelectedGroupId = Student.Group.Id;
        SelectedGroupId = StudentWrapper.GroupId;
    }
}