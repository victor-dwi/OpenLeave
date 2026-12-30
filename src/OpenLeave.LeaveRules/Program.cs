// Program.cs - OpenLeave.LeaveRules console prototype
var request = new LeaveRequest("Sari", new DateOnly(2026, 12, 22), new DateOnly(2026, 12, 24));

Console.WriteLine($"{request.Employee} asks for {request.Days} day(s) off.");

// A record: data + a tiny rule. DateOnly is used because leave has no time-of-day.
public record LeaveRequest(string Employee, DateOnly Start, DateOnly End)
{
    // +1 because both the start day and the end day are counted.
    public int Days => End.DayNumber - Start.DayNumber + 1;
}