using AssetManagement.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagement.API.Helpers
{
    public static class ResponseHelper
    {
        // ฟังก์ชันสร้าง Object Response พื้นฐาน 
        private static ApiResponse CreateResponse(bool success, int status, string message, object? data = null, int? createId = null)
        {
            return new ApiResponse
            {
                Success = success,
                Status = status,
                Timestamp = DateTime.UtcNow,
                Message = message,
                Data = data,
                CreateId = createId
            };
        }

        // ================= SUCCESS RESPONSES =================

        // OK (200) + Data
        public static IActionResult OK(object data)
        {
            var response = CreateResponse(true, StatusCodes.Status200OK, "OK", data);
            return new ObjectResult(response) { StatusCode = StatusCodes.Status200OK };
        }

        // Created (201) + ID
        public static IActionResult Created(int id)
        {
            var response = CreateResponse(true, StatusCodes.Status201Created, "Created", null, id);
            return new ObjectResult(response) { StatusCode = StatusCodes.Status201Created };
        }

        // Updated (200) - No Data
        public static IActionResult Updated()
        {
            var response = CreateResponse(true, StatusCodes.Status200OK, "Updated");
            return new ObjectResult(response) { StatusCode = StatusCodes.Status200OK };
        }

        // Deleted (200) - No Data 
        public static IActionResult Deleted()
        {
            var response = CreateResponse(true, StatusCodes.Status200OK, "Deleted");
            return new ObjectResult(response) { StatusCode = StatusCodes.Status200OK };
        }
        
        // NotFoundWithData (200) - ส่ง 200 แต่บอก Not Found ใน Message
        public static IActionResult NotFoundWithData(object data)
        {
            var response = CreateResponse(true, StatusCodes.Status200OK, "Not Found", data);
            return new ObjectResult(response) { StatusCode = StatusCodes.Status200OK };
        }

        // ================= ERROR RESPONSES =================

        // BadRequest (400)
        public static IActionResult BadRequest(string message)
        {
            var response = CreateResponse(false, StatusCodes.Status400BadRequest, message);
            return new ObjectResult(response) { StatusCode = StatusCodes.Status400BadRequest };
        }

        // Unauthorized (401)
        public static IActionResult Unauthorized(string message = "Unauthorized")
        {
            var response = CreateResponse(false, StatusCodes.Status401Unauthorized, message);
            return new ObjectResult(response) { StatusCode = StatusCodes.Status401Unauthorized };
        }

        // Forbidden (403)
        public static IActionResult Forbidden(string message = "Forbidden")
        {
            var response = CreateResponse(false, StatusCodes.Status403Forbidden, message);
            return new ObjectResult(response) { StatusCode = StatusCodes.Status403Forbidden };
        }

        // NotFound (404)
        public static IActionResult NotFound(string message = "Not Found")
        {
            var response = CreateResponse(false, StatusCodes.Status404NotFound, message);
            return new ObjectResult(response) { StatusCode = StatusCodes.Status404NotFound };
        }

        // Conflict (409)
        public static IActionResult Conflict(string message)
        {
            var response = CreateResponse(false, StatusCodes.Status409Conflict, message);
            return new ObjectResult(response) { StatusCode = StatusCodes.Status409Conflict };
        }

        // InternalServerError (500)
        public static IActionResult InternalServerError(string message)
        {
            var response = CreateResponse(false, StatusCodes.Status500InternalServerError, message);
            return new ObjectResult(response) { StatusCode = StatusCodes.Status500InternalServerError };
        }
    }
}