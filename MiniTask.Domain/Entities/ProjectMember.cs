
namespace MiniTask.Domain.Entities
{
    public class ProjectMember
    {
        public int UserId { get; set; }

        public Users User { get; set; }

        public int ProjectId { get; set; }

        public Project Project { get; set; }
    }
}
