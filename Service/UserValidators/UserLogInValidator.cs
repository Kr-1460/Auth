using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using Service.DTOs;

namespace Service.UserValidators;

public class UserLogInValidator:BaseUserValidator<LogInDTO>
{
   public UserLogInValidator() {
        RuleFor(x => x.Password).NotEmpty().Length(7, 25).WithMessage("Password should be more than 7 and less than 25 symbols");
    }
}
