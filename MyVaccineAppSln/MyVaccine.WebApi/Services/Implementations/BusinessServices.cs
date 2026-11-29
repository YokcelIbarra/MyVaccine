using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MyVaccine.WebApi.Dtos;
using MyVaccine.WebApi.Models;
using MyVaccine.WebApi.Repositories.Contracts;
using MyVaccine.WebApi.Services.Contracts;

namespace MyVaccine.WebApi.Services.Implementations;

public class FamilyGroupService : IFamilyGroupService
{
    private readonly IBaseRepository<FamilyGroup> _groups;
    private readonly IBaseRepository<User> _users;
    private readonly IMapper _mapper;

    public FamilyGroupService(
        IBaseRepository<FamilyGroup> groups,
        IBaseRepository<User> users,
        IMapper mapper)
    {
        _groups = groups;
        _users = users;
        _mapper = mapper;
    }

    public async Task<IEnumerable<FamilyGroupResponseDto>> GetAll()
    {
        var groups = await _groups.GetAll().Include(group => group.Users).AsNoTracking().ToListAsync();
        return _mapper.Map<IEnumerable<FamilyGroupResponseDto>>(groups);
    }

    public async Task<FamilyGroupResponseDto?> GetById(int id)
    {
        var group = await _groups.GetAll().Include(item => item.Users)
            .AsNoTracking().FirstOrDefaultAsync(item => item.FamilyGroupId == id);
        return group == null ? null : _mapper.Map<FamilyGroupResponseDto>(group);
    }

    public async Task<FamilyGroupResponseDto> Add(FamilyGroupRequestDto request)
    {
        var group = new FamilyGroup
        {
            Name = request.Name,
            Users = await _users.GetAll().Where(user => request.UserIds.Contains(user.UserId)).ToListAsync()
        };
        await _groups.Add(group);
        return _mapper.Map<FamilyGroupResponseDto>(group);
    }

    public async Task<FamilyGroupResponseDto?> Update(FamilyGroupRequestDto request, int id)
    {
        var group = await _groups.GetAll().Include(item => item.Users)
            .FirstOrDefaultAsync(item => item.FamilyGroupId == id);
        if (group == null)
        {
            return null;
        }

        group.Name = request.Name;
        group.Users = await _users.GetAll().Where(user => request.UserIds.Contains(user.UserId)).ToListAsync();
        await _groups.Update(group);
        return _mapper.Map<FamilyGroupResponseDto>(group);
    }

    public async Task<FamilyGroupResponseDto?> Delete(int id)
    {
        var group = await _groups.GetAll().Include(item => item.Users)
            .FirstOrDefaultAsync(item => item.FamilyGroupId == id);
        if (group == null)
        {
            return null;
        }

        var response = _mapper.Map<FamilyGroupResponseDto>(group);
        await _groups.Delete(group);
        return response;
    }
}

public class AllergyService : IAllergyService
{
    private readonly IBaseRepository<Allergy> _allergies;
    private readonly IMapper _mapper;

    public AllergyService(IBaseRepository<Allergy> allergies, IMapper mapper)
    {
        _allergies = allergies;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AllergyResponseDto>> GetAll()
    {
        var allergies = await _allergies.GetAll().AsNoTracking().ToListAsync();
        return _mapper.Map<IEnumerable<AllergyResponseDto>>(allergies);
    }

    public async Task<AllergyResponseDto?> GetById(int id)
    {
        var allergy = await _allergies.FindByAsNoTracking(item => item.AllergyId == id).FirstOrDefaultAsync();
        return allergy == null ? null : _mapper.Map<AllergyResponseDto>(allergy);
    }

    public async Task<AllergyResponseDto> Add(AllergyRequestDto request)
    {
        var allergy = new Allergy { Name = request.Name, UserId = request.UserId };
        await _allergies.Add(allergy);
        return _mapper.Map<AllergyResponseDto>(allergy);
    }

    public async Task<AllergyResponseDto?> Update(AllergyRequestDto request, int id)
    {
        var allergy = await _allergies.FindBy(item => item.AllergyId == id).FirstOrDefaultAsync();
        if (allergy == null)
        {
            return null;
        }

        allergy.Name = request.Name;
        allergy.UserId = request.UserId;
        await _allergies.Update(allergy);
        return _mapper.Map<AllergyResponseDto>(allergy);
    }

    public async Task<AllergyResponseDto?> Delete(int id)
    {
        var allergy = await _allergies.FindBy(item => item.AllergyId == id).FirstOrDefaultAsync();
        if (allergy == null)
        {
            return null;
        }

        var response = _mapper.Map<AllergyResponseDto>(allergy);
        await _allergies.Delete(allergy);
        return response;
    }
}

public class VaccineService : IVaccineService
{
    private readonly IBaseRepository<Vaccine> _vaccines;
    private readonly IBaseRepository<VaccineCategory> _categories;
    private readonly IMapper _mapper;

