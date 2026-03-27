using FluentValidation;
using Tareo.Aplicacion.Dto;
using System;

namespace Tareo.Transversal
{
    public class PersonaDtoValidator : AbstractValidator<PersonaDto>
    {
        public PersonaDtoValidator()
        {
            RuleFor(x => x.Dni)
                .NotEmpty().WithMessage("El DNI es requerido.")
                .Length(8, 15).WithMessage("El DNI debe tener entre 8 y 15 caracteres.");

            RuleFor(x => x.NombreCompleto)
                .NotEmpty().WithMessage("El Nombre Completo es requerido.")
                .MaximumLength(200).WithMessage("El Nombre Completo no puede exceder los 200 caracteres.");

            RuleFor(x => x.FechaNacimiento)
                .NotEmpty().WithMessage("La Fecha de Nacimiento es requerida.")
                .LessThan(DateTime.Today).WithMessage("La Fecha de Nacimiento no puede ser en el futuro.");
        }
    }
}
