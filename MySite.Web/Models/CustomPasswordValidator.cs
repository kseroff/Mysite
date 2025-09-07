using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MySite.Core.Models.Database;
using Microsoft.AspNetCore.Identity;

namespace MySite.Web.Models
{
    public class CustomPasswordValidator : ICustomPasswordValidator<Users>
    {
        private readonly int _requiredLength;
        private readonly bool _requireNonAlphanumeric;
        private readonly bool _requireLowercase;
        private readonly bool _requireUppercase;
        private readonly bool _requireDigit;

        public CustomPasswordValidator(int requiredLength, bool requireNonAlphanumeric, bool requireLowercase, bool requireUppercase, bool requireDigit)
        {
            _requiredLength = requiredLength;
            _requireNonAlphanumeric = requireNonAlphanumeric;
            _requireLowercase = requireLowercase;
            _requireUppercase = requireUppercase;
            _requireDigit = requireDigit;
        }

        public Task<IdentityResult> ValidateAsync(UserManager<Users> manager, Users user, string password)
        {
            List<IdentityError> errors = new List<IdentityError>();

            if (String.IsNullOrEmpty(password) || password.Length < _requiredLength)
            {
                errors.Add(new IdentityError
                {
                    Description = $"Минимальная длина пароля равна {_requiredLength}"
                });
            }

            if (_requireNonAlphanumeric && !Regex.IsMatch(password, @"\W"))
            {
                errors.Add(new IdentityError
                {
                    Description = "Пароль должен содержать специальные символы"
                });
            }

            if (_requireLowercase && !Regex.IsMatch(password, "[a-z]"))
            {
                errors.Add(new IdentityError
                {
                    Description = "Пароль должен содержать символы в нижнем регистре"
                });
            }

            if (_requireUppercase && !Regex.IsMatch(password, "[A-Z]"))
            {
                errors.Add(new IdentityError
                {
                    Description = "Пароль должен содержать символы в верхнем регистре"
                });
            }

            if (_requireDigit && !Regex.IsMatch(password, "[0-9]"))
            {
                errors.Add(new IdentityError
                {
                    Description = "Пароль должен содержать цифры"
                });
            }

            return Task.FromResult(errors.Count == 0 ?
                IdentityResult.Success : IdentityResult.Failed(errors.ToArray()));
        }
    }
}
