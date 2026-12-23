namespace PracticeExercise;

class RangeAttribute : ValidationAttribute
{
    public int MinRange { get; set; }
    public int MaxRange { get; set; }

    public RangeAttribute(int minRange, int maxRange, string error)
        : base(error)
    {
        MinRange = minRange;
        MaxRange = maxRange;
    }

    public override bool IsValid(object value)
    {
        if(value is int number)
        {
            return number >= MinRange && number <= MaxRange;
        }
        return false;
    }
}
