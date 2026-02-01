using ApiProjeKampi.WebApi.Entities;
using FluentValidation;

namespace ApiProjeKampi.WebApi.ValidationRules
{
    public class ProductValidator : AbstractValidator<Product>
    {
        public ProductValidator()
        {
            RuleFor(x => x.ProductName).NotEmpty().WithMessage("Product name cannot be empty.");
            RuleFor(x => x.ProductName).MinimumLength(2).WithMessage("En az 2 karakter girişi yapın.");
            RuleFor(x => x.ProductName).MaximumLength(50).WithMessage("Ürün adı en fazla 50 karakter olabilir.");
            RuleFor(x => x.Price).NotEmpty().WithMessage("Unit price cannot be empty.").GreaterThan(0).WithMessage("Ürün fiyatı negatif olamaz.").LessThan(1000).WithMessage("Ürün fiyatı çok fazla olamaz kontrol ediniz.");


            RuleFor(x => x.ProductDescription).NotEmpty().WithMessage("Ürün açıklaması boş olamaz.");
        }
    }
}
