namespace PracticeExercise;

class StringLengthAttribute : ValidationAttribute
{
    public int MinLength { get; set; }
    public int MaxLength { get; set; }

    public StringLengthAttribute(int minLength, int maxLength, string error)
        : base(error)
    {
        MinLength = minLength;
        MaxLength = maxLength;
    }

    public override bool IsValid(object value)
    {
        if (value is string str)
        {
            return str.Length >= MinLength && str.Length <= MaxLength;
        }
        return false;
    }
}
