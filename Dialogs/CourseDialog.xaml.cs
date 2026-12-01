using System.Windows;
using StudentPlanner.Models;

namespace StudentPlanner.Dialogs;

public sealed record CourseColor(string Name, string Hex);

public partial class CourseDialog : Window
{
    private readonly Course? _existing;
    private static readonly CourseColor[] Colors =
    [
        new("Iris", "#635BFF"), new("Ocean", "#3B82C4"), new("Teal", "#25A68B"),
        new("Coral", "#E77868"), new("Amber", "#E9A23B"), new("Rose", "#D66C9D")
    ];
    public Course? Result { get; private set; }

    public CourseDialog(Course? course = null)
    {
        InitializeComponent();
        _existing = course;
        Heading.Text = course is null ? "Add a course" : "Edit course";
        NameBox.Text = course?.Name ?? "";
        CodeBox.Text = course?.Code ?? "";
        InstructorBox.Text = course?.Instructor ?? "";
        ColorBox.ItemsSource = Colors;
        ColorBox.SelectedItem = Colors.FirstOrDefault(c => c.Hex == course?.Color) ?? Colors[0];
        Loaded += (_, _) => NameBox.Focus();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var name = NameBox.Text.Trim();
        if (name.Length < 2)
        {
            ShowError("Enter a course name with at least 2 characters.");
            NameBox.Focus();
            return;
        }
        var color = ColorBox.SelectedItem as CourseColor ?? Colors[0];
        Result = new Course
        {
            Id = _existing?.Id ?? Guid.NewGuid(),
            Name = name,
            Code = CodeBox.Text.Trim(),
            Instructor = InstructorBox.Text.Trim(),
            Color = color.Hex
        };
        DialogResult = true;
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.Visibility = Visibility.Visible;
    }
}
