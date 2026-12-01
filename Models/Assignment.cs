using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace StudentPlanner.Models;

public sealed class Assignment : INotifyPropertyChanged
{
    private string _title = "";
    private Guid _courseId;
    private DateTime _dueDate = DateTime.Today;
    private string _priority = "Medium";
    private bool _isCompleted;
    private string _notes = "";

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get => _title; set => Set(ref _title, value); }
    public Guid CourseId { get => _courseId; set => Set(ref _courseId, value); }
    public DateTime DueDate { get => _dueDate; set => Set(ref _dueDate, value); }
    public string Priority { get => _priority; set => Set(ref _priority, value); }
    public bool IsCompleted { get => _isCompleted; set => Set(ref _isCompleted, value); }
    public string Notes { get => _notes; set => Set(ref _notes, value); }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
