using SQLite;
using System;

namespace HikeApplication
{
    public class Hike
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Name { get; set; }

        [NotNull]
        public string Location { get; set; }

        [NotNull]
        public DateTime Date { get; set; }

        [NotNull]
        public string Parking { get; set; }

        [NotNull]
        public double Length { get; set; }

        [NotNull]
        public string Difficulty { get; set; }

        // Optional field
        public string Description { get; set; }

        // Creative field 1: Weather Conditions
        public string Weather { get; set; }

        // Creative field 2: Number of Hikers
        public int? Hikers { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}