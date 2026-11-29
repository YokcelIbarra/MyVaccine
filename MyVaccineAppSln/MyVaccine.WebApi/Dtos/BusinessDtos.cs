namespace MyVaccine.WebApi.Dtos;

public class FamilyGroupRequestDto
{
    public string Name { get; set; } = string.Empty;
    public List<int> UserIds { get; set; } = new();
}

public class FamilyGroupResponseDto
{
    public int FamilyGroupId { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<int> UserIds { get; set; } = new();
}

public class AllergyRequestDto
{
    public string Name { get; set; } = string.Empty;
    public int UserId { get; set; }
}

public class AllergyResponseDto
{
    public int AllergyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int UserId { get; set; }
}

public class VaccineRequestDto
{
    public string Name { get; set; } = string.Empty;
    public bool RequiresBooster { get; set; }
    public List<int> CategoryIds { get; set; } = new();
}

public class VaccineResponseDto
{
    public int VaccineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool RequiresBooster { get; set; }
    public List<int> CategoryIds { get; set; } = new();
}

public class VaccineCategoryRequestDto
{
    public string Name { get; set; } = string.Empty;
    public List<int> VaccineIds { get; set; } = new();
}

public class VaccineCategoryResponseDto
{
    public int VaccineCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<int> VaccineIds { get; set; } = new();
}

public class VaccineRecordRequestDto
{
    public int UserId { get; set; }
    public int DependentId { get; set; }
    public int VaccineId { get; set; }
    public DateTime DateAdministered { get; set; }
    public string? AdministeredLocation { get; set; }
    public string? AdministeredBy { get; set; }
}

public class VaccineRecordResponseDto
{
    public int VaccineRecordId { get; set; }
    public int UserId { get; set; }
    public int DependentId { get; set; }
    public int VaccineId { get; set; }
    public DateTime DateAdministered { get; set; }
    public string? AdministeredLocation { get; set; }
    public string? AdministeredBy { get; set; }
}

public class UserCreateRequestDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

public class UserUpdateRequestDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

public class UserResponseDto
{
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
