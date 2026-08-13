namespace AssignmentManagment.DTO;

public class UserTypeDTO
{
    public int Id { get; set; }
    public string TypeName { get; set; } = string.Empty;
}

public class UpdateUserTypeDTO
{
    public int Id { get; set; }
    public string TypeName { get; set; } = string.Empty;
}
