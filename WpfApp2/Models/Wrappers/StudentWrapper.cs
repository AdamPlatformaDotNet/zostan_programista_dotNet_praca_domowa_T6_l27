using System.ComponentModel;
using WpfApp2.Models.Domains;

namespace WpfApp2.Models;

public class StudentWrapper :  IDataErrorInfo
{
    public string Technology { get; set; }
    public string Physics { get; set; }
    public string PolishLang { get; set; }
    public string ForeignLang { get; set; }
    public string Math { get; set; }
    public string Error { get; set; }
    private bool _isFristNameValid;
    private bool _isLastNameValid;
    public bool IsValid => _isFristNameValid && _isLastNameValid && GroupWrapper.IsValid;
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
                        _isFristNameValid = false;
                    }
                    else
                    {
                        Error = string.Empty;
                        _isFristNameValid = true;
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
                    break;
            }

            return Error;
        }
    }

}