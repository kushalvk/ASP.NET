using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.WebPages;
using UniversityDatabase.Models;

namespace UniversityDatabase.Controllers
{
    public class UniversityController : Controller
    {
        // GET: University
        private string _connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Kushal\\OneDrive\\Documents\\Student.mdf;";

        public ActionResult Index()
        {
            List<Student> students = _getStudents();
            return View(students);
        }

        private List<Student> _getStudents(int sem = 0)
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            string query = string.Empty;
            if (sem == 0)
                query = "select * from Student";
            else
                query = $"select * from Student where Sem = {sem}";

            SqlCommand command = new SqlCommand(query, connection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataSet dataset = new DataSet();
            adapter.Fill(dataset);
            DataTable dt = dataset.Tables[0];
            List<Student> students = new List<Student>();

            foreach (DataRow dr in dt.Rows)
            {
                Student s = new Student();
                s.SrudentID = Convert.ToInt32(dr["SrudentID"]);
                s.Name = dr["Name"].ToString();
                s.Gender = dr["Gender"].ToString();
                s.Class = dr["Class"].ToString();
                s.Sem = Convert.ToInt32(dr["Sem"]);
                s.Sub1 = Convert.ToInt32(dr["Sub1"]);
                s.Sub2 = Convert.ToInt32(dr["Sub2"]);
                s.Sub3 = Convert.ToInt32(dr["Sub3"]);
                s.Total = Convert.ToInt32(dr["Total"]);
                s.Percentage = Convert.ToSingle(dr["Percentage"]);
                students.Add(s);
            }

            return students;
        }

        [HttpGet]
        public ActionResult AddModifyStudent()
        {
            // ListItem: Text, Value, Selected, Enable
            // SelectListItem -> Text, Value, Selected, Disabled, Group
            List<SelectListItem> Division = new List<SelectListItem>()
            {
                new SelectListItem(){Text="Div-I", Value="1"},
                new SelectListItem(){Text="Div-II", Value="2"},
                new SelectListItem(){Text="Div-III", Value="3"},
            };
            ViewBag.Division = Division;
            ViewBag.IsDisplay = false;
            Student student = new Student() { Class = "2" };
            return View(student);
        }

        [HttpPost]
        public ActionResult AddModifyStudent(Student student)
        {
            student.Total = student.Sub1 + student.Sub2 + student.Sub3;
            student.Percentage = student.Total / 3.0f;

            List<SelectListItem> Division = new List<SelectListItem>
            {
                new SelectListItem(){Text="Div-I", Value="1"},
                new SelectListItem(){Text="Div-II", Value="2"},
                new SelectListItem(){Text="Div-III", Value="3"},
            };

            if (student.SrudentID == 0)
                AddUpdateStudent(student, "I");
            else
                AddUpdateStudent(student, "U");

            ViewBag.IsDiaplay = true;
            ViewBag.Division = Division;
            return RedirectToAction("Index");
        }

        private void AddUpdateStudent(Student student, string opr)
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            SqlCommand cmd = connection.CreateCommand();
            string query = string.Empty;

            if (opr.Equals("I"))
            {
                query = "insert into Student(Name, Gender, Sem, Class, Sub1, Sub2, Sub3, Total, Percentage) values(@Name, @Gender, @Sem, @Class, @Sub1, @Sub2, @Sub3, @Total, @Percentage)";
            } else
            {
                query = "update Student set Name = @Name, Gender = @Gender, Sem = @Sem, Class = @Class, Sub1 = @Sub1, Sub2 = @Sub2, Sub3 = @Sub3, Total = @Total, Percentage = @Percentage where SrudentID = @SrudentID";
                cmd.Parameters.Add("@SrudentID", SqlDbType.Int).Value = student.SrudentID;
            }

            cmd.CommandText = query;
            cmd.Connection = connection;
            cmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = student.Name;
            cmd.Parameters.Add("@Gender", SqlDbType.VarChar, 7).Value = student.Gender;
            cmd.Parameters.Add("@Sem", SqlDbType.Int).Value = student.Sem;
            cmd.Parameters.Add("@Class", SqlDbType.VarChar, 20).Value = student.Class;
            cmd.Parameters.Add("@Sub1", SqlDbType.Int).Value = student.Sub1;
            cmd.Parameters.Add("@Sub2", SqlDbType.Int).Value = student.Sub2;
            cmd.Parameters.Add("@Sub3", SqlDbType.Int).Value = student.Sub3;
            cmd.Parameters.Add("@Total", SqlDbType.Int).Value = student.Total;
            cmd.Parameters.Add("@Percentage", SqlDbType.Decimal).Value = student.Percentage;

            connection.Open();
            cmd.ExecuteNonQuery();
            connection.Close();
            cmd.Dispose();
            connection.Dispose();
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            List<SelectListItem> Division = new List<SelectListItem>()
            {
                new SelectListItem(){Text="Div-I", Value="1"},
                new SelectListItem(){Text="Div-II", Value="2"},
                new SelectListItem(){Text="Div-III", Value="3"},
            };
            ViewBag.Division = Division;
            ViewBag.IsDisplay = false;
            return View("AddModifyStudent", _getStudentById(id));
        }

        private Student _getStudentById(int id)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            string query = "select * from Student where SrudentID = @SrudentID";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            cmd.Parameters.Add("@SrudentID", SqlDbType.Int).Value = id;
            DataSet ds = new DataSet();
            adapter.Fill(ds);

            DataTable dt = ds.Tables[0];
            DataRow dr = dt.Rows[0];
            Student s = new Student();
            s.SrudentID = Convert.ToInt32(dr["SrudentID"]);
            s.Name = dr["Name"].ToString();
            s.Gender = dr["Gender"].ToString();
            s.Class = dr["Class"].ToString();
            s.Sem = Convert.ToInt32(dr["Sem"]);
            s.Sub1 = Convert.ToInt32(dr["Sub1"]);
            s.Sub2 = Convert.ToInt32(dr["Sub2"]);
            s.Sub3 = Convert.ToInt32(dr["Sub3"]);
            s.Total = Convert.ToInt32(dr["Total"]);
            s.Percentage = Convert.ToSingle(dr["Percentage"]);
            return s;
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand();
            String query = $"delete from Student where SrudentID = {id}";
            cmd.CommandText = query;
            cmd.Connection = con;
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            cmd.Dispose();
            con.Dispose();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Search()
        {
            ViewBag.Output = false;
            return View();
        }

        [HttpPost]
        public ActionResult Search(string txtSem)
        {
            if (string.IsNullOrWhiteSpace(txtSem))
            {
                ViewBag.Message = "Enter a Semester.";
                return View();
            }

            int sem = Convert.ToInt32(txtSem);

            List<Student> std = _getStudents(sem);

            if (std.Count > 0)
            {
                ViewBag.Output = true;
                return View(std);
            }

            ViewBag.Message = "Record not Found";
            return View();
        }
    }
}