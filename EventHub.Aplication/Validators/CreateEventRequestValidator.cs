using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation;
using EventHub.Application.DTOs;

namespace EventHub.Application.Validators
{
    public class CreateEventRequestValidator : AbstractValidator<CreateEventRequest>
    {
        public CreateEventRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Името на събитието е задължително.");
            RuleFor(x => x.Seats).GreaterThan(0).WithMessage("Местата трябва да са поне 1.");
            RuleFor(x => x.Date).GreaterThan(DateTime.Now).WithMessage("Датата трябва да е в бъдещето.");
        }
    }
}
