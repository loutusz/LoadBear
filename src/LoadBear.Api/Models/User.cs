using LoadBear.Api.Models.Enums;

namespace LoadBear.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public ICollection<KnowledgeItem> KnowledgeItems { get; set; } = new List<KnowledgeItem>();
}
