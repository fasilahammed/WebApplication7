
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using WebApplication7.Models;

namespace ADOApiExample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IConfiguration _config;

        public StudentsController(IConfiguration config)
        {
            _config = config;
        }

        // GET: api/students
        [HttpGet]
        public IActionResult GetAll()
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students", conn);
                da.Fill(ds, "Students");
            }

            // Convert DataTable to List<Student>
            var students = ds.Tables["Students"].AsEnumerable()
                .Select(row => new Student
                {
                    StudentID = row.Field<int>("StudentID"),
                    Name = row.Field<string>("Name"),
                    Age = row.Field<int>("Age")
                }).ToList();

            return Ok(students);
        }

        // PUT: api/students/modify/1?newAge=25
        [HttpPut("modify/{id}")]
        public IActionResult ModifyAge(int id, [FromQuery] int newAge)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students", conn);
                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                da.Fill(ds, "Students");

                var dt = ds.Tables["Students"];
                DataRow? row = dt.Rows.Cast<DataRow>().FirstOrDefault(r => (int)r["StudentID"] == id);
                if (row == null)
                    return NotFound("Student not found");

                row["Age"] = newAge; // Modify age
                da.Update(ds, "Students"); // Save to DB
            }

            return Ok("Student age updated successfully");
        }

        // GET: api/students/filter?age=22
        [HttpGet("filter")]
        public IActionResult FilterByAge([FromQuery] int age)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students", conn);
                da.Fill(ds, "Students");

                DataView dv = new DataView(ds.Tables["Students"]);
                dv.RowFilter = $"Age = {age}";

                var filtered = dv.ToTable().AsEnumerable()
                    .Select(row => new Student
                    {
                        StudentID = row.Field<int>("StudentID"),
                        Name = row.Field<string>("Name"),
                        Age = row.Field<int>("Age")
                    }).ToList();

                return Ok(filtered);
            }
        }
    }
}
