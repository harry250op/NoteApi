
namespace MiniNotes.Models;

public class Note
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateTime Created { get; set; }

}