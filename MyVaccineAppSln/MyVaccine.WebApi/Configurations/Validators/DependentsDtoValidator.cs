using FluentValidation;
using MyVaccine.WebApi.Dtos.Dependent;
using MyVaccine.WebApi.Models;
using MyVaccine.WebApi.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace MyVaccine.WebApi.Configurations.Validators;

public class DependentsDtoValidator : AbstractValidator<DependentRequestDto>
{
    public DependentsDtoValidator(IBaseRepository<User> users)
    {
        RuleFor(dto => dto.Name).NotEmpty().MaximumLength(255);
        RuleFor(dto => dto.DateOfBirth).NotEmpty().Must(date => date < DateTime.UtcNow);
        RuleFor(dto => dto.UserId).GreaterThan(0)
            .MustAsync(async (id, cancellationToken) =>
                await users.GetAll().AnyAsync(user => user.UserId == id, cancellationToken))
            .WithMessage("The specified user does not exist.");
    }
}
