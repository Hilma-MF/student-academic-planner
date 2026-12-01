namespace StudentPlanner.Models;

public sealed class PlannerData
{
    public List<Course> Courses { get; set; } = [];
    public List<Assignment> Assignments { get; set; } = [];
}
