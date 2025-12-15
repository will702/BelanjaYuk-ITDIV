namespace BelanjaYuk.Api.Models;

public class LtGender
{
    public Guid IdGender { get; set; }
    public string GenderName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

