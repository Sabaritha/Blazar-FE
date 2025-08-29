using EventEase.Models;

public class AttendanceService
{
    private readonly Dictionary<int, List<RegistrationModel>> attendance = new();

    public void RegisterAttendee(int eventId, RegistrationModel registration)
    {
        if (!attendance.ContainsKey(eventId))
        {
            attendance[eventId] = new List<RegistrationModel>();
        }

        attendance[eventId].Add(registration);
    }

    public Dictionary<int, List<RegistrationModel>> GetAllGroupedAttendance()
    {
        return attendance; // assuming this is your internal Dictionary<int, List<RegistrationModel>>
    }

}
