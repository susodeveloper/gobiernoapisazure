namespace PropertyRentalSystem.Application.DTOs;

public class CreatePropertyDto : PropertyBaseDto
{
    public CreatePropertyDto()
    {
        IsActive = true;
    }
}
