using System.Windows;
using StudentPlanner.Models;

namespace StudentPlanner.Dialogs;

public partial class AssignmentDialog : Window
{
    private readonly Assignment? _existing;
    private readonly IReadOnlyList<Course> _courses;
    public Assignment? Result { get; private set; }

    public AssignmentDialog(IEnumerable<Course> courses, Assignment? assignment = null)
    {
        InitializeComponent();
        _courses = courses.ToList();
        _existing = assignment;
        Heading.Text = assignment is null ? "New assignment" : "Edit assignment";
        CourseBox.ItemsSource = _courses;
        CourseBox.SelectedItem = _courses.FirstOrDefault(c => c.Id == assignment?.CourseId) ?? _courses.FirstOrDefault();
        TitleBox.Text = assignment?.Title ?? "";
        DueDateBox.SelectedDate = assignment?.DueDate ?? DateTime.Today.AddDays(1);
        PriorityBox.ItemsSource = new[] { "High", "Medium", "Low" };
        PriorityBox.SelectedItem = assignment?.Priority ?? "Medium";
        NotesBox.Text = assignment?.Notes ?? "";
        Loaded += (_, _) => TitleBox.Focus();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var title = TitleBox.Text.Trim();
        if (title.Length < 2)
        {
            ShowError("Enter an assignment title with at least 2 characters.");
            TitleBox.Focus();
            return;
        }
        if (title.Length > 120)
        {
            ShowError("Assignment titles can be up to 120 characters.");
            TitleBox.Focus();
            return;
        }
        if (CourseBox.SelectedItem is not Course course || !_courses.Any(c => c.Id == course.Id))
        {
            ShowError("Choose a course for this assignment.");
            CourseBox.Focus();
            return;
        }
        if (DueDateBox.SelectedDate is not DateTime dueDate)
        {
            ShowError("Choose a due date.");
            DueDateBox.Focus();
            return;
        }
        Result = new Assignment
        {
            Id = _existing?.Id ?? Guid.NewGuid(),
            Title = title,
            CourseId = course.Id,
            DueDate = dueDate.Date,
            Priority = PriorityBox.SelectedItem as string ?? "Medium",
            IsCompleted = _existing?.IsCompleted ?? false,
            Notes = NotesBox.Text.Trim()
        };
        DialogResult = true;
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.Visibility = Visibility.Visible;
    }
}
