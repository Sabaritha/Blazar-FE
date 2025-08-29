using EventEase.Models;

public class SessionService
{
    // Store registered event IDs
    private readonly List<int> registeredEventIds = new();

    public IReadOnlyList<int> RegisteredEventIds => registeredEventIds.AsReadOnly();
   

    public void RegisterForEvent(Event ev)
    {
        if (!registeredEventIds.Contains(ev.Id))
        {
            Console.WriteLine($"You registered for event: {ev.Name}");
            registeredEventIds.Add(ev.Id);
        }
    }

    public bool IsRegistered(int eventId)
    {
        return registeredEventIds.Contains(eventId);
    }

}