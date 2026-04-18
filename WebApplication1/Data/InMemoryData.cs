using WebApplication1.Models;

namespace WebApplication1.Data;

public static class InMemoryData
{
    public static List<Room> Rooms { get; } = new();
    public static List<Reservation> Reservations { get; } = new();
    public static int NextRoomId { get; set; } = 1;
    public static int NextReservationId { get; set; } = 1;

    public static void Data()
    {
        if (Rooms.Count == 0)
        {
            Rooms.Add(new Room
            {
                Id = NextRoomId++,
                Name = "Main Hall",
                BuildingCode = "A",
                Floor = 1,
                Capacity = 100,
                HasProjector = true,
                IsActive = true
            });
            Rooms.Add(new Room
            {
                Id = NextRoomId++,
                Name = "Lab 101",
                BuildingCode = "A",
                Floor = 1,
                Capacity = 30,
                HasProjector = true,
                IsActive = true
            });
            Rooms.Add(new Room
            {
                Id = NextRoomId++,
                Name = "Conference Room B2",
                BuildingCode = "B",
                Floor = 2,
                Capacity = 20,
                HasProjector = false,
                IsActive = true
            });
            Rooms.Add(new Room
            {
                Id = NextRoomId++,
                Name = "Seminar Room 3",
                BuildingCode = "B",
                Floor = 3,
                Capacity = 50,
                HasProjector = true,
                IsActive = false
            });
            Rooms.Add(new Room
            {
                Id = NextRoomId++,
                Name = "Workshop C1",
                BuildingCode = "C",
                Floor = 1,
                Capacity = 15,
                HasProjector = false,
                IsActive = true
            });
        }

        if (Reservations.Count == 0)
        {
            Reservations.Add(new Reservation
            {
                Id = NextReservationId++,
                RoomId = 1,
                OrganizerName = "Jan Nowak",
                Topic = "Project Kickoff",
                Date = new DateOnly(2026, 5, 10),
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(11, 0),
                Status = "confirmed"
            });
            Reservations.Add(new Reservation
            {
                Id = NextReservationId++,
                RoomId = 2,
                OrganizerName = "Anna Kowalska",
                Topic = "REST API Basics",
                Date = new DateOnly(2026, 5, 10),
                StartTime = new TimeOnly(10, 0),
                EndTime = new TimeOnly(12, 30),
                Status = "confirmed"
            });
            Reservations.Add(new Reservation
            {
                Id = NextReservationId++,
                RoomId = 1,
                OrganizerName = "Piotr Wiśniewski",
                Topic = "Sprint Planning",
                Date = new DateOnly(2026, 5, 11),
                StartTime = new TimeOnly(14, 0),
                EndTime = new TimeOnly(15, 30),
                Status = "planned"
            });
            Reservations.Add(new Reservation
            {
                Id = NextReservationId++,
                RoomId = 3,
                OrganizerName = "Maria Zielińska",
                Topic = "Design Review",
                Date = new DateOnly(2026, 5, 12),
                StartTime = new TimeOnly(13, 0),
                EndTime = new TimeOnly(14, 0),
                Status = "confirmed"
            });
            Reservations.Add(new Reservation
            {
                Id = NextReservationId++,
                RoomId = 5,
                OrganizerName = "Tomasz Kowalski",
                Topic = "Team Retrospective",
                Date = new DateOnly(2026, 5, 12),
                StartTime = new TimeOnly(16, 0),
                EndTime = new TimeOnly(17, 0),
                Status = "cancelled"
            });
            Reservations.Add(new Reservation
            {
                Id = NextReservationId++,
                RoomId = 2,
                OrganizerName = "Ewa Dąbrowska",
                Topic = "Workshop: Clean Code",
                Date = new DateOnly(2026, 5, 15),
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(17, 0),
                Status = "planned"
            });
        }
    }
}
