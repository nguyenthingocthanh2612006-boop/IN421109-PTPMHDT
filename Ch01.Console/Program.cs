using EduHub.Ch01.Domain;

const string Separator = "------------------------------------------------------------";
const int EventCapacity = 50;
static void Step(int number, string titlr) => Console.WriteLine($"\n{Separator}\nStep {number}: {titlr}\n{Separator}");

Step(1, "Tao CLB");
var club = Club.Create("Tech Club", "Cau lac bo cong nghe: workshop, hackathon, chia se kien thuc.");
Console.WriteLine($"CLB: {club.Name} - {club.Description}");

Step(2, "Them thanh vien");
var members = new[]
{
    Member.Create("Nguyen Van A", "an.nv@student.dthu.edu.vn", "DH24001"),
    Member.Create("Nguyen Thi Binh", "binh.nv@student.dthu.edu.vn", "DH24002"),
    Member.Create("Le Hoang Cuong", "cuong.nv@student.dthu.edu.vn", "DH24003")
};
foreach (var member in members)
{
    club.AddMember(member);
    Console.WriteLine($"+ {member} < {member.Email} >");
}
Console.WriteLine($"Tong so member trong CLB: {club.MemberCount()}");

Step(3, "Tao Event");
var workshop = Event.Create(club.Id, "Workshop AI", DateTime.Today.AddDays(7).AddHours(14), EventCapacity);
Console.WriteLine($"Su kien da duoc tao: { workshop.Title} - { workshop.Date:dd/MM/yyyy HH:mm} — suc chua {workshop.Capacity}");

Step(4, "Dang ky tham du");
var registrations = new List<Registration>();
foreach (var member in members.Take(2))
{
    if (!workshop.HasCapacity(registrations.Count))
    {
        Console.WriteLine($"! Het cho, khong nhan {member}");
        continue;
    }
    var registration = Registration.Create(member.Id, workshop.Id);
    registrations.Add(registration);
    Console.WriteLine($"+ {member} da dang ky tham du su kien: {registration.Status}");
}

Step(5, "Xac nhan dang ky");
foreach (var registration in registrations)
{
    registration.Confirm();
    Console.WriteLine($"Phieu {registration.Id.ToString()[..8]} → {registration.Status}");
}

Step(6, "Check-in tham du");
var checkIns = new List<CheckIn> { CheckIn.Create(registrations[0], CheckInMethod.QrCode) };
Console.WriteLine(checkIns[0].Summary());

Step(7, "Bao cao tham du");
Console.WriteLine($"So dang ky: {registrations.Count}/{workshop.Capacity}");
Console.WriteLine($"So check-in: {checkIns.Count}");
var memberById = members.ToDictionary(m => m.Id);
foreach (var registration in registrations)
{
    var attended = checkIns.Any(c => c.RegistrationId == registration.Id);
    Console.WriteLine($"- {memberById[registration.MemberId].Name}: {(attended ? "da check-in" : "chưa check-in")}");
}

Step(8, "Kiem tra quy tac nghiep vu");
registrations[1].Cancel();
try { registrations[1].Confirm(); }
catch (InvalidOperationException ex) { Console.WriteLine($"Dung nhu mong doi: {ex.Message}"); }

