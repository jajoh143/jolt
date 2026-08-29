using Jolt.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Jolt.Api.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(JoltDbContext db)
    {
        await SeedMuscleGroupsAsync(db);
        await SeedExercisesAsync(db);
    }

    private static async Task SeedMuscleGroupsAsync(JoltDbContext db)
    {
        if (await db.MuscleGroups.AnyAsync())
            return;

        var muscleGroups = new[]
        {
            new MuscleGroup { Name = "Chest" },
            new MuscleGroup { Name = "Back" },
            new MuscleGroup { Name = "Lats" },
            new MuscleGroup { Name = "Traps" },

            new MuscleGroup { Name = "Front Delts" },
            new MuscleGroup { Name = "Side Delts" },
            new MuscleGroup { Name = "Rear Delts" },

            new MuscleGroup { Name = "Biceps" },
            new MuscleGroup { Name = "Triceps" },
            new MuscleGroup { Name = "Forearms" },

            new MuscleGroup { Name = "Quadriceps" },
            new MuscleGroup { Name = "Hamstrings" },
            new MuscleGroup { Name = "Glutes" },
            new MuscleGroup { Name = "Calves" },
            new MuscleGroup { Name = "Adductors" },
            new MuscleGroup { Name = "Abductors" },

            new MuscleGroup { Name = "Abs" },
            new MuscleGroup { Name = "Obliques" },
            new MuscleGroup { Name = "Lower Back" }
        };

        db.MuscleGroups.AddRange(muscleGroups);

        await db.SaveChangesAsync();
    }

    private static async Task SeedExercisesAsync(JoltDbContext db)
    {
        if (await db.Exercises.AnyAsync())
            return;

        var muscles = await db.MuscleGroups
            .ToDictionaryAsync(x => x.Name);

        var exercises = new[]
        {
            CreateExercise(
                "Barbell Bench Press",
                ExerciseCategory.Strength,
                EquipmentType.Barbell,
                muscles,
                primary: ["Chest"],
                secondary: ["Triceps", "Front Delts"]),

            CreateExercise(
                "Incline Dumbbell Press",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Dumbbell,
                muscles,
                primary: ["Chest"],
                secondary: ["Front Delts", "Triceps"]),

            CreateExercise(
                "Cable Chest Fly",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Cable,
                muscles,
                primary: ["Chest"]),

            CreateExercise(
                "Overhead Press",
                ExerciseCategory.Strength,
                EquipmentType.Barbell,
                muscles,
                primary: ["Front Delts"],
                secondary: ["Side Delts", "Triceps"]),

            CreateExercise(
                "Dumbbell Lateral Raise",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Dumbbell,
                muscles,
                primary: ["Side Delts"]),

            CreateExercise(
                "Cable Lateral Raise",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Cable,
                muscles,
                primary: ["Side Delts"]),

            CreateExercise(
                "Rear Delt Fly",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Machine,
                muscles,
                primary: ["Rear Delts"],
                secondary: ["Traps"]),

            CreateExercise(
                "Pull-Up",
                ExerciseCategory.Strength,
                EquipmentType.Bodyweight,
                muscles,
                primary: ["Lats"],
                secondary: ["Back", "Biceps"]),

            CreateExercise(
                "Lat Pulldown",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Cable,
                muscles,
                primary: ["Lats"],
                secondary: ["Biceps"]),

            CreateExercise(
                "Barbell Row",
                ExerciseCategory.Strength,
                EquipmentType.Barbell,
                muscles,
                primary: ["Back"],
                secondary: ["Lats", "Biceps", "Rear Delts"]),

            CreateExercise(
                "Seated Cable Row",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Cable,
                muscles,
                primary: ["Back"],
                secondary: ["Lats", "Biceps", "Rear Delts"]),

            CreateExercise(
                "Face Pull",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Cable,
                muscles,
                primary: ["Rear Delts"],
                secondary: ["Traps"]),

            CreateExercise(
                "Barbell Curl",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Barbell,
                muscles,
                primary: ["Biceps"],
                secondary: ["Forearms"]),

            CreateExercise(
                "Dumbbell Hammer Curl",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Dumbbell,
                muscles,
                primary: ["Biceps"],
                secondary: ["Forearms"]),

            CreateExercise(
                "Cable Triceps Pushdown",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Cable,
                muscles,
                primary: ["Triceps"]),

            CreateExercise(
                "Overhead Triceps Extension",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Cable,
                muscles,
                primary: ["Triceps"]),

            CreateExercise(
                "Barbell Back Squat",
                ExerciseCategory.Strength,
                EquipmentType.Barbell,
                muscles,
                primary: ["Quadriceps", "Glutes"],
                secondary: ["Hamstrings", "Lower Back"]),

            CreateExercise(
                "Leg Press",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Machine,
                muscles,
                primary: ["Quadriceps", "Glutes"],
                secondary: ["Hamstrings"]),

            CreateExercise(
                "Romanian Deadlift",
                ExerciseCategory.Strength,
                EquipmentType.Barbell,
                muscles,
                primary: ["Hamstrings", "Glutes"],
                secondary: ["Lower Back"]),

            CreateExercise(
                "Leg Extension",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Machine,
                muscles,
                primary: ["Quadriceps"]),

            CreateExercise(
                "Seated Leg Curl",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Machine,
                muscles,
                primary: ["Hamstrings"]),

            CreateExercise(
                "Hip Thrust",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Barbell,
                muscles,
                primary: ["Glutes"],
                secondary: ["Hamstrings"]),

            CreateExercise(
                "Standing Calf Raise",
                ExerciseCategory.Hypertrophy,
                EquipmentType.Machine,
                muscles,
                primary: ["Calves"]),

            CreateExercise(
                "Cable Crunch",
                ExerciseCategory.Core,
                EquipmentType.Cable,
                muscles,
                primary: ["Abs"]),

            CreateExercise(
                "Hanging Leg Raise",
                ExerciseCategory.Core,
                EquipmentType.Bodyweight,
                muscles,
                primary: ["Abs"]),

            CreateExercise(
                "Cable Woodchop",
                ExerciseCategory.Core,
                EquipmentType.Cable,
                muscles,
                primary: ["Obliques"],
                secondary: ["Abs"])
        };

        db.Exercises.AddRange(exercises);

        await db.SaveChangesAsync();
    }

    private static Exercise CreateExercise(
        string name,
        ExerciseCategory category,
        EquipmentType equipment,
        IReadOnlyDictionary<string, MuscleGroup> muscles,
        string[] primary,
        string[]? secondary = null)
    {
        var exercise = new Exercise
        {
            Name = name,
            Category = category,
            Equipment = equipment
        };

        foreach (var muscle in primary)
        {
            exercise.MuscleGroups.Add(new ExerciseMuscleGroup
            {
                MuscleGroup = muscles[muscle],
                Role = MuscleGroupRole.Primary
            });
        }

        foreach (var muscle in secondary ?? [])
        {
            exercise.MuscleGroups.Add(new ExerciseMuscleGroup
            {
                MuscleGroup = muscles[muscle],
                Role = MuscleGroupRole.Secondary
            });
        }

        return exercise;
    }
}