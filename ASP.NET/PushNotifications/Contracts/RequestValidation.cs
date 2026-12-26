using System.ComponentModel.DataAnnotations;

namespace PushNotifications.Contracts;

public static class RequestValidation
{
    public static Dictionary<string, string[]>? Validate(object request)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(request);

        if (Validator.TryValidateObject(request, context, results, validateAllProperties: true))
        {
            return null;
        }

        return results
            .SelectMany(result =>
            {
                var members = result.MemberNames.Any() ? result.MemberNames : ["Запит"];
                return members.Select(member => new
                {
                    Member = member,
                    Message = result.ErrorMessage ?? "Некоректне значення."
                });
            })
            .GroupBy(item => item.Member)
            .ToDictionary(group => group.Key, group => group.Select(item => item.Message).Distinct().ToArray());
    }
}
