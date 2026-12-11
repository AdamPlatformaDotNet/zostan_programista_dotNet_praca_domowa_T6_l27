using System.ComponentModel;

namespace WpfApp2.Models;

public class StudentWrapper : IDataErrorInfo
{
    public StudentWrapper()
    {
        Group = new GroupWrapper();
    }

    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Comments { get; set; }
    public bool Activities { get; set; }
    public GroupWrapper Group { get; set; }

    public string Math { get; set; } = string.Empty;
    public string Technology { get; set; } = string.Empty;
    public string Physics { get; set; } = string.Empty;
    public string PolishLang { get; set; } = string.Empty;
    public string ForeignLang { get; set; } = string.Empty;

    public string Error { get; set; } = string.Empty;
    private bool _isFirstNameValid;
    private bool _isLastNameValid;

    public bool IsValid => _isFirstNameValid && _isLastNameValid && Group.IsValid;

    public string this[string columnName]
    {
        get
        {
            switch (columnName)
            {
                case nameof(FirstName):
                    if (string.IsNullOrWhiteSpace(FirstName))
                    {
                        Error = "First name is required";
                        _isFirstNameValid = false;
                    }
                    else
                    {
                        Error = string.Empty;
                        _isFirstNameValid = true;
                    }
                    break;
                case nameof(LastName):
                    if (string.IsNullOrWhiteSpace(LastName))
                    {
                        Error = "Last name is required";
                        _isLastNameValid = false;
                    }
                    else
                    {
                        Error = string.Empty;
                        _isLastNameValid = true;
                    }
                    break;
                default:
                    Error = string.Empty;
                    break;
            }
            return Error;
        }
    }
}