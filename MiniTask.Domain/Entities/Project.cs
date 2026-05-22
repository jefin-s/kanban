using MiniTask.Domain.Entities;

public class Project
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public ICollection<TaskItem> Tasks { get; set; }

    public ICollection<ProjectMember> Members { get; set; }
}