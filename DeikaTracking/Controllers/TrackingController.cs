using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DeikaTracking.Controllers
{
    public class TrackingController : Controller
    {
        private readonly IConfiguration _configuration;

        public TrackingController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index(string? deikaNo, string? deikano)
        {
            var effectiveDeikaNo = !string.IsNullOrWhiteSpace(deikaNo)
                ? deikaNo
                : !string.IsNullOrWhiteSpace(deikano)
                    ? deikano
                    : "";

            ViewBag.DeikaNo = effectiveDeikaNo;
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            var results = new List<Dictionary<string, object>>();
            Dictionary<string, object>? deikaInfo = null;

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                var headerQuery = "SELECT TOP 1 [Deika_No], [Createdby_Name], [DeikaCode_Date], [DeikaCode], [Description], [DeikaType] FROM [dbo].[TDeika] WHERE [Deika_No] = @DeikaNo";
                using (var headerCommand = new SqlCommand(headerQuery, connection))
                {
                    headerCommand.Parameters.AddWithValue("@DeikaNo", effectiveDeikaNo);

                    using (var reader = headerCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            deikaInfo = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                deikaInfo.Add(reader.GetName(i), reader.GetValue(i));
                            }
                        }
                    }
                }

                var historyQuery = "SELECT [Last_User], [Last_Department], [Last_Date], [Status], [Description] FROM [QDeikaAll] WHERE [Deika_No] = @DeikaNo ORDER BY [Last_Date] desc";

                using (var command = new SqlCommand(historyQuery, connection))
                {
                    command.Parameters.AddWithValue("@DeikaNo", effectiveDeikaNo);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var row = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row.Add(reader.GetName(i), reader.GetValue(i));
                            }
                            results.Add(row);
                        }
                    }
                }
            }

            ViewBag.DeikaInfo = deikaInfo;
            return View(results);
        }
    }
}
