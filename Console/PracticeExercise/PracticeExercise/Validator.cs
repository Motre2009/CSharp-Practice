using System.Reflection;

namespace PracticeExercise;

class Validator
{
    public List<string> Validate(object obj)
    {
        List<string> errors = new List<string>();
        PropertyInfo[] properties = obj.GetType().GetProperties();

        foreach (PropertyInfo property in properties)
        {
            object[] attributes = property.GetCustomAttributes(false);
            object value = property.GetValue(obj);

            foreach (ValidationAttribute attribute in attributes)
            {
                if (!attribute.IsValid(value))
                {
                    errors.Add($"{property.Name}: {attribute.Error}");
                }
            }
        }

        return errors;
    }
}