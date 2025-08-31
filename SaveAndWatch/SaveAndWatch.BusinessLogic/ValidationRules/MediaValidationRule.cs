using FluentValidation;
using SaveAndWatch.Entity.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.BusinessLogic.ValidationRules
{
    public class MediaValidationRule : AbstractValidator<Media>
    {
        public MediaValidationRule()
        {
            //RuleFor(x => x.Path).NotNull().WithMessage("Dosya Yolu Boş Olamaz!");

            RuleFor(x => x.Size).GreaterThan(0).WithMessage("Dosya Boyutu 0'dan Büyük Olmalıdır!");

        }
    }
}
