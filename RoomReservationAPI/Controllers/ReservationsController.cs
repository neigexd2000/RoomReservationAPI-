using Microsoft.AspNetCore.Mvc;
using RoomReservationsAPI.Data;
using RoomReservationsAPI.Models;

namespace RoomReservationAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var reservations = InMemoryStore.Reservations.AsQueryable();

        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == date.Value);

        if (!string.IsNullOrWhiteSpace(status))
            reservations = reservations.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);

        return Ok(reservations.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var reservation = InMemoryStore.Reservations.FirstOrDefault(r => r.Id == id);
        return reservation is null ? NotFound() : Ok(reservation);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Reservation reservation)
    {
        var room = InMemoryStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room is null)
            return NotFound(new { message = $"Room with id {reservation.RoomId} does not exist." });

        if (!room.IsActive)
            return BadRequest(new { message = "Cannot reserve an inactive room." });

        bool overlaps = InMemoryStore.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.Id != reservation.Id &&
            r.StartTime < reservation.EndTime &&
            reservation.StartTime < r.EndTime);

        if (overlaps)
            return Conflict(new { message = "This time slot overlaps with an existing reservation." });

        reservation.Id = InMemoryStore.NextReservationId();
        InMemoryStore.Reservations.Add(reservation);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Reservation updated)
    {
        var existing = InMemoryStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (existing is null) return NotFound();

        var room = InMemoryStore.Rooms.FirstOrDefault(r => r.Id == updated.RoomId);
        if (room is null)
            return NotFound(new { message = $"Room with id {updated.RoomId} does not exist." });

        if (!room.IsActive)
            return BadRequest(new { message = "Cannot reserve an inactive room." });

        bool overlaps = InMemoryStore.Reservations.Any(r =>
            r.RoomId == updated.RoomId &&
            r.Date == updated.Date &&
            r.Id != id &&
            r.StartTime < updated.EndTime &&
            updated.StartTime < r.EndTime);

        if (overlaps)
            return Conflict(new { message = "This time slot overlaps with an existing reservation." });

        existing.RoomId        = updated.RoomId;
        existing.OrganizerName = updated.OrganizerName;
        existing.Topic         = updated.Topic;
        existing.Date          = updated.Date;
        existing.StartTime     = updated.StartTime;
        existing.EndTime       = updated.EndTime;
        existing.Status        = updated.Status;

        return Ok(existing);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = InMemoryStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null) return NotFound();

        InMemoryStore.Reservations.Remove(reservation);
        return NoContent();
    }
}