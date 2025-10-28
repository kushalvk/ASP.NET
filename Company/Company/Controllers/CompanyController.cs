using Company.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Company.Controllers
{
    public class CompanyController : Controller
    {
        // GET: Company
        private string _connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Kushal\\OneDrive\\Documents\\Student.mdf;";
        public ActionResult Index()
        {
            List<CompanyModel> list = _getEmployees();
            return View(list);
        }

        private List<CompanyModel> _getEmployees(string Gender = "")
        {
            List<CompanyModel> company = new List<CompanyModel>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = string.IsNullOrEmpty(Gender)
                    ? "SELECT * FROM Company"
                    : $"SELECT * FROM Company WHERE Gender = '{Gender}'";

                SqlCommand cmd = new SqlCommand(query, connection);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adapter.Fill(ds);

                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        company.Add(new CompanyModel
                        {
                            EmployeeID = Convert.ToInt32(dr["EmployeeID"]),
                            Name = dr["Name"].ToString(),
                            Gender = dr["Gender"].ToString(),
                            Experience = Convert.ToInt32(dr["Experience"]),
                            Designation = dr["Designation"].ToString(),
                            Salary = Convert.ToInt32(dr["Salary"]),
                            Bonus = Convert.ToSingle(dr["Bonus"]),
                            NetSalary = Convert.ToSingle(dr["NetSalary"])
                        });
                    }
                }
            }

            return company;
        }

        [HttpGet]
        public ActionResult AddUpdateEmployee()
        {
            List<SelectListItem> designation = new List<SelectListItem>()
            {
                new SelectListItem(){Text="Fresher", Value="Fresher"},
                new SelectListItem(){Text="Junior Developer", Value="Junior Developer"},
                new SelectListItem(){Text="Senior Developer", Value="Senior Developer"},
                new SelectListItem(){Text="Team Leader", Value="Team Leader"},
                new SelectListItem(){Text="Project Manager", Value="Project Manager"},
            };
            ViewBag.Designation = designation;
            CompanyModel company = new CompanyModel() { Designation = "Fresher" };
            return View(company);
        }

        [HttpPost]
        public ActionResult AddUpdateEmployee(CompanyModel company)
        {
            if (company.Salary >= 10000 && company.Salary <= 50000)
            {
                company.Bonus = Convert.ToSingle(company.Salary * 0.10);
            } else if (company.Salary >= 50000 && company.Salary <= 80000)
            {
                company.Bonus = Convert.ToSingle(company.Salary * 0.05);
            } else
            {
                company.Bonus = Convert.ToSingle(company.Salary * 0.025);
            }

            company.NetSalary = company.Salary + company.Bonus;

            if (company.EmployeeID == 0)
            {
                AddModifyEmployee(company, "I");
            } else
            {
                AddModifyEmployee(company, "M");
            }

            return RedirectToAction("Index");
        }

        private void AddModifyEmployee(CompanyModel company, string opr)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = con.CreateCommand();
            string query = string.Empty;

            if (opr.Equals("I"))
            {
                query = "insert into Company(Name, Gender, Experience, Designation, Salary, Bonus, NetSalary) values(@Name, @Gender, @Experience, @Designation, @Salary, @Bonus, @NetSalary)";
            } else
            {
                query = "update Company set Name = @Name, Gender = @Gender, Experience = @Experience, Designation = @Designation, Salary = @Salary, Bonus = @Bonus, NetSalary = @NetSalary where EmployeeID = @EmployeeID";
                cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = company.EmployeeID;
            }

            cmd.CommandText = query;
            cmd.Connection = con;
            cmd.Parameters.Add("@Name", SqlDbType.VarChar, 20).Value = company.Name;
            cmd.Parameters.Add("@Gender", SqlDbType.VarChar, 7).Value = company.Gender;
            cmd.Parameters.Add("@Experience", SqlDbType.Int).Value = company.Experience;
            cmd.Parameters.Add("@Designation", SqlDbType.VarChar, 20).Value = company.Designation;
            cmd.Parameters.Add("@Salary", SqlDbType.Int).Value = company.Salary;
            cmd.Parameters.Add("@Bonus", SqlDbType.Float).Value = company.Bonus;
            cmd.Parameters.Add("@NetSalary", SqlDbType.Float).Value = company.NetSalary;

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            cmd.Dispose();
            con.Dispose();
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            List<SelectListItem> designation = new List<SelectListItem>()
            {
                new SelectListItem(){Text="Fresher", Value="Fresher"},
                new SelectListItem(){Text="Junior Developer", Value="Junior Developer"},
                new SelectListItem(){Text="Senior Developer", Value="Senior Developer"},
                new SelectListItem(){Text="Team Leader", Value="Team Leader"},
                new SelectListItem(){Text="Project Manager", Value="Project Manager"},
            };
            ViewBag.Designation = designation;
            return View("AddUpdateEmployee", _getEmployeeByID(id));
        }
        
        private CompanyModel _getEmployeeByID(int id)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            string query = "select * from Company where EmployeeID = @EmployeeID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = id;
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();
            adapter.Fill(ds);

            DataTable dt = ds.Tables[0];
            DataRow dr = dt.Rows[0];

            CompanyModel c = new CompanyModel();

            c.EmployeeID = Convert.ToInt32(dr["EmployeeID"]);
            c.Name = dr["Name"].ToString();
            c.Gender = dr["Gender"].ToString();
            c.Experience = Convert.ToInt32(dr["Experience"]);
            c.Designation = dr["Designation"].ToString();
            c.Salary = Convert.ToInt32(dr["Salary"]);
            c.Bonus = Convert.ToSingle(dr["Bonus"]);
            c.NetSalary = Convert.ToSingle(dr["NetSalary"]);
            return c;
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand();
            string query = $"delete from Company where EmployeeID = {id}";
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
            var cmp = _getEmployees();
            ViewBag.Output = cmp.Count > 0;
            ViewBag.SelectedGender = "All";
            return View(cmp);
        }

        [HttpPost]
        public ActionResult Search(string gender)
        {
            if (string.IsNullOrEmpty(gender) || gender == "All")
            {
                gender = "";
            }

            var cmp = _getEmployees(gender);
            ViewBag.Output = cmp.Count > 0;
            ViewBag.SelectedGender = string.IsNullOrEmpty(gender) ? "All" : gender;

            if (cmp.Count == 0)
                ViewBag.Message = "Record not found";

            return View(cmp);
        }
    }
}