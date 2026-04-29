using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.RegularExpressions;
using System.Text;

namespace BookHotelApi.Utils
{

    using System.Text.Json;
    using System.Text.Json.Serialization;

    public class CleanStringJsonConverter : JsonConverter<string>
    {
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var value = reader.GetString();
            return StringCleaner.Clean(value);
        }

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value);
        }
    }
    
    public static partial class StringCleaner
{
    [GeneratedRegex(@"\p{Cc}")]
    private static partial Regex ControlCharsRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex MultipleSpacesRegex();

        public static string? Clean(string? value)
        {
            if (value == null) return null;

            value = value.Trim();
            value = value.Normalize(NormalizationForm.FormKC);
            value = ControlCharsRegex().Replace(value, "");
            value = MultipleSpacesRegex().Replace(value, " ");

            return value;
        }
    }

}