using System;

namespace MunicipalServicesApp
{
    public class LocalEvent
    {
        public string EventId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public DateTime EventDate { get; set; }
        public string Location { get; set; }

        public LocalEvent(string id, string title, string description, string category, DateTime date, string location)
        {
            EventId = id;
            Title = title;
            Description = description;
            Category = category;
            EventDate = date.Date; // Store pure date for easier dictionary mapping
            Location = location;
        }
    }
}

