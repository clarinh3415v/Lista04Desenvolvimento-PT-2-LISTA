namespace Lista04Desenvolvimento_PT_2.Validations
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
{
    public class CodigoProdutoValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var codigo = value as string;
            if (string.IsNullOrEmpty(codigo))
                return new ValidationResult("Código do produto é obrigatório.");

            //(3 letras maiúsculas + hífen + 4 números)
            var regex = new Regex(@"^[A-Z]{3}-\d{4}$");
            if (!regex.IsMatch(codigo))
                return new ValidationResult("Formato inválido. Use 'AAA-1234'.");

            return ValidationResult.Success;
        }
    }
}
