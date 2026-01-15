using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using FluentValidation;
using Service.DTOs;

namespace Service.UserValidators;

public class UserCreateValidator:BaseUserValidator<CreateUserDTO>
{
    public UserCreateValidator() {
        RuleFor(x=>x.Name).NotEmpty().WithMessage("Please enter your name");
        RuleFor(x=>x.Password).NotEmpty().Length(7,25).WithMessage("Password should be more than 7 and less than 25 symbols");
    }
}
