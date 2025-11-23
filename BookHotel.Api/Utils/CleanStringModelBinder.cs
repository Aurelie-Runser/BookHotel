using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.RegularExpressions;
using System.Text;

namespace BookHotelApi.Utils
{

    public class CleanStringModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext context)
        {
            var valueProviderResult = context.ValueProvider.GetValue(context.ModelName);

            if (valueProviderResult == ValueProviderResult.None)
                return Task.CompletedTask;

            string? value = valueProviderResult.FirstValue;

            if (value == null)
            {
                context.Result = ModelBindingResult.Success(null);
                return Task.CompletedTask;
            }

            // 1. Trim
            value = value.Trim();

            // 2. Normalisation Unicode
            value = value.Normalize(NormalizationForm.FormKC);

            // 3. Espaces multiples → 1 espace
            value = Regex.Replace(value, @"\s+", " ");

            // 4. Supprimer les caractères de contrôle
            value = Regex.Replace(value, @"[\u0000-\u001F\u007F]", "");

            context.Result = ModelBindingResult.Success(value);
            return Task.CompletedTask;
        }
    }

}