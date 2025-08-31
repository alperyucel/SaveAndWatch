using FluentValidation;
using SaveAndWatch.Entity.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.BusinessLogic.ValidationRules
{
    public class MovieValidationRule : AbstractValidator<Movie>
    {
        public MovieValidationRule()
        {
            RuleFor(x => x.MovieName).NotNull().WithMessage("Ürün Adı Boş Olamaz!");

            RuleFor(x => x.MovieDescription).Length(3, 150).WithMessage("Ürün Açıklaması 3 - 150 Karakter Aralığında Olmalıdır!");
         
        }
    }
}
