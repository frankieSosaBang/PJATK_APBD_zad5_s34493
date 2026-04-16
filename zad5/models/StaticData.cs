using System;
using System.Collections.Generic;

namespace zad5.models;

public static class StaticData
{
    public static List<Room> Rooms { get; } = new()
    {
        new Room { Id = 1, Name = "Sala Konferencyjna A", BuildingCode = "B1", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Sala Warsztatowa B", BuildingCode = "B1", Floor = 2, Capacity = 15, HasProjector = false, IsActive = true },
        new Room { Id = 3, Name = "Laboratorium 1", BuildingCode = "C2", Floor = 0, Capacity = 20, HasProjector = true, IsActive = true },
        new Room { Id = 4, Name = "Gabinety Konsultacyjne", BuildingCode = "A3", Floor = 3, Capacity = 5, HasProjector = false, IsActive = true },
        new Room { Id = 5, Name = "Sala Audiowizualna", BuildingCode = "D4", Floor = 1, Capacity = 50, HasProjector = true, IsActive = false }
    };

    public static List<Reservation> Reservations { get; } = new()
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "Szkolenie BHP", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(11, 0, 0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 2, OrganizerName = "Anna Nowak", Topic = "Warsztaty Agile", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(14, 0, 0), Status = "confirmed" },
        new Reservation { Id = 3, RoomId = 1, OrganizerName = "Marek Zegar", Topic = "Zebranie Zarządu", Date = new DateTime(2026, 5, 11), StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(12, 0, 0), Status = "planned" },
        new Reservation { Id = 4, RoomId = 3, OrganizerName = "Ewa Słońce", Topic = "Kurs Programowania", Date = new DateTime(2026, 5, 12), StartTime = new TimeSpan(16, 0, 0), EndTime = new TimeSpan(19, 0, 0), Status = "confirmed" },
        new Reservation { Id = 5, RoomId = 4, OrganizerName = "Piotr Chmura", Topic = "Konsultacje IT", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(9, 0, 0), Status = "cancelled" }
    };
}