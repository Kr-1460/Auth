using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using Service.DTOs;

namespace Service.UserValidators;

public class UserUpdateValidator : BaseUserValidator<UpdateUserDTO>
{
    public UserUpdateValidator()
    {
    RuleFor(x=>x.Name).NotEmpty().WithMessage("Please enter your name");
    }
}
