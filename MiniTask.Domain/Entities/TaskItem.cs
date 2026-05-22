

using MiniTask.Domain.Entities;
using MiniTask.Domain.Enums;

public class TaskItem
{
    public Guid Id { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public TaskStatuss Status { get; set; }

    public TaskPriority Priority { get; set; }

    public DateTime DueDate { get; set; }

    public Guid ProjectId { get; set; }

    public Project Project { get; set; }

    public Guid? AssigneeId { get; set; }

    public Users Assignee { get; set; }
}