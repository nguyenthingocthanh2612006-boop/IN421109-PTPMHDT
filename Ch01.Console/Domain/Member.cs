namespace EduHub.Ch01.Domain;

public enum MemberStatus
{
    Active,
    Inactive
}
public class Member
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string StudentCode { get; private set; }
    public DateTime JoinedAt { get; private set; }
    public MemberStatus Status { get; private set; }
    private Member(string name, string email, string studentCode)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        StudentCode = studentCode;
        Status = MemberStatus.Active;
    }
    public static Member Create(string name, string email, string studentCode)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ten thanh vien khong duoc de trong.", nameof(name));
        if (string.IsNullOrWhiteSpace(studentCode))
            throw new ArgumentException("Ma sinh vien khong duoc de trong.", nameof(studentCode));
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            throw new ArgumentException("Email khong hop le.", nameof(email));
        return new Member(name.Trim(), email.Trim(), studentCode.Trim());
    }
    public bool IsActive() => Status == MemberStatus.Active;
    public void Deactivate() => Status = MemberStatus.Inactive;
    public override string ToString() => $"{Name} ({StudentCode})";
}
