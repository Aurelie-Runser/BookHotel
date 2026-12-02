using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Xunit;
using BookHotelApi.Utils;

namespace BookHotel.UnitTests;

public class TestModel
{
    [ImageValidator]
    public byte[]? Image { get; set; }
}

public class ImageValidatorTests
{
    [Fact]
    public void ShouldPassWithValidJpeg()
    {
        var model = new TestModel
        {
            Image = new byte[] { 0xFF, 0xD8, 0xFF, 0x00 } // JPEG minimal
        };

        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(model, context, results, true);

        Assert.True(isValid);
    }

    [Fact]
    public void ShouldFailWithInvalidFormat()
    {
        var model = new TestModel
        {
            Image = new byte[] { 0x00, 0x11, 0x22 }
        };

        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(model, context, results, true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.ErrorMessage?.Contains("Format") == true);
    }

    [Fact]
    public void ShouldFailWhenFileTooLarge()
    {
        var model = new TestModel
        {
            Image = new byte[3 * 1024 * 1024] // 3 Mo
        };

        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(model, context, results, true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.ErrorMessage?.Contains("volumineuse") == true);
    }
}