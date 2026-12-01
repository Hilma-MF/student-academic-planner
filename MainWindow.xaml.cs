using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using StudentPlanner.Dialogs;
using StudentPlanner.Models;
using StudentPlanner.Services;
using StudentPlanner.ViewModels;

namespace StudentPlanner;

public partial class MainWindow : Window
{
    private readonly PlannerStorage _storage = new();
    private readonly MainViewModel _viewModel;
    private string? _loadError;

    public MainWindow()
    {
        InitializeComponent();
        PlannerData data;
        try
        {
            data = _storage.Load();
        }
        catch (Exception ex)
        {
            data = new PlannerData();
            _loadError = ex.Message;
        }
        _viewModel = new MainViewModel(data.Courses, data.Assignments);
        DataContext = _viewModel;
        if (_loadError is not null)
            Loaded += (_, _) => MessageBox.Show(this, $"Your saved planner data could not be read. The app opened with an empty planner.\n\nDetails: {_loadError}", "Could not load planner data", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private void Dashboard_Click(object sender, RoutedEventArgs e) => _viewModel.CurrentPage = "Dashboard";
    private void Assignments_Click(object sender, RoutedEventArgs e) => _viewModel.CurrentPage = "Assignments";
    private void Courses_Click(object sender, RoutedEventArgs e) => _viewModel.CurrentPage = "Courses";

    private void AddCourse_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new CourseDialog { Owner = this };
        if (dialog.ShowDialog() != true || dialog.Result is not Course course) return;
        _viewModel.Courses.Add(course);
        _viewModel.RefreshViews();
        SaveData();
    }

    private void EditCourse_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not Course existing) return;
        var dialog = new CourseDialog(existing) { Owner = this };
        if (dialog.ShowDialog() != true || dialog.Result is not Course updated) return;
        existing.Name = updated.Name;
        existing.Code = updated.Code;
        existing.Instructor = updated.Instructor;
        existing.Color = updated.Color;
        _viewModel.RefreshViews();
        SaveData();
    }

    private void DeleteCourse_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not Course course) return;
        var linked = _viewModel.Assignments.Count(a => a.CourseId == course.Id);
        var detail = linked == 0 ? "This course has no assignments." : $"This will also remove {linked} linked assignment{(linked == 1 ? "" : "s")}.";
        if (MessageBox.Show(this, $"Delete {course.DisplayName}?\n\n{detail}", "Delete course", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        _viewModel.Courses.Remove(course);
        foreach (var assignment in _viewModel.Assignments.Where(a => a.CourseId == course.Id).ToList())
            _viewModel.Assignments.Remove(assignment);
        _viewModel.RefreshViews();
        SaveData();
    }

    private void AddAssignment_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Courses.Count == 0)
        {
            var answer = MessageBox.Show(this, "Add a course before creating its first assignment?", "Course needed", MessageBoxButton.YesNo, MessageBoxImage.Information);
            if (answer != MessageBoxResult.Yes) return;
            AddCourse_Click(sender, e);
            if (_viewModel.Courses.Count == 0) return;
        }
        var dialog = new AssignmentDialog(_viewModel.Courses) { Owner = this };
        if (dialog.ShowDialog() != true || dialog.Result is not Assignment assignment) return;
        _viewModel.Assignments.Add(assignment);
        _viewModel.RefreshViews();
        SaveData();
    }

    private void EditAssignment_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not AssignmentRow row) return;
        var dialog = new AssignmentDialog(_viewModel.Courses, row.Assignment) { Owner = this };
        if (dialog.ShowDialog() != true || dialog.Result is not Assignment updated) return;
        CopyAssignment(updated, row.Assignment);
        _viewModel.RefreshViews();
        SaveData();
    }

    private void DeleteAssignment_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not AssignmentRow row) return;
        if (MessageBox.Show(this, $"Delete ‘{row.Assignment.Title}’?", "Delete assignment", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        _viewModel.Assignments.Remove(row.Assignment);
        _viewModel.RefreshViews();
        SaveData();
    }

    private void AssignmentStatus_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is not AssignmentRow row) return;
        _viewModel.RefreshViews();
        SaveData();
    }

    private void CompleteAssignment_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is not AssignmentRow row) return;
        row.IsCompleted = true;
        _viewModel.RefreshViews();
        SaveData();
    }

    private void ShowCompleted_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.CurrentPage = "Assignments";
        _viewModel.SearchText = "";
        _viewModel.SelectedCourseFilter = "*";
        _viewModel.SelectedDateFilter = "Any date";
        _viewModel.SelectedStatusFilter = "Completed";
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if ((Keyboard.Modifiers & ModifierKeys.Control) == 0) return;
        if (e.Key == Key.N && (Keyboard.Modifiers & ModifierKeys.Shift) != 0)
        {
            AddCourse_Click(this, new RoutedEventArgs());
            e.Handled = true;
        }
        else if (e.Key == Key.N)
        {
            AddAssignment_Click(this, new RoutedEventArgs());
            e.Handled = true;
        }
        else if (e.Key == Key.F)
        {
            _viewModel.CurrentPage = "Assignments";
            SearchBox.Focus();
            e.Handled = true;
        }
    }

    private static void CopyAssignment(Assignment source, Assignment target)
    {
        target.Title = source.Title;
        target.CourseId = source.CourseId;
        target.DueDate = source.DueDate;
        target.Priority = source.Priority;
        target.IsCompleted = source.IsCompleted;
        target.Notes = source.Notes;
    }

    private void SaveData()
    {
        try
        {
            _storage.Save(new PlannerData { Courses = _viewModel.Courses.ToList(), Assignments = _viewModel.Assignments.ToList() });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Your changes are still visible, but they could not be saved to this device.\n\nDetails: {ex.Message}", "Could not save planner data", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
