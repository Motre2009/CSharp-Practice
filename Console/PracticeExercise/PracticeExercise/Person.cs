namespace PracticeExercise;

class Person
{
    [StringLength(2, 50, "Name must be between 2 and 50 characters")]
    public string Name { get; set; }

    [Range(0, 120, "Age must be between 0 and 120")]
    public int Age { get; set; }

    [Email("Invalid email format")]
    public string Email { get; set; }

    public Person(string name, int age, string email)
    {
        Name = name;
        Age = age;
        Email = email;
    }
}
