using System.ComponentModel.DataAnnotations;
using Shouldly;
using UserManagement.Web.Models;

namespace UserManagement.UnitTests.Models;

public class LoginViewModelTests
{
    [Theory]
    [InlineData("", "Passw0rd!", false)]
    [InlineData("not-an-email", "Passw0rd!", false)]
    [InlineData("admin@ums.local", "", false)]
    [InlineData("admin@ums.local", "Passw0rd!", true)]
    public void Validate_ReturnsExpectedResult(
        string email,
        string password,
        bool expectedIsValid)
    {
        var model = new LoginViewModel { Email = email, Password = password };
        var results = new List<ValidationResult>();

        bool isValid = Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            results,
            validateAllProperties: true);

        isValid.ShouldBe(expectedIsValid);
    }
}
