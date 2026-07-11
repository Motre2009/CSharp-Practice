using System.Text.RegularExpressions;

namespace PracticeExercise;

class EmailAttribute : ValidationAttribute
{
    private const string Pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

    public EmailAttribute(string error) : base(error) { }

    public override bool IsValid(object value)
    {
        if (value == null) return false;
        return Regex.IsMatch(value.ToString(), Pattern);
    }
}