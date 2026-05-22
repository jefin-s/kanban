

namespace MiniTask.Domain.Entities
{
    public  class Users
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public ICollection<ProjectMember> ProjectMembers { get; set; }
    }
}
