namespace PropertyRentalSystem.Application.DTOs;

public class PropertyResponseDto : PropertyBaseDto
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
