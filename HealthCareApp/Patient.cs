namespace HealthSystemApp
{
    public class Patient
    {
        public int Id { get; }
        public string Name { get; }
        public int Age { get; }
        public string Gender { get; }

        public Patient(int id, string name, int age, string gender)
        {
            Id = id;
            Name = name ?? throw new System.ArgumentNullException(nameof(name));
            Age = age;
            Gender = gender ?? throw new System.ArgumentNullException(nameof(gender));
        }

        public override string ToString()
            => $"Patient(Id={Id}, Name={Name}, Age={Age}, Gender={Gender})";
    }
}
