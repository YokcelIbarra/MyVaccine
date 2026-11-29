using FluentValidation;
using Microsoft.EntityFrameworkCore;
using MyVaccine.WebApi.Dtos;
using MyVaccine.WebApi.Models;
using MyVaccine.WebApi.Repositories.Contracts;

namespace MyVaccine.WebApi.Configurations.Validators;

public class FamilyGroupRequestDtoValidator : AbstractValidator<FamilyGroupRequestDto>
{
    public FamilyGroupRequestDtoValidator(IBaseRepository<User> users)
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(255);
        RuleFor(request => request.UserIds)
            .NotNull()
            .Must(ids => ids == null || ids.Distinct().Count() == ids.Count)
            .WithMessage("UserIds cannot contain duplicates.")
            .MustAsync(async (ids, cancellationToken) =>
                ids != null && await users.GetAll().CountAsync(
                    user => ids.Contains(user.UserId), cancellationToken) == ids.Count)
            .WithMessage("One or more specified users do not exist.");
    }
}

public class AllergyRequestDtoValidator : AbstractValidator<AllergyRequestDto>
{
    public AllergyRequestDtoValidator(IBaseRepository<User> users)
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(100);
        RuleFor(request => request.UserId)
            .GreaterThan(0)
            .MustAsync(async (id, cancellationToken) =>
                await users.GetAll().AnyAsync(user => user.UserId == id, cancellationToken))
            .WithMessage("The specified user does not exist.");
    }
}

public class VaccineRequestDtoValidator : AbstractValidator<VaccineRequestDto>
{
    public VaccineRequestDtoValidator(IBaseRepository<VaccineCategory> categories)
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(255);
        RuleFor(request => request.CategoryIds)
            .NotNull()
            .Must(ids => ids == null || ids.Distinct().Count() == ids.Count)
            .WithMessage("CategoryIds cannot contain duplicates.")
            .MustAsync(async (ids, cancellationToken) =>
                ids != null && await categories.GetAll().CountAsync(
                    category => ids.Contains(category.VaccineCategoryId), cancellationToken) == ids.Count)
            .WithMessage("One or more specified vaccine categories do not exist.");
    }
}

public class VaccineCategoryRequestDtoValidator : AbstractValidator<VaccineCategoryRequestDto>
{
    public VaccineCategoryRequestDtoValidator(IBaseRepository<Vaccine> vaccines)
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(100);
        RuleFor(request => request.VaccineIds)
            .NotNull()
            .Must(ids => ids == null || ids.Distinct().Count() == ids.Count)
            .WithMessage("VaccineIds cannot contain duplicates.")
            .MustAsync(async (ids, cancellationToken) =>
                ids != null && await vaccines.GetAll().CountAsync(
                    vaccine => ids.Contains(vaccine.VaccineId), cancellationToken) == ids.Count)
            .WithMessage("One or more specified vaccines do not exist.");
    }
}

public class VaccineRecordRequestDtoValidator : AbstractValidator<VaccineRecordRequestDto>
{
    public VaccineRecordRequestDtoValidator(
        IBaseRepository<User> users,
        IBaseRepository<Dependent> dependents,
        IBaseRepository<Vaccine> vaccines)
    {
        RuleFor(request => request.UserId)
            .GreaterThan(0)
            .MustAsync(async (id, cancellationToken) =>
                await users.GetAll().AnyAsync(user => user.UserId == id, cancellationToken))
            .WithMessage("The specified user does not exist.");
        RuleFor(request => request.DependentId)
            .GreaterThan(0)
            .MustAsync(async (request, dependentId, cancellationToken) =>
                await dependents.GetAll().AnyAsync(
                    dependent => dependent.DependentId == dependentId &&
                        dependent.UserId == request.UserId,
                    cancellationToken))
            .WithMessage("The dependent must exist and belong to the specified user.");
        RuleFor(request => request.VaccineId)
            .GreaterThan(0)
            .MustAsync(async (id, cancellationToken) =>
                await vaccines.GetAll().AnyAsync(vaccine => vaccine.VaccineId == id, cancellationToken))
            .WithMessage("The specified vaccine does not exist.");
        RuleFor(request => request.DateAdministered)
            .NotEmpty()
            .Must(date => date <= DateTime.UtcNow);
        RuleFor(request => request.AdministeredLocation).MaximumLength(255);
        RuleFor(request => request.AdministeredBy).MaximumLength(255);
    }
}

public class UserCreateRequestDtoValidator : AbstractValidator<UserCreateRequestDto>
{
    public UserCreateRequestDtoValidator()
    {
        RuleFor(request => request.Username).NotEmpty().MaximumLength(256);
        RuleFor(request => request.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches("[A-Z]").WithMessage("Password must contain an uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain a lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain a digit.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain a non-alphanumeric character.");
        RuleFor(request => request.FirstName).NotEmpty().MaximumLength(255);
        RuleFor(request => request.LastName).NotEmpty().MaximumLength(255);
    }
}

public class UserUpdateRequestDtoValidator : AbstractValidator<UserUpdateRequestDto>
{
    public UserUpdateRequestDtoValidator()
    {
        RuleFor(request => request.FirstName).NotEmpty().MaximumLength(255);
        RuleFor(request => request.LastName).NotEmpty().MaximumLength(255);
    }
}
