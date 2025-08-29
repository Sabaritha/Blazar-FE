using EventEase.Models;

public class EventService
{
    private List<Event> events = new()
    {
        new Event { Id = 1, Name = "Corporate Gala", Date = new DateTime(2025, 9, 15), Location = "Stockholm" },
        new Event { Id = 2, Name = "Tech Conference", Date = new DateTime(2025, 10, 3), Location = "Uppsala" },
        new Event { Id = 3, Name = "Holiday Mixer", Date = new DateTime(2025, 12, 20), Location = "Gothenburg" }
    };

    public Event GetEventById(int id) => events.FirstOrDefault(e => e.Id == id);

    public List<Event> GetAllEvents() => events;

    public async IAsyncEnumerable<Event> StreamEventsAsync()
    {
        foreach (var ev in events)
        {
            await Task.Delay(500); // Simulate delay
            yield return ev;
        }
    }
}
