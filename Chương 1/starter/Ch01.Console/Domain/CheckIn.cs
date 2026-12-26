namespace EduHub.Ch01.Domain;

public static class CheckInMethod
{
    public const string Manual = "Manual";
    public const string QrCode = "QrCode";
}
public class CheckIn
{
    public Guid Id { get; private set; }
    public Guid RegistrationId { get; private set; }
    public DateTime CheckedInAt { get; private set; }
    public string Method { get; private set; }
    private CheckIn(Guid registrationId, string method)
    {
        Id = Guid.NewGuid();
        RegistrationId = registrationId;
        CheckedInAt = DateTime.Now;
        Method = method;
    }
    public static CheckIn Create(Registration registration, string method = CheckInMethod.Manual)
    {
        ArgumentNullException.ThrowIfNull(registration);
        if (registration.Status != RegistrationStatus.Confirmed)
            throw new InvalidOperationException("Chi phieu da duoc xac nhan moi duoc check-in.");
        if (method is not (CheckInMethod.Manual or CheckInMethod.QrCode))
            throw new ArgumentException($"Hinh thuc khong hop le: {method}.", nameof(method));

        return new CheckIn(registration.Id, method);
    }
    public string Summary() => $"Check-in {CheckedInAt:HH:mm:ss} qua {Method} (Phieu {RegistrationId.ToString()[..8]})";
}
