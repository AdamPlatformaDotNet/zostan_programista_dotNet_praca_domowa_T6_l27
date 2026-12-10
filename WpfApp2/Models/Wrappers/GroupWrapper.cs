using System.ComponentModel;
using WpfApp2.Models.Domains;

namespace WpfApp2.Models;

public class GroupWrapper : IDataErrorInfo
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Error { get; set; }
    private bool _isIdValid;
    public bool IsValid => _isIdValid;
    public string this[string columnName]
    {
        get
        {
            switch (columnName)
            {
                case nameof(Id):
                    if (Id == 0)
                    {
                        Error = "Wybierz grupę";
                        _isIdValid = false;
                    }
                    else
                    {
                        Error = string.Empty;
                        _isIdValid = true;
                    }
                    break;
                default:
                    break;
            }
            return Error;
        }
    }
}