namespace ExtentionExample;

static class StringExtention
{
    public static string GetSuperStudent(this string input, string postfix)
    {
        return $"Super {input}, {postfix}";
    }
}
