using RoomReservationsAPI.Models;

namespace RoomReservationsAPI.Data;

public static class InMemoryStore
{
    public static List<Room> Rooms { get; } = new()
    {
        new Room { Id = 1, Name = "Lab 101", BuildingCode = "A", Floor = 1, Capacity = 20, HasProjector = true,  IsActive = true  },
        new Room { Id = 2, Name = "Lab 202", BuildingCode = "A", Floor = 2, Capacity = 30, HasProjector = true,  IsActive = true  },
        new Room { Id = 3, Name = "Room 305", BuildingCode = "B", Floor = 3, Capacity = 15, HasProjector = false, IsActive = true  },
        new Room { Id = 4, Name = "Hall B1",  BuildingCode = "B", Floor = 0, Capacity = 60, HasProjector = true,  IsActive = true  },
        new Room { Id = 5, Name = "Old Lab",  BuildingCode = "C", Floor = 1, Capacity = 10, HasProjector = false, IsActive = false }
    };

    public static List<Reservation> Reservations { get; } = new()
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Kowalski",   Topic = "Intro to C#",         Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(8,  0), EndTime = new TimeOnly(10, 0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 1, OrganizerName = "Maria Nowak",    Topic = "LINQ Workshop",        Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(11, 0), EndTime = new TimeOnly(13, 0), Status = "planned"   },
        new Reservation { Id = 3, RoomId = 2, OrganizerName = "Anna Kowalska",  Topic = "REST API Design",      Date = new DateOnly(2026, 5, 11), StartTime = new TimeOnly(9,  0), EndTime = new TimeOnly(11, 0), Status = "confirmed" },
        new Reservation { Id = 4, RoomId = 3, OrganizerName = "Piotr Wiśniewski", Topic = "Git Basics",         Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(14, 0), EndTime = new TimeOnly(16, 0), Status = "planned"   },
        new Reservation { Id = 5, RoomId = 4, OrganizerName = "Katarzyna Maj",  Topic = "Docker & Kubernetes",  Date = new DateOnly(2026, 5, 13), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(12, 0), Status = "cancelled" },
        new Reservation { Id = 6, RoomId = 2, OrganizerName = "Tomasz Zając",   Topic = "Clean Code Principles",Date = new DateOnly(2026, 5, 14), StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(15, 0), Status = "planned"   },
    };

    public static int NextRoomId() => Rooms.Count > 0 ? Rooms.Max(r => r.Id) + 1 : 1;
    public static int NextReservationId() => Reservations.Count > 0 ? Reservations.Max(r => r.Id) + 1 : 1;
}