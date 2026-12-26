using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace PushNotifications.Contracts;

public class RegisterUserRequest
{
    [Required(ErrorMessage = "Ім'я є обов'язковим.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Ім'я має містити від 1 до 100 символів.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email є обов'язковим.")]
    [EmailAddress(ErrorMessage = "Некоректний формат email.")]
    [StringLength(254, ErrorMessage = "Email не може перевищувати 254 символи.")]
    public string Email { get; set; } = string.Empty;
}

public class SubscribeRequest : IValidatableObject
{
    private static readonly Regex Base64UrlPattern = new("^[A-Za-z0-9_-]+={0,2}$", RegexOptions.Compiled);

    [Range(1, int.MaxValue, ErrorMessage = "UserId має бути додатним числом.")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Endpoint є обов'язковим.")]
    [StringLength(2048, ErrorMessage = "Endpoint не може перевищувати 2048 символів.")]
    public string Endpoint { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ключ p256dh є обов'язковим.")]
    [StringLength(200, ErrorMessage = "Ключ p256dh не може перевищувати 200 символів.")]
    public string P256dh { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ключ auth є обов'язковим.")]
    [StringLength(100, ErrorMessage = "Ключ auth не може перевищувати 100 символів.")]
    public string Auth { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(Endpoint) &&
            (!Uri.TryCreate(Endpoint.Trim(), UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps))
        {
            yield return new ValidationResult("Endpoint має бути абсолютною HTTPS-адресою.", [nameof(Endpoint)]);
        }

        if (!string.IsNullOrWhiteSpace(P256dh) && !Base64UrlPattern.IsMatch(P256dh.Trim()))
        {
            yield return new ValidationResult("Ключ p256dh має бути у форматі Base64Url.", [nameof(P256dh)]);
        }

        if (!string.IsNullOrWhiteSpace(Auth) && !Base64UrlPattern.IsMatch(Auth.Trim()))
        {
            yield return new ValidationResult("Ключ auth має бути у форматі Base64Url.", [nameof(Auth)]);
        }
    }
}

public class SendNotificationRequest : IValidatableObject
{
    [Required(ErrorMessage = "Заголовок є обов'язковим.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Заголовок має містити від 1 до 100 символів.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Текст сповіщення є обов'язковим.")]
    [StringLength(500, MinimumLength = 1, ErrorMessage = "Текст має містити від 1 до 500 символів.")]
    public string Body { get; set; } = string.Empty;

    [StringLength(2048, ErrorMessage = "Посилання не може перевищувати 2048 символів.")]
    public string? Url { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Url))
        {
            yield break;
        }

        var url = Url.Trim();
        if (url.StartsWith('/') && !url.StartsWith("//"))
        {
            yield break;
        }

        if (Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            yield break;
        }

        yield return new ValidationResult("Посилання має бути відносним шляхом від / або http(s)-адресою.", [nameof(Url)]);
    }
}
