using Microsoft.UI.Xaml.Controls;
using MySql.Data.MySqlClient;
using System;
using System.Globalization;

namespace Zoo_forvaltningssystem.Src.Util
{
    public sealed class AnimalItem
    {
        public int Id { get; init; }
        public string Label { get; init; } = string.Empty;

        public override string ToString() => Label;
    }

    public sealed record AnimalDetails(
        int Id,
        string Type,
        string Name,
        bool IsMale,
        string Sound);

    public class MenuItems
    {
        public static string[] animalTypes = ["Løve", "Elefant", "Zebra", "Delfin"];

        static TextInfo animalTypeTextInfo = new CultureInfo("en-US", false).TextInfo;

        private static string FormatAnimalLabel(string type, string name)
        {
            string formattedType = animalTypeTextInfo.ToTitleCase(type.ToLower());
            string suffix = type.EndsWith("e", StringComparison.OrdinalIgnoreCase) ? "n '" : "en '";
            return $"{formattedType}{suffix}{name}'";
        }

        public static void InitializeAnimals(MySqlConnection database, ComboBox selectAnimalBox)
        {
            selectAnimalBox.Items.Clear();

            string query = "SELECT id, type, name FROM zoo ORDER BY id";
            using var command = new MySqlCommand(query, database);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32("id");
                string type = reader.GetString("type");
                string name = reader.GetString("name");

                selectAnimalBox.Items.Add(new AnimalItem
                {
                    Id = id,
                    Label = FormatAnimalLabel(type, name)
                });
            }
        }

        public static AnimalDetails? GetAnimal(MySqlConnection database, ComboBox combo)
        {
            if (combo.SelectedItem is not AnimalItem selectedAnimal)
            {
                return null;
            }

            const string query = "SELECT type, name, isMale, sound FROM zoo WHERE id = @Id";
            using var command = new MySqlCommand(query, database);
            command.Parameters.AddWithValue("@Id", selectedAnimal.Id);

            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new AnimalDetails(
                selectedAnimal.Id,
                reader.GetString("type"),
                reader.GetString("name"),
                reader.GetBoolean("isMale"),
                reader.GetString("sound"));
        }

        public static void AddAnimal(
            MySqlConnection database,
            ComboBox combo,
            string animalType,
            string animalName,
            bool isMale,
            string animalSound)
        {
            string query = @"
                INSERT INTO zoo (type, name, isMale, sound)
                VALUES (@Type, @Name, @IsMale, @Sound);
                SELECT LAST_INSERT_ID();";

            using var command = new MySqlCommand(query, database);
            command.Parameters.AddWithValue("@Type", animalType);
            command.Parameters.AddWithValue("@Name", animalName);
            command.Parameters.AddWithValue("@IsMale", isMale);
            command.Parameters.AddWithValue("@Sound", animalSound);

            try
            {
                long insertedId = Convert.ToInt64(command.ExecuteScalar());

                combo.Items.Add(new AnimalItem
                {
                    Id = (int)insertedId,
                    Label = FormatAnimalLabel(animalType, animalName)
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
            }
        }

        public static void DeleteAnimal(MySqlConnection database, ComboBox combo)
        {
            if (combo.SelectedItem is not AnimalItem selectedAnimal)
            {
                return;
            }

            string query = "DELETE FROM zoo WHERE id = @Id";
            using var command = new MySqlCommand(query, database);
            command.Parameters.AddWithValue("@Id", selectedAnimal.Id);

            try
            {
                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    combo.Items.Remove(selectedAnimal);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
            }
        }
    }
}