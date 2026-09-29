using System;
using System.Collections.Generic;
using System.Linq;

namespace MunicipalServicesApp
{
    public class EventRegistry
    {
        // 1. Dictionary Requirement: Chronological sorting using SortedDictionary
        public SortedDictionary<DateTime, List<LocalEvent>> EventCalendar { get; private set; }

        // 2. Set Requirement: Manage unique lookup categories flawlessly
        public HashSet<string> UniqueCategories { get; private set; }

        // 3. Queue Requirement: Manage flash notices or active announcement logs
        public Queue<LocalEvent> AnnouncementQueue { get; private set; }

        // 4. Recommendation Engine: Track user search frequency
        private Dictionary<string, int> UserSearchPreferences;

        public EventRegistry()
        {
            EventCalendar = new SortedDictionary<DateTime, List<LocalEvent>>();
            UniqueCategories = new HashSet<string>();
            AnnouncementQueue = new Queue<LocalEvent>();
            UserSearchPreferences = new Dictionary<string, int>();

            SeedSampleData();
        }

        // Add a new event to the municipal ecosystem
        public void AddEvent(LocalEvent newEvent)
        {
            // Insert into SortedDictionary
            if (!EventCalendar.ContainsKey(newEvent.EventDate))
            {
                EventCalendar[newEvent.EventDate] = new List<LocalEvent>();
            }
            EventCalendar[newEvent.EventDate].Add(newEvent);

            // Insert into Category Set
            UniqueCategories.Add(newEvent.Category);
        }

        // Push urgent alerts onto our FIFO Queue pipeline
        public void PushUrgentAnnouncement(LocalEvent emergencyNotice)
        {
            AnnouncementQueue.Enqueue(emergencyNotice);
            // Cap queue at 5 active alert elements to prevent buffer overflow
            if (AnnouncementQueue.Count > 5)
            {
                AnnouncementQueue.Dequeue();
            }
        }

        // Search engine that updates user behavioral patterns for recommendations
        public List<LocalEvent> SearchEvents(string? category, DateTime? filterDate)
        {
            // Smart tracking: Record user interest if searching a category
            if (!string.IsNullOrEmpty(category))
            {
                if (!UserSearchPreferences.ContainsKey(category))
                    UserSearchPreferences[category] = 0;

                UserSearchPreferences[category]++; // Increment search weight
            }

            var results = new List<LocalEvent>();

            foreach (var pair in EventCalendar)
            {
                // Check if specific date matches when selected
                if (filterDate.HasValue && pair.Key != filterDate.Value.Date)
                    continue;

                foreach (var ev in pair.Value)
                {
                    if (string.IsNullOrEmpty(category) || ev.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                    {
                        results.Add(ev);
                    }
                }
            }
            return results;
        }

        //Finds events matching user's favorite search categories
        public List<LocalEvent> GetSmartRecommendations()
        {
            if (UserSearchPreferences.Count == 0)
            {
                // Fallback: Return next 3 upcoming events if no search profile exists yet
                return EventCalendar.Values.SelectMany(x => x).Take(3).ToList();
            }

            // Find user's top-preferred category by search history weight
            string topCategory = UserSearchPreferences.OrderByDescending(x => x.Value).First().Key;

            // Extract all upcoming events matching that top category profile
            List<LocalEvent> recommended = new List<LocalEvent>();
            foreach (var list in EventCalendar.Values)
            {
                foreach (var ev in list)
                {
                    if (ev.Category.Equals(topCategory, StringComparison.OrdinalIgnoreCase))
                    {
                        recommended.Add(ev);
                    }
                }
            }

            return recommended.Take(4).ToList(); // Cap recommendations to a clean view size
        }

        // Seed initial data tailored for a realistic South African Municipal context
        private void SeedSampleData()
        {
            AddEvent(new LocalEvent("EV001", "Planned Load Shedding Status", "Stage 2 outage updates for Suburb Zone A.", "Electricity", DateTime.Today.AddDays(1), "Johannesburg Central"));
            AddEvent(new LocalEvent("EV002", "Water Infrastructure Maintenance", "Water pipe replacements scheduled for 8 hours.", "Sanitation", DateTime.Today.AddDays(2), "Sandton Sector 3"));
            AddEvent(new LocalEvent("EV003", "Community Clean-up Initiative", "Voluntary trash collection and recycling drive.", "Community", DateTime.Today.AddDays(4), "Soweto West"));
            AddEvent(new LocalEvent("EV004", "Public Health Vaccination Drive", "Free clinic setup for winter flu and health checks.", "Health", DateTime.Today.AddDays(1), "Randburg Clinic"));
            AddEvent(new LocalEvent("EV005", "Emergency Grid Repair", "Substation maintenance expected to finish tonight.", "Electricity", DateTime.Today, "Midrand East"));

            // Populate initial sample alerts into the active queue
            PushUrgentAnnouncement(new LocalEvent("A01", "Water Outage Warning", "Burst main pipe on 5th Street.", "Sanitation", DateTime.Today, "Zone 1"));
            PushUrgentAnnouncement(new LocalEvent("A02", "Traffic Divert", "Traffic signals offline due to cable theft.", "Electricity", DateTime.Today, "Main Road"));
        }
    }
}
