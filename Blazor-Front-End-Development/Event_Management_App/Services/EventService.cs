using System.Collections.Generic;
using System.Linq;

public class EventService
{
    private List<EventModel> _events = new()
    {
        new EventModel { Id = 1, EventTitle = "Blazor Conf", Date = DateTime.Today.AddDays(10), Location = "Online", Description = "A conference about Blazor.", Capacity = 100 },
        new EventModel { Id = 2, EventTitle = "DotNet Meetup", Date = DateTime.Today.AddDays(20), Location = "NYC", Description = "Meetup for .NET developers.", Capacity = 50 }
    };

    private Dictionary<int, List<RegistrationModel>> _registrations = new();

    public IEnumerable<EventModel> GetEvents() => _events;

    public EventModel GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);

    public void Register(int eventId, RegistrationModel registration)
    {
        if (!_registrations.ContainsKey(eventId))
            _registrations[eventId] = new List<RegistrationModel>();
        _registrations[eventId].Add(registration);
    }

    public IEnumerable<RegistrationModel> GetRegistrations(int eventId) =>
        _registrations.TryGetValue(eventId, out var regs) ? regs : Enumerable.Empty<RegistrationModel>();
}