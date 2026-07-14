namespace LoadBear.Api.Models;

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public ICollection<KnowledgeItem> KnowledgeItems { get; set; } = new List<KnowledgeItem>();
}
