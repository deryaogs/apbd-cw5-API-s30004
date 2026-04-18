using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    public ReservationsController()
    {
        InMemoryData.Data();
    }

    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var query = InMemoryData.Reservations.AsEnumerable();

        if (date.HasValue)
            query = query.Where(r => r.Date == date.Value);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (roomId.HasValue)
            query = query.Where(r => r.RoomId == roomId.Value);

        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Reservation> GetById(int id)
    {
        var reservation = InMemoryData.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound();

        return Ok(reservation);
    }

    [HttpPost]
    public ActionResult<Reservation> Create([FromBody] Reservation reservation)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
            return BadRequest(new { message = "The specified room does not exist." });

        if (!room.IsActive)
            return BadRequest(new { message = "The specified room is inactive." });

        if (HasOverlap(reservation))
            return Conflict(new { message = "The reservation overlaps with an existing reservation for the same room." });

        reservation.Id = InMemoryData.NextReservationId++;
        InMemoryData.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id}")]
    public ActionResult<Reservation> Update(int id, [FromBody] Reservation reservation)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = InMemoryData.Reservations.FirstOrDefault(r => r.Id == id);
        if (existing == null)
            return NotFound();

        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
            return BadRequest(new { message = "The specified room does not exist." });

        if (!room.IsActive)
            return BadRequest(new { message = "The specified room is inactive." });

        // Check overlap excluding current reservation
        var tempList = InMemoryData.Reservations.Where(r => r.Id != id).ToList();
        if (tempList.Any(r => IsOverlapping(r, reservation)))
            return Conflict(new { message = "The reservation overlaps with an existing reservation for the same room." });

        existing.RoomId = reservation.RoomId;
        existing.OrganizerName = reservation.OrganizerName;
        existing.Topic = reservation.Topic;
        existing.Date = reservation.Date;
        existing.StartTime = reservation.StartTime;
        existing.EndTime = reservation.EndTime;
        existing.Status = reservation.Status;

        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var reservation = InMemoryData.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound();

        InMemoryData.Reservations.Remove(reservation);
        return NoContent();
    }

    private static bool HasOverlap(Reservation reservation)
    {
        return InMemoryData.Reservations.Any(r => IsOverlapping(r, reservation));
    }

    private static bool IsOverlapping(Reservation existing, Reservation other)
    {
        if (existing.RoomId != other.RoomId)
            return false;

        if (existing.Date != other.Date)
            return false;

        return existing.StartTime < other.EndTime && other.StartTime < existing.EndTime;
    }
}
