using FluentValidation;
using UnAplausoParaTi.Application.Common;

namespace UnAplausoParaTi.Application.Sesion.Queries.Validator
{
    public class UserQueryValidator : AbstractValidator<UserQuery>
    {
        public UserQueryValidator()
        {
            RuleFor(x => x.Usuario).NotEmpty()
                                   .WithMessage(MensajeError.UsuarioVacio);
            RuleFor(x => x.Contraseña).NotEmpty()
                                   .WithMessage(MensajeError.ClaveVacio);

            //RuleFor(x => x)
            // .MustAsync(async (request, CancellationToken) =>
            // {
            //     return await ValidateOfficeByCurrency(request.Contraseña);
            // })
            // .WithErrorCode("99");

        }
        public async Task<bool> ValidateOfficeByCurrency(string clave)
        {
            return clave.Equals("1");
        }

    }
}
