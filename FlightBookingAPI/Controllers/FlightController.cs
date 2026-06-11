using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using BookingRodicoAppService;
using BookingSystemModels;


namespace FlightBookingAPI.Controllers
{
    [Route("api/bookings")]
    [ApiController]
    public class FlightController : ControllerBase
    {

        private readonly BookingAppService _appService;
        public FlightController()
        {

            _appService = new BookingAppService();
        }

        [HttpGet]
        public ActionResult<IEnumerable<Booking>> Get()
        {
            var flights = _appService.GetBookings();
            return Ok(flights);


        }

        [HttpGet("{id:guid}")]
        public ActionResult<Booking> GetBookingById(Guid id)
        {
            var booking = _appService.GetBookings().FirstOrDefault(b => b.BookingId == id);

            if (booking == null)
            {
                return NotFound();
            }
            return Ok(booking);
        }

        [HttpPost]
        public IActionResult CreateBooking([FromBody] Models.BookingViewModel booking)
        {
            if (booking == null || string.IsNullOrEmpty(booking.PassengerName) || string.IsNullOrEmpty(booking.Destination))
            {
                return BadRequest("Invalid booking data.");
            }

            var newBooking = new BookingSystemModels.Booking
            {
                BookingId = Guid.NewGuid(),
                PassengerName = booking.PassengerName,
                Destination = booking.Destination
            };

            var created = _appService.AddBooking(booking.PassengerName,booking.Destination);

            if (created == null)
            {
                return Conflict("Booking could not be created.");


            }

            return CreatedAtAction(
                nameof(GetBookingById), 
                new { id = newBooking.BookingId }, 
                newBooking);
        }

        [HttpPatch("{id:guid}")]
        public IActionResult UpdateBooking(Guid id, [FromBody] Models.BookingViewModel booking)
        {

            if (booking == null || string.IsNullOrEmpty(booking.PassengerName) || string.IsNullOrEmpty(booking.Destination))
            {
                return BadRequest("Booking data is invalid.");
            }


            var success = _appService.UpdateBooking(id, booking.PassengerName, booking.Destination);

            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public IActionResult DeleteBooking(Guid id)
        {
            var bookings = _appService.GetBookings();
            var existing = bookings.FirstOrDefault(b => b.BookingId == id);

            if (existing == null)
            {
                return NotFound();
            }

            _appService.DeleteBooking(existing.PassengerName);

            return NoContent();
        }
    }

}