using Sales.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Sales.Controllers
{
    public class SalesController : Controller
    {
        // GET: Sales
        string _connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Kushal\\OneDrive\\Documents\\Student.mdf;";
        public ActionResult Index()
        {
            List<Product> products = _getProducts();
            return View(products);
        }

        private List<Product> _getProducts(string category = "")
        {
            SqlConnection con = new SqlConnection(_connectionString);
            string query = string.Empty;
            if(string.IsNullOrEmpty(category))
            {
                query = "select * from Product";
            } else
            {
                query = $"select * from Product where Category = '{category}'";
            }

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            DataTable dt = ds.Tables[0];
            List<Product> pst = new List<Product>();

            foreach (DataRow dr in dt.Rows)
            {
                Product p = new Product();
                p.ProductID = Convert.ToInt32(dr["ProductID"]);
                p.Name = dr["Name"].ToString();
                p.Quantity = Convert.ToInt32(dr["Quantity"]);
                p.Price = Convert.ToInt32(dr["Price"]);
                p.Category = dr["Category"].ToString();
                p.PModel = dr["PModel"].ToString();
                p.Brand = dr["Brand"].ToString();
                p.Description = dr["Description"].ToString();
                p.IsAvailable = dr["IsAvailable"].ToString();
                pst.Add(p);
            }

            return pst;
        }

        [HttpGet]
        public ActionResult AddModifyProduct()
        {
            List<SelectListItem> category = new List<SelectListItem>()
            {
                new SelectListItem(){Text="Mobile", Value="Mobile"},
                new SelectListItem(){Text="Tablet", Value="Tablet"},
                new SelectListItem(){Text="Washing Machine", Value="WashingMachine"},
                new SelectListItem(){Text="Smart Watch", Value="SmartWatch"},
            };
            ViewBag.Category = category;
            Product product = new Product() { Category = "Mobile" };
            return View(product);
        }

        [HttpPost]
        public ActionResult AddModifyProduct(Product product)
        {
            if (product.ProductID == 0)
            {
                AddUpdateProduct(product, "I");
            } else
            {
                AddUpdateProduct(product, "U");
            }
            return RedirectToAction("Index");
        }

        private void AddUpdateProduct(Product product, string opr)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = con.CreateCommand();
            string query = string.Empty;

            if (product.Quantity == 0)
            {
                product.IsAvailable = "No";
            } else
            {
                product.IsAvailable = "Yes";
            }

            if (opr.Equals("I"))
            {
                query = "insert into Product(Name, Quantity, Price, Category, PModel, Brand, Description, IsAvailable) values(@Name, @Quantity, @Price, @Category, @PModel, @Brand, @Description, @IsAvailable);";
            }
            else
            {
                query = "update Product set Name = @Name, Quantity = @Quantity, Price = @Price, Category = @Category, PModel = @PModel, Brand = @Brand, Description = @Description, IsAvailable = @IsAvailable where ProductID = @ProductID";
                cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = product.ProductID;
            }

            cmd.CommandText = query;
            cmd.Connection = con;
            cmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = product.Name;
            cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = product.Quantity;
            cmd.Parameters.Add("@Price", SqlDbType.Int).Value = product.Price;
            cmd.Parameters.Add("@Category", SqlDbType.VarChar, 15).Value = product.Category;
            cmd.Parameters.Add("@PModel", SqlDbType.VarChar, 20).Value = product.PModel;
            cmd.Parameters.Add("@Brand", SqlDbType.VarChar, 10).Value = product.Brand;
            cmd.Parameters.Add("@Description", SqlDbType.VarChar, 100).Value = product.Description;
            cmd.Parameters.Add("@IsAvailable", SqlDbType.VarChar, 3).Value = product.IsAvailable;
            
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            cmd.Dispose();
            con.Dispose();
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            List<SelectListItem> category = new List<SelectListItem>()
            {
                new SelectListItem(){Text="Mobile", Value="Mobile"},
                new SelectListItem(){Text="Tablet", Value="Tablet"},
                new SelectListItem(){Text="Washing Machine", Value="WashingMachine"},
                new SelectListItem(){Text="Smart Watch", Value="SmartWatch"},
            };
            ViewBag.Category = category;
            return View("AddModifyProduct", _getProductById(id));
        }

        private Product _getProductById(int id)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            string query = "select * from Product where ProductID = @ProductID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ProductID", id);
            Console.WriteLine(con.ConnectionString);
            SqlDataAdapter adapert = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            adapert.Fill(ds);

            DataTable dt = ds.Tables[0];
            DataRow dr = dt.Rows[0];

            Product p = new Product();

            p.ProductID = Convert.ToInt32(dr["ProductID"]);
            p.Name = dr["Name"].ToString();
            p.Quantity = Convert.ToInt32(dr["Quantity"]);
            p.Price = Convert.ToInt32(dr["Price"]);
            p.Category = dr["Category"].ToString();
            p.PModel = dr["PModel"].ToString();
            p.Brand = dr["Brand"].ToString();
            p.Description = dr["Description"].ToString();
            p.IsAvailable = dr["IsAvailable"].ToString();
            return p;
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand();
            string query = $"delete from Product where ProductID = {id}";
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
            List<SelectListItem> category = new List<SelectListItem>()
            {
                new SelectListItem(){Text="Mobile", Value="Mobile"},
                new SelectListItem(){Text="Tablet", Value="Tablet"},
                new SelectListItem(){Text="Washing Machine", Value="WashingMachine"},
                new SelectListItem(){Text="Smart Watch", Value="SmartWatch"},
            };
            ViewBag.Category = category;
            ViewBag.Output = false;
            return View();
        }

        [HttpPost]
        public ActionResult Search(string categoryq)
        {
            List<SelectListItem> category = new List<SelectListItem>()
            {
                new SelectListItem(){Text="Mobile", Value="Mobile"},
                new SelectListItem(){Text="Tablet", Value="Tablet"},
                new SelectListItem(){Text="Washing Machine", Value="WashingMachine"},
                new SelectListItem(){Text="Smart Watch", Value="SmartWatch"},
            };
            ViewBag.Category = category;

            if (string.IsNullOrWhiteSpace(categoryq))
            {
                ViewBag.Message = "Enter a Category";
                return View();
            }

            List<Product> products = _getProducts(categoryq);

            if (products.Count > 0)
            {
                ViewBag.Output = true;
                return View(products);
            }

            ViewBag.Message = "Recored not Found";
            return View();
        }
    }
}