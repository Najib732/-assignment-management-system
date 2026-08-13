namespace AssignmentManagment.Data;

public class UserType
{
    public int Id { get; set; }
    public string TypeName { get; set; } = string.Empty;

    // Navigation Property
    public ICollection<User> Users { get; set; } = new List<User>();
}