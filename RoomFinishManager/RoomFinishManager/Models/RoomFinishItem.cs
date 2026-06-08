using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace RoomFinishManager.Models;

public class RoomFinishItem : INotifyPropertyChanged
{
    private string _roomType = string.Empty;
    private string _floorFinish = string.Empty;
    private string _wallFinish = string.Empty;
    private string _ceilingFinish = string.Empty;
    private string _baseFinish = string.Empty;
    private string _ceilingHeight = string.Empty;
    private string _status = string.Empty;
    private bool _isCheckedForApply;

    public event PropertyChangedEventHandler? PropertyChanged;

    public ElementId RoomElementId { get; set; } = ElementId.InvalidElementId;

    public string RoomNumber { get; set; } = string.Empty;

    public string RoomName { get; set; } = string.Empty;

    public string Level { get; set; } = string.Empty;

    public double Area { get; set; }

    public string RoomType
    {
        get => _roomType;
        set
        {
            _roomType = value;
            OnPropertyChanged();
        }
    }

    public string FloorFinish
    {
        get => _floorFinish;
        set
        {
            _floorFinish = value;
            OnPropertyChanged();
        }
    }

    public string WallFinish
    {
        get => _wallFinish;
        set
        {
            _wallFinish = value;
            OnPropertyChanged();
        }
    }

    public string CeilingFinish
    {
        get => _ceilingFinish;
        set
        {
            _ceilingFinish = value;
            OnPropertyChanged();
        }
    }

    public string BaseFinish
    {
        get => _baseFinish;
        set
        {
            _baseFinish = value;
            OnPropertyChanged();
        }
    }

    public string CeilingHeight
    {
        get => _ceilingHeight;
        set
        {
            _ceilingHeight = value;
            OnPropertyChanged();
        }
    }

    public string Status
    {
        get => _status;
        set
        {
            _status = value;
            OnPropertyChanged();
        }
    }

    public bool IsCheckedForApply
    {
        get => _isCheckedForApply;
        set
        {
            _isCheckedForApply = value;
            OnPropertyChanged();
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
