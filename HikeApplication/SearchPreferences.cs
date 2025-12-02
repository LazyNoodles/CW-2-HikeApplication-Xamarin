using System;

namespace HikeApplication
{
    public class SearchPreferences
    {
        public string SearchText { get; set; }
        public string Difficulty { get; set; }
        public string Weather { get; set; }
        public string Parking { get; set; }
        public double? MinLength { get; set; }
        public double? MaxLength { get; set; }
        public int? MinHikers { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}