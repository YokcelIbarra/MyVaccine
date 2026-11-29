using MyVaccine.WebApi.Dtos;

namespace MyVaccine.WebApi.Services.Contracts;

public interface IFamilyGroupService
{
    Task<IEnumerable<FamilyGroupResponseDto>> GetAll();
    Task<FamilyGroupResponseDto?> GetById(int id);
    Task<FamilyGroupResponseDto> Add(FamilyGroupRequestDto request);
    Task<FamilyGroupResponseDto?> Update(FamilyGroupRequestDto request, int id);
    Task<FamilyGroupResponseDto?> Delete(int id);
}

public interface IAllergyService
{
    Task<IEnumerable<AllergyResponseDto>> GetAll();
    Task<AllergyResponseDto?> GetById(int id);
    Task<AllergyResponseDto> Add(AllergyRequestDto request);
    Task<AllergyResponseDto?> Update(AllergyRequestDto request, int id);
    Task<AllergyResponseDto?> Delete(int id);
}

public interface IVaccineService
{
    Task<IEnumerable<VaccineResponseDto>> GetAll();
    Task<VaccineResponseDto?> GetById(int id);
    Task<VaccineResponseDto> Add(VaccineRequestDto request);
    Task<VaccineResponseDto?> Update(VaccineRequestDto request, int id);
    Task<VaccineResponseDto?> Delete(int id);
}

public interface IVaccineCategoryService
{
    Task<IEnumerable<VaccineCategoryResponseDto>> GetAll();
    Task<VaccineCategoryResponseDto?> GetById(int id);
    Task<VaccineCategoryResponseDto> Add(VaccineCategoryRequestDto request);
    Task<VaccineCategoryResponseDto?> Update(VaccineCategoryRequestDto request, int id);
    Task<VaccineCategoryResponseDto?> Delete(int id);
}

public interface IVaccineRecordService
{
    Task<IEnumerable<VaccineRecordResponseDto>> GetAll();
    Task<VaccineRecordResponseDto?> GetById(int id);
    Task<VaccineRecordResponseDto> Add(VaccineRecordRequestDto request);
    Task<VaccineRecordResponseDto?> Update(VaccineRecordRequestDto request, int id);
    Task<VaccineRecordResponseDto?> Delete(int id);
}
