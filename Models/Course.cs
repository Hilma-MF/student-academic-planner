using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace StudentPlanner.Models;

public sealed class Course : INotifyPropertyChanged
{
    private string _name = "";
    private string _code = "";
    private string _instructor = "";
    private string _color = "#635BFF";

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get => _name; set => Set(ref _name, value); }
    public string Code { get => _code; set => Set(ref _code, value); }
    public string Instructor { get => _instructor; set => Set(ref _instructor, value); }
    public string Color { get => _color; set => Set(ref _color, value); }
    public string DisplayName => string.IsNullOrWhiteSpace(Code) ? Name : $"{Code} · {Name}";

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        if (name is nameof(Name) or nameof(Code)) PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DisplayName)));
    }
}
