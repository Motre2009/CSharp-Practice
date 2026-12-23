namespace PracticeExercise;


[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]

abstract class ValidationAttribute : Attribute
{
    public string Error { get; set; }

    public ValidationAttribute(string error)
    {
        Error = error;
    }

    public abstract bool IsValid(object value);
}