    public VaccineService(
        IBaseRepository<Vaccine> vaccines,
        IBaseRepository<VaccineCategory> categories,
        IMapper mapper)
    {
        _vaccines = vaccines;
        _categories = categories;
        _mapper = mapper;
    }

    public async Task<IEnumerable<VaccineResponseDto>> GetAll()
    {
        var vaccines = await _vaccines.GetAll().Include(vaccine => vaccine.Categories)
            .AsNoTracking().ToListAsync();
        return _mapper.Map<IEnumerable<VaccineResponseDto>>(vaccines);
    }

    public async Task<VaccineResponseDto?> GetById(int id)
    {
        var vaccine = await _vaccines.GetAll().Include(item => item.Categories)
            .AsNoTracking().FirstOrDefaultAsync(item => item.VaccineId == id);
        return vaccine == null ? null : _mapper.Map<VaccineResponseDto>(vaccine);
    }

    public async Task<VaccineResponseDto> Add(VaccineRequestDto request)
    {
        var vaccine = new Vaccine
        {
            Name = request.Name,
            RequiresBooster = request.RequiresBooster,
            Categories = await _categories.GetAll()
                .Where(category => request.CategoryIds.Contains(category.VaccineCategoryId)).ToListAsync()
        };
        await _vaccines.Add(vaccine);
        return _mapper.Map<VaccineResponseDto>(vaccine);
    }

    public async Task<VaccineResponseDto?> Update(VaccineRequestDto request, int id)
    {
        var vaccine = await _vaccines.GetAll().Include(item => item.Categories)
            .FirstOrDefaultAsync(item => item.VaccineId == id);
        if (vaccine == null)
        {
            return null;
        }

        vaccine.Name = request.Name;
        vaccine.RequiresBooster = request.RequiresBooster;
        vaccine.Categories = await _categories.GetAll()
            .Where(category => request.CategoryIds.Contains(category.VaccineCategoryId)).ToListAsync();
        await _vaccines.Update(vaccine);
        return _mapper.Map<VaccineResponseDto>(vaccine);
    }

    public async Task<VaccineResponseDto?> Delete(int id)
    {
        var vaccine = await _vaccines.GetAll().Include(item => item.Categories)
            .FirstOrDefaultAsync(item => item.VaccineId == id);
        if (vaccine == null)
        {
            return null;
        }

        var response = _mapper.Map<VaccineResponseDto>(vaccine);
        await _vaccines.Delete(vaccine);
        return response;
    }
}

public class VaccineCategoryService : IVaccineCategoryService
{
    private readonly IBaseRepository<VaccineCategory> _categories;
    private readonly IBaseRepository<Vaccine> _vaccines;
    private readonly IMapper _mapper;

    public VaccineCategoryService(
        IBaseRepository<VaccineCategory> categories,
        IBaseRepository<Vaccine> vaccines,
        IMapper mapper)
    {
        _categories = categories;
        _vaccines = vaccines;
        _mapper = mapper;
    }

    public async Task<IEnumerable<VaccineCategoryResponseDto>> GetAll()
    {
        var categories = await _categories.GetAll().Include(category => category.Vaccines)
            .AsNoTracking().ToListAsync();
        return _mapper.Map<IEnumerable<VaccineCategoryResponseDto>>(categories);
    }

    public async Task<VaccineCategoryResponseDto?> GetById(int id)
    {
        var category = await _categories.GetAll().Include(item => item.Vaccines)
            .AsNoTracking().FirstOrDefaultAsync(item => item.VaccineCategoryId == id);
        return category == null ? null : _mapper.Map<VaccineCategoryResponseDto>(category);
    }

    public async Task<VaccineCategoryResponseDto> Add(VaccineCategoryRequestDto request)
    {
        var category = new VaccineCategory
        {
            Name = request.Name,
            Vaccines = await _vaccines.GetAll()
                .Where(vaccine => request.VaccineIds.Contains(vaccine.VaccineId)).ToListAsync()
        };
        await _categories.Add(category);
        return _mapper.Map<VaccineCategoryResponseDto>(category);
    }

    public async Task<VaccineCategoryResponseDto?> Update(VaccineCategoryRequestDto request, int id)
    {
        var category = await _categories.GetAll().Include(item => item.Vaccines)
            .FirstOrDefaultAsync(item => item.VaccineCategoryId == id);
        if (category == null)
        {
            return null;
        }

        category.Name = request.Name;
        category.Vaccines = await _vaccines.GetAll()
            .Where(vaccine => request.VaccineIds.Contains(vaccine.VaccineId)).ToListAsync();
        await _categories.Update(category);
        return _mapper.Map<VaccineCategoryResponseDto>(category);
    }

    public async Task<VaccineCategoryResponseDto?> Delete(int id)
    {
        var category = await _categories.GetAll().Include(item => item.Vaccines)
            .FirstOrDefaultAsync(item => item.VaccineCategoryId == id);
        if (category == null)
        {
            return null;
        }

        var response = _mapper.Map<VaccineCategoryResponseDto>(category);
        await _categories.Delete(category);
        return response;
    }
}

public class VaccineRecordService : IVaccineRecordService
{
    private readonly IBaseRepository<VaccineRecord> _records;
    private readonly IMapper _mapper;

    public VaccineRecordService(IBaseRepository<VaccineRecord> records, IMapper mapper)
    {
        _records = records;
        _mapper = mapper;
    }

    public async Task<IEnumerable<VaccineRecordResponseDto>> GetAll()
    {
        var records = await _records.GetAll().AsNoTracking().ToListAsync();
        return _mapper.Map<IEnumerable<VaccineRecordResponseDto>>(records);
    }

    public async Task<VaccineRecordResponseDto?> GetById(int id)
    {
        var record = await _records.FindByAsNoTracking(item => item.VaccineRecordId == id)
            .FirstOrDefaultAsync();
        return record == null ? null : _mapper.Map<VaccineRecordResponseDto>(record);
    }

    public async Task<VaccineRecordResponseDto> Add(VaccineRecordRequestDto request)
    {
        var record = new VaccineRecord
        {
            UserId = request.UserId,
            DependentId = request.DependentId,
            VaccineId = request.VaccineId,
            DateAdministered = request.DateAdministered,
            AdministeredLocation = request.AdministeredLocation ?? string.Empty,
            AdministeredBy = request.AdministeredBy ?? string.Empty
        };
        await _records.Add(record);
        return _mapper.Map<VaccineRecordResponseDto>(record);
    }

    public async Task<VaccineRecordResponseDto?> Update(VaccineRecordRequestDto request, int id)
    {
        var record = await _records.FindBy(item => item.VaccineRecordId == id).FirstOrDefaultAsync();
        if (record == null)
        {
            return null;
        }

        record.UserId = request.UserId;
        record.DependentId = request.DependentId;
        record.VaccineId = request.VaccineId;
        record.DateAdministered = request.DateAdministered;
        record.AdministeredLocation = request.AdministeredLocation ?? string.Empty;
        record.AdministeredBy = request.AdministeredBy ?? string.Empty;
        await _records.Update(record);
        return _mapper.Map<VaccineRecordResponseDto>(record);
    }

    public async Task<VaccineRecordResponseDto?> Delete(int id)
    {
        var record = await _records.FindBy(item => item.VaccineRecordId == id).FirstOrDefaultAsync();
        if (record == null)
        {
            return null;
        }

        var response = _mapper.Map<VaccineRecordResponseDto>(record);
        await _records.Delete(record);
        return response;
    }
}
