using MVCApplicationDemoNew1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.SqlClient;
using System.EnterpriseServices;

namespace MVCApplicationDemoNew1.Controllers
{
    public class StudentDBController : Controller
    {
        // GET: StudentDB
        private string _connectionString = 
            "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\M.sc(IT)\\Sem-1-2025-206\\Web Application\\MVCApplicationDemoNew1\\MVCApplicationDemoNew1\\App_Data\\UniveristyDB.mdf\";Integrated Security=True";
        public ActionResult Index()
        {
            List<Student> list = _getStudents();
            return View(list);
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
            int sem = Convert.ToInt32(txtSem);
           
            List<Student> list = _getStudents(sem);
            if (list.Count > 0)
            {
                ViewBag.Output = true;
                return View(list);
            }
            ViewBag.Message = "Record not found";
            return View();
        }
        [HttpGet]
        public ActionResult AddModifyStudent()
        {
            //ListItem : Text, Value, Selected, Enable
            // SelectListItem Text, Value, Selected, Disabled, Group
            List<SelectListItem> Division = new List<SelectListItem>()
           {
               new SelectListItem(){Text="Div-II",Value="2"},
               new SelectListItem(){Text="Div-I",Value="1"},
               new SelectListItem(){Text="Div-III",Value="3"},
           };
            ViewBag.Division = Division;
            ViewBag.IsDisplay = false;
            Student student = new Student() { Class = "3" };
            return View(student); // Binding the view with the student mod
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            List<SelectListItem> Division = new List<SelectListItem>()
            {
                new SelectListItem(){Text="Div-II",Value="2"},
                new SelectListItem(){Text="Div-I",Value="1"},
                new SelectListItem(){Text="Div-III",Value="3"},
            };
            ViewBag.Division = Division;
            ViewBag.IsDisplay = false;
            return View("AddModifyStudent", _getStudentById(id));
        }
        public ActionResult Delete(int id)
        {
            SqlConnection connection =
                new SqlConnection(_connectionString);
            SqlCommand command = new SqlCommand();
            String query = $"Delete from Student where " +
                $"StudentId = {id}";
            command.CommandText = query;
            command.Connection = connection;
            connection.Open();
            command.ExecuteNonQuery();
            connection.Close();
            command.Dispose();
            connection.Dispose();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult AddModifyStudent(Student student)
        {
            student.Total = student.Sub1 + student.Sub2 + student.Sub3;
            student.Percentage = student.Total / 3.0f;
           
            List<SelectListItem> Division = new List<SelectListItem>()
           {
               new SelectListItem(){Text="Div-II",Value="2"},
               new SelectListItem(){Text="Div-I",Value="1"},
               new SelectListItem(){Text="Div-III",Value="3"},
           };
            if (student.StudentId == 0)
                AddStudent(student, "I");
            else
                AddStudent(student, "U");
            ViewBag.IsDisplay = true;
            ViewBag.Division = Division;
            return RedirectToAction("Index");
            //return View(student);
        }
        private void AddStudent(Student student,string opr)
        {

            SqlConnection connection = new SqlConnection(_connectionString);
            SqlCommand command = new SqlCommand();
            string query = string.Empty;
            if (opr.Equals("I"))
            {
                query = "insert into Student(Name,Gender,Sem,Class,Sub1,Sub2,Sub3," +
                    "Total,Percentage)" +
                     "values(@Name,@Gender,@Sem,@Class,@Sub1,@Sub2,@Sub3,@Total,@Percentage)";
            }
            else
            {
                query = "Update Student set Name=@Name,Gender = @Gender,Sem = @Sem,Class=@Class," +
                         "Sub1=@Sub1,Sub2=@Sub2,Sub3=Sub3,Total=@Total," +
                         "Percentage=@Percentage where " +
                                "StudentId = @StudentId";
                command.Parameters.Add("@StudentId", SqlDbType.Int).Value = 
                    student.StudentId;
            }
            command.CommandText = query;
            command.Connection = connection;
            command.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = student.Name;
            command.Parameters.Add("@Gender", SqlDbType.VarChar, 10).Value = student.Gender;
            command.Parameters.Add("@Sem", SqlDbType.Int).Value = student.Sem;
            command.Parameters.Add("@Class", SqlDbType.VarChar, 10).Value = student.Class;
            command.Parameters.Add("@Sub1", SqlDbType.Int).Value = student.Sub1;
            command.Parameters.Add("@Sub2", SqlDbType.Int).Value = student.Sub2;
            command.Parameters.Add("@Sub3", SqlDbType.Int).Value = student.Sub3;
            command.Parameters.Add("@Total", SqlDbType.Int).Value = student.Total;
            command.Parameters.Add("@Percentage", SqlDbType.Decimal).Value = student.Percentage;
            
            connection.Open();
            command.ExecuteNonQuery();
            connection.Close();
            command.Dispose();
            connection.Dispose();

        }
        private List<Student> _getStudents(int sem=0)
        {
            SqlConnection connection
                = new SqlConnection(_connectionString);
            string query = string.Empty;
            if (sem == 0)
                query = "Select * from Student";
            else
                query = $"Select * from Student where Sem = {sem}";
            

            SqlCommand command = new SqlCommand(query, connection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet);
            DataTable dt = dataSet.Tables[0];
            List<Student> students = new List<Student>();
            foreach(DataRow dr in dt.Rows)
            {
                Student s = new Student();
                s.StudentId = Convert.ToInt32(dr["StudentId"]);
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
        private Student _getStudentById(int StudentId)
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            string query = "Select * from Student " +
                "where StudentId = @StudentId";

            SqlCommand command = new SqlCommand(query, connection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            command.Parameters.Add("@StudentId", SqlDbType.Int).Value = StudentId;

            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet);
            DataTable dt = dataSet.Tables[0];
            DataRow dr = dt.Rows[0];
            Student s = new Student();
            s.StudentId = Convert.ToInt32(dr["StudentId"]);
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
    }
}