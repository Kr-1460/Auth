using FluentValidation;
using Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.UserValidators
{
    public abstract class BaseUserValidator<T>:AbstractValidator<T>
        where T : IUserDTO
    {
        public BaseUserValidator() {
            RuleFor(x => x.Email).NotEmpty().WithMessage("Please enter the email").
                    EmailAddress().WithMessage("Email should be valid");
        }
    }
}
