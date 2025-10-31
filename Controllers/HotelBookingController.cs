using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HotelBookingAPI.Models;
using HotelBookingAPI.Data; 

namespace HotelBookingAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class HotelBookingController : ControllerBase
    {

        private readonly APIContext _context;

        public HotelBookingController(APIContext context)
        {
            _context = context;
        }
        //SWAGGER Method to Create/Edit Hotel Bookings - POST
        [HttpPost]
        public JsonResult CreateorUpdate(HotelBooking booking)
        {
            if (booking.Id == 0)
            {
                _context.Bookings.Add(booking);
            }
            else
            {
                var BookinginDb = _context.Bookings.Find(booking.Id);

                if (BookinginDb == null)
                    return new JsonResult(NotFound());

                BookinginDb = booking;

            }
            _context.SaveChanges();
            return new JsonResult(Ok(booking));
        }

        ////SWAGGER Method to Search Hotel Bookings - GET
        [HttpGet]
        public JsonResult Get(int id)
        {
            var result = _context.Bookings.Find(id);

            if (result == null)
                return new JsonResult(NotFound());
            return new JsonResult(Ok(result));
        }
        
        ////SWAGGER Method to Delete Hotel Bookings - Delete
        [HttpDelete]
        public JsonResult Delete(int id)
        {
            var result = _context.Bookings.Find(id);

            if (result == null)
                return new JsonResult(NotFound());

            _context.Bookings.Remove(result);
            _context.SaveChanges();

            return new JsonResult(NoContent());
        }

        ////SWAGGER Method to Get All Hotel Bookings - GETAll
        [HttpGet]
        public JsonResult GetAll()
        {
            var result = _context.Bookings.ToList();

            return new JsonResult(Ok(result));
        }
    }
}
