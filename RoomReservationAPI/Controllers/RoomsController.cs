using Microsoft.AspNetCore.Mvc;
using RoomReservationsAPI.Data;
using RoomReservationsAPI.Models;

namespace RoomReservationAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var rooms = InMemoryStore.Rooms.AsQueryable();

        if (minCapacity.HasValue)
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);

        if (hasProjector.HasValue)
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);

        if (activeOnly == true)
            rooms = rooms.Where(r => r.IsActive);

        return Ok(rooms.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var room = InMemoryStore.Rooms.FirstOrDefault(r => r.Id == id);
        return room is null ? NotFound() : Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuilding(string buildingCode)
    {
        var rooms = InMemoryStore.Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(rooms);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Room room)
    {
        room.Id = InMemoryStore.NextRoomId();
        InMemoryStore.Rooms.Add(room);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Room updated)
    {
        var existing = InMemoryStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (existing is null) return NotFound();

        existing.Name         = updated.Name;
        existing.BuildingCode = updated.BuildingCode;
        existing.Floor        = updated.Floor;
        existing.Capacity     = updated.Capacity;
        existing.HasProjector = updated.HasProjector;
        existing.IsActive     = updated.IsActive;

        return Ok(existing);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var room = InMemoryStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null) return NotFound();

        bool hasReservations = InMemoryStore.Reservations.Any(res => res.RoomId == id);
        if (hasReservations)
            return Conflict(new { message = "Cannot delete a room that has existing reservations." });

        InMemoryStore.Rooms.Remove(room);
        return NoContent();
    }
}