namespace EduHub.Ch01.Domain;

public class Event
{
    public Guid Id { get; private set; }
    public Guid ClubId { get; private set; }
    public string Title { get; private set; }
    public DateTime Date { get; private set; }
    public int Capacity { get; private set; }
    public bool IsOnline { get; private set; }
    private Event(Guid clubId, string title, DateTime date, int capacity, bool isOnline)
    {
        Id = Guid.NewGuid();
        ClubId = clubId;
        Title = title;
        Date = date;
        Capacity = capacity;
        IsOnline = isOnline;
    }
    public static Event Create(Guid clubId, string title, DateTime date, int capacity, bool isOnline = false)
    {
        if (clubId == Guid.Empty)
            throw new ArgumentException("Su kien phai thuoc mot CLB.", nameof(clubId));
        if (string.IsNullOrEmpty(title))
            throw new ArgumentException("Tieu de khong đuoc de trong.", nameof(title));
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Suc chua phai lon hon 0.");
        return new Event(clubId, title.Trim(), date, capacity, isOnline);
    }
    public bool HasCapacity(int registeredCount) => registeredCount < Capacity;
}
