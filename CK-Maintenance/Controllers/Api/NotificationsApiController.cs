using CK_Maintenance.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CK_Maintenance.Controllers.Api
{
    [ApiController]
    [Route("api/notifications")]
    public class NotificationsApiController : ControllerBase
    {
        [HttpPost("register-token")]
        public IActionResult RegisterToken([FromBody] TokenRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Token))
                return BadRequest(new { success = false });

            ConnectionDB db = new ConnectionDB();
            using (SqlConnection con = new SqlConnection(db.TopSoftConnection))
            {
                con.Open();

                // حاول تحدث في جدول Storeuser الأول
                var cmd1 = new SqlCommand(
                    "UPDATE Storeuser SET FcmToken = @Token WHERE Username = @Username",
                    con);
                cmd1.Parameters.AddWithValue("@Token", request.Token);
                cmd1.Parameters.AddWithValue("@Username", request.Username);
                int affected = cmd1.ExecuteNonQuery();

                // لو محصلش تحديث، جرب جدول Users
                if (affected == 0)
                {
                    var cmd2 = new SqlCommand(
                        "UPDATE Users SET FcmToken = @Token WHERE [User] = @Username",
                        con);
                    cmd2.Parameters.AddWithValue("@Token", request.Token);
                    cmd2.Parameters.AddWithValue("@Username", request.Username);
                    cmd2.ExecuteNonQuery();
                }
            }

            return Ok(new { success = true });
        }
    }

    public class TokenRequest
    {
        public string Username { get; set; }
        public string Token { get; set; }
    }
}