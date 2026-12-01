using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudentPlanner.Models;

namespace StudentPlanner.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private string _currentPage = "Dashboard";
    private string _searchText = "";
    private string _selectedCourseFilter = "*";
    private string _selectedStatusFilter = "All statuses";
    private string _selectedDateFilter = "Any date";

    public ObservableCollection<Course> Courses { get; } = [];
    public ObservableCollection<Assignment> Assignments { get; } = [];
    public ObservableCollection<AssignmentRow> VisibleAssignments { get; } = [];
    public ObservableCollection<AssignmentRow> UpcomingAssignments { get; } = [];
    public ObservableCollection<CourseCard> CourseCards { get; } = [];
    public ObservableCollection<CourseFilterOption> CourseFilters { get; } = [];
    public IReadOnlyList<string> StatusFilters { get; } = ["All statuses", "To do", "Completed"];
    public IReadOnlyList<string> DateFilters { get; } = ["Any date", "Overdue", "Today", "Next 7 days", "Next 30 days"];

    public string CurrentPage { get => _currentPage; set { if (Set(ref _currentPage, value)) OnPropertyChanged(nameof(IsDashboard)); OnPropertyChanged(nameof(IsAssignments)); OnPropertyChanged(nameof(IsCourses)); } }
    public bool IsDashboard => CurrentPage == "Dashboard";
    public bool IsAssignments => CurrentPage == "Assignments";
    public bool IsCourses => CurrentPage == "Courses";
    public string SearchText { get => _searchText; set { if (Set(ref _searchText, value)) RefreshViews(); } }
    public string SelectedCourseFilter { get => _selectedCourseFilter; set { if (Set(ref _selectedCourseFilter, value)) RefreshViews(); } }
    public string SelectedStatusFilter { get => _selectedStatusFilter; set { if (Set(ref _selectedStatusFilter, value)) RefreshViews(); } }
    public string SelectedDateFilter { get => _selectedDateFilter; set { if (Set(ref _selectedDateFilter, value)) RefreshViews(); } }
    public int CourseCount => Courses.Count;
    public int AssignmentCount => Assignments.Count;
    public int PendingCount => Assignments.Count(a => !a.IsCompleted);
    public int CompletedCount => Assignments.Count(a => a.IsCompleted);
    public int OverdueCount => Assignments.Count(a => !a.IsCompleted && a.DueDate.Date < DateTime.Today);
    public int DueSoonCount => Assignments.Count(a => !a.IsCompleted && a.DueDate.Date >= DateTime.Today && a.DueDate.Date <= DateTime.Today.AddDays(7));
    public string TodayLabel => DateTime.Now.ToString("dddd, MMMM d, yyyy");

    public MainViewModel(IEnumerable<Course> courses, IEnumerable<Assignment> assignments)
    {
        foreach (var course in courses) Courses.Add(course);
        foreach (var assignment in assignments) Assignments.Add(assignment);
        Courses.CollectionChanged += (_, _) => RefreshViews();
        Assignments.CollectionChanged += (_, _) => RefreshViews();
        RefreshViews();
    }

    public Course? FindCourse(Guid id) => Courses.FirstOrDefault(c => c.Id == id);

    public void RefreshViews()
    {
        CourseFilters.Clear();
        CourseFilters.Add(new CourseFilterOption("*", "All courses"));
        foreach (var course in Courses.OrderBy(c => c.Name))
            CourseFilters.Add(new CourseFilterOption(course.Id.ToString("N"), course.DisplayName));
        if (!CourseFilters.Any(f => f.Value == SelectedCourseFilter))
        {
            _selectedCourseFilter = "*";
            OnPropertyChanged(nameof(SelectedCourseFilter));
        }

        var filtered = Assignments.AsEnumerable();
        if (_selectedCourseFilter != "*" && Guid.TryParseExact(_selectedCourseFilter, "N", out var courseId))
            filtered = filtered.Where(a => a.CourseId == courseId);
        filtered = _selectedStatusFilter switch
        {
            "To do" => filtered.Where(a => !a.IsCompleted),
            "Completed" => filtered.Where(a => a.IsCompleted),
            _ => filtered
        };
        var today = DateTime.Today;
        filtered = _selectedDateFilter switch
        {
            "Overdue" => filtered.Where(a => !a.IsCompleted && a.DueDate.Date < today),
            "Today" => filtered.Where(a => a.DueDate.Date == today),
            "Next 7 days" => filtered.Where(a => a.DueDate.Date >= today && a.DueDate.Date <= today.AddDays(7)),
            "Next 30 days" => filtered.Where(a => a.DueDate.Date >= today && a.DueDate.Date <= today.AddDays(30)),
            _ => filtered
        };
        if (!string.IsNullOrWhiteSpace(_searchText))
        {
            var query = _searchText.Trim();
            filtered = filtered.Where(a => a.Title.Contains(query, StringComparison.CurrentCultureIgnoreCase)
                || a.Notes.Contains(query, StringComparison.CurrentCultureIgnoreCase)
                || (FindCourse(a.CourseId)?.DisplayName.Contains(query, StringComparison.CurrentCultureIgnoreCase) ?? false));
        }

        VisibleAssignments.Clear();
        foreach (var assignment in filtered.OrderBy(a => a.IsCompleted).ThenBy(a => a.DueDate).ThenBy(a => a.Title))
            VisibleAssignments.Add(new AssignmentRow(assignment, FindCourse(assignment.CourseId)));

        UpcomingAssignments.Clear();
        foreach (var assignment in Assignments.Where(a => !a.IsCompleted && a.DueDate.Date >= today)
                     .OrderBy(a => a.DueDate).Take(5))
            UpcomingAssignments.Add(new AssignmentRow(assignment, FindCourse(assignment.CourseId)));

        CourseCards.Clear();
        foreach (var course in Courses.OrderBy(c => c.Name))
            CourseCards.Add(new CourseCard(course, Assignments.Count(a => a.CourseId == course.Id), Assignments.Count(a => a.CourseId == course.Id && !a.IsCompleted)));

        OnPropertyChanged(nameof(CourseCount));
        OnPropertyChanged(nameof(AssignmentCount));
        OnPropertyChanged(nameof(PendingCount));
        OnPropertyChanged(nameof(CompletedCount));
        OnPropertyChanged(nameof(OverdueCount));
        OnPropertyChanged(nameof(DueSoonCount));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(name);
        return true;
    }
    private void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public sealed class AssignmentRow : INotifyPropertyChanged
{
    public Assignment Assignment { get; }
    public Course? Course { get; }
    public string CourseName => Course?.DisplayName ?? "Course removed";
    public string CourseColor => Course?.Color ?? "#AAB3C3";
    public string DueLabel => Assignment.DueDate.Date == DateTime.Today
        ? "Today"
        : !Assignment.IsCompleted && Assignment.DueDate.Date < DateTime.Today
            ? $"Overdue · {Assignment.DueDate:MMM d}"
            : Assignment.DueDate.ToString("MMM d, yyyy");
    public string DueTone => !Assignment.IsCompleted && Assignment.DueDate.Date < DateTime.Today ? "Overdue" : DueLabel;
    public bool IsCompleted { get => Assignment.IsCompleted; set { Assignment.IsCompleted = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCompleted))); PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DueTone))); } }
    public AssignmentRow(Assignment assignment, Course? course) { Assignment = assignment; Course = course; }
    public event PropertyChangedEventHandler? PropertyChanged;
}

public sealed record CourseFilterOption(string Value, string Display);
public sealed record CourseCard(Course Course, int AssignmentCount, int PendingCount);
