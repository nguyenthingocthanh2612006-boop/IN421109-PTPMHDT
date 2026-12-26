using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Tests.Domain;

public class EventTests
{
    private static Event NewEvent() =>
        new() { Id = Guid.NewGuid(), ClubId = Guid.NewGuid(), Title = "Workshop SOLID", Date = new DateTime(2026, 11, 20) };

    [Fact]
    public void Register_NewMember_ReturnsTrueAndStoresMember()
    {
        var ev = NewEvent();
        var memberId = Guid.NewGuid();
        var added = ev.Register(memberId);
        Assert.True(added);
        Assert.Contains(memberId, ev.RegisteredMemberIds);
    }

    [Fact]
    public void Register_SameMemberTwice_ReturnsFalseAndKeepsOneEntry()
    {
        var ev = NewEvent();
        var memberId = Guid.NewGuid();
        ev.Register(memberId);
        var addedAgain = ev.Register(memberId);
        Assert.False(addedAgain);
        Assert.Single(ev.RegisteredMemberIds);
    }

    [Fact]
    public void CheckIn_RegisteredMember_RecordsCheckIn()
    {
        var ev = NewEvent();
        var memberId = Guid.NewGuid();
        ev.Register(memberId);
        ev.CheckIn(memberId);
        Assert.Contains(memberId, ev.CheckedInMemberIds);
    }

    [Fact]
    public void CheckIn_UnregisteredMember_ThrowsInvalidOperationException()
    {
        var ev = NewEvent();
        var act = () => ev.CheckIn(Guid.NewGuid());
        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void AttendanceRate_WithNoRegistration_IsZero()
    {
        var ev = NewEvent();
        var rate = ev.AttendanceRate;
        Assert.Equal(0, rate);
    }

    [Fact]
    public void AttendanceRate_OneOfTwoCheckedIn_IsHalf()
    { 
        var ev = NewEvent();
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        ev.Register(a);
        ev.Register(b);
        ev.CheckIn(a); 
        var rate = ev.AttendanceRate; 
        Assert.Equal(0.5, rate);
    }
}
