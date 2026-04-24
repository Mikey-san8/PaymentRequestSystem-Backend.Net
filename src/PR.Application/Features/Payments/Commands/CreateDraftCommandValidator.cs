using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace PR.Application.Features.Payments.Commands
{
    public class CreateDraftCommandValidator : AbstractValidator<CreateDraftCommand>
    {
        public CreateDraftCommandValidator()
        {
            RuleFor(x => x.RequesterUserId).NotEmpty().MaximumLength(50);
            RuleFor(x => x.VendorId).NotEmpty();
        }
    }
}
