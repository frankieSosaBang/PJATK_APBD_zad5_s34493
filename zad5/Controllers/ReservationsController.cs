using Microsoft.AspNetCore.Mvc;
using zad5.models;
using System.Linq;

namespace zad5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll([FromQuery] DateTime? date, [FromQuery] string status, [FromQuery] int? roomId)
    {
        var reservations = StaticData.Reservations.AsQueryable();

        if (date.HasValue)
        {
            reservations = reservations.Where(r => r.Date.Date == date.Value.Date);
        }

        if (!string.IsNullOrEmpty(status))
        {
            reservations = reservations.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        if (roomId.HasValue)
        {
            reservations = reservations.Where(r => r.RoomId == roomId.Value);
        }

        return Ok(reservations.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var reservation = StaticData.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
        {
            return NotFound();
        }
        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Reservation reservation)
    {
        var room = StaticData.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
        {
            return BadRequest("Room does not exist.");
        }

        if (!room.IsActive)
        {
            return BadRequest("Room is inactive.");
        }

        bool hasOverlap = StaticData.Reservations.Any(r => 
            r.RoomId == reservation.RoomId && 
            r.Date.Date == reservation.Date.Date && 
            r.Status != "cancelled" &&
            r.StartTime < reservation.EndTime && 
            reservation.StartTime < r.EndTime);

        if (hasOverlap)
        {
            return Conflict("Time overlap with existing reservation.");
        }

        reservation.Id = StaticData.Reservations.Any() ? StaticData.Reservations.Max(r => r.Id) + 1 : 1;
        StaticData.Reservations.Add(reservation);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Reservation updatedReservation)
    {
        var reservation = StaticData.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
        {
            return NotFound();
        }

        var room = StaticData.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);
        if (room == null)
        {
            return BadRequest("Room does not exist.");
        }

        if (!room.IsActive)
        {
            return BadRequest("Room is inactive.");
        }

        bool hasOverlap = StaticData.Reservations.Any(r => 
            r.Id != id &&
            r.RoomId == updatedReservation.RoomId && 
            r.Date.Date == updatedReservation.Date.Date && 
            r.Status != "cancelled" &&
            r.StartTime < updatedReservation.EndTime && 
            updatedReservation.StartTime < r.EndTime);

        if (hasOverlap)
        {
            return Conflict("Time overlap with existing reservation.");
        }

        reservation.RoomId = updatedReservation.RoomId;
        reservation.OrganizerName = updatedReservation.OrganizerName;
        reservation.Topic = updatedReservation.Topic;
        reservation.Date = updatedReservation.Date;
        reservation.StartTime = updatedReservation.StartTime;
        reservation.EndTime = updatedReservation.EndTime;
        reservation.Status = updatedReservation.Status;

        return Ok(reservation);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = StaticData.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
        {
            return NotFound();
        }

        StaticData.Reservations.Remove(reservation);
        return NoContent();
    }
}