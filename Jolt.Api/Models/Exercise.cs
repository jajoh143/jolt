namespace Jolt.Api.Models;

public class Exercise
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ExerciseCategory Category { get; set; }
    public EquipmentType Equipment { get; set; }
    public ICollection<ExerciseMuscleGroup> MuscleGroups { get; set; } = new List<ExerciseMuscleGroup>();
}
