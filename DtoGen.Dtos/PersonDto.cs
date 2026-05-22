namespace DtoGen.Dtos;

[GenerateDtos]
public class PersonDto
{
    [Lite]
    public int Id { get; set; }

    [Lite]
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    [Lite]
    public string Email { get; set; } = string.Empty;
}
