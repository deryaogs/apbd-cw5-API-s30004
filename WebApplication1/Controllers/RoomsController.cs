using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    public RoomsController()
    {
        InMemoryData.Data();
    }

    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetAll(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var query = InMemoryData.Rooms.AsEnumerable();

        if (minCapacity.HasValue)
            query = query.Where(r => r.Capacity >= minCapacity.Value);

        if (hasProjector.HasValue)
            query = query.Where(r => r.HasProjector == hasProjector.Value);

        if (activeOnly.HasValue && activeOnly.Value)
            query = query.Where(r => r.IsActive);

        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Room> GetById(int id)
    {
        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound();

        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Room>> GetByBuilding(string buildingCode)
    {
        var rooms = InMemoryData.Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(rooms);
    }

    [HttpPost]
    public ActionResult<Room> Create([FromBody] Room room)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        room.Id = InMemoryData.NextRoomId++;
        InMemoryData.Rooms.Add(room);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id}")]
    public ActionResult<Room> Update(int id, [FromBody] Room room)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = InMemoryData.Rooms.FirstOrDefault(r => r.Id == id);
        if (existing == null)
            return NotFound();

        existing.Name = room.Name;
        existing.BuildingCode = room.BuildingCode;
        existing.Floor = room.Floor;
        existing.Capacity = room.Capacity;
        existing.HasProjector = room.HasProjector;
        existing.IsActive = room.IsActive;

        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound();

        var hasReservations = InMemoryData.Reservations.Any(r => r.RoomId == id);
        if (hasReservations)
            return Conflict(new { message = "Cannot delete room because it has related reservations." });

        InMemoryData.Rooms.Remove(room);
        return NoContent();
    }
}
