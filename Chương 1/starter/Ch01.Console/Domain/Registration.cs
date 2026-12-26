namespace EduHub.Ch01.Domain;

public static class RegistrationStatus
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Cancelled = "Cancelled";
}

public class Registration
{
    public Guid Id { get; private set; }
    public Guid MemberId { get; private set; }
    public Guid EventId { get; private set; }
    public DateTime RegisteredAt { get; private set; }
    public string Status { get; private set; }
    private Registration(Guid memberId, Guid eventId)
    {
        Id = Guid.NewGuid();
        MemberId = memberId;
        EventId = eventId;
        RegisteredAt = DateTime.Now;
        Status = RegistrationStatus.Pending;
    }
    public static Registration Create(Guid memberId, Guid eventId)
    {
        if (memberId == Guid.Empty)
            throw new ArgumentException("MemberId khong hop le.", nameof(memberId));
        if (eventId == Guid.Empty)
            throw new ArgumentException("EventId khong hop le.", nameof(eventId));
        return new Registration(memberId, eventId);
    }
    public void Confirm()
    {
        if (Status != RegistrationStatus.Pending)
            throw new InvalidOperationException($"Khong the xac nhan phieu dang o trang thai {Status}.");
        Status = RegistrationStatus.Confirmed;
    }
    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled)
            throw new InvalidOperationException("Phieu da duoc huy truoc do.");
        Status = RegistrationStatus.Cancelled;
    }
}
