using DataGhala.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace DataGhala.Controllers
{
    public class SubjectDataController : Controller
    {
        public ActionResult Display()
        {
            //GET: Search Data
            ViewBag.searchresult = "";  //transfers data one way i.e. Controller --> View
            MachineryDto data = new MachineryDto();
            data.SubjectName="";
            data.UniqueId= "";
            data.NatureOfTransaction = "";
            data.Author = "";
            data.Publisher = "";
            data.PublicationDetails = "";
            data.Source= "";

            return View(data);
        }

        [HttpPost]
        public ActionResult Display(string searchId)
        {
            MachineryDto data = new MachineryDto();
            string connectionString = "Server=(localdb)\\mssqllocaldb;Database=DataGhalaDbContext;Trusted_Connection=True;MultipleActiveResultSets=true";
            string query = "select * from dbo.Subject where UniqueId = " + searchId;
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = query;
            cmd.Connection = con;
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            DataSet ds = new DataSet();
            da.Fill(ds);
            if(ds.Tables[0].Rows.Count > 0)
            {
                ViewBag.searchresult = "Data is found";
                data.UniqueId = searchId;
                data.UniqueId = ds.Tables[0].Rows[0]["UniqueId"].ToString();
                data.SubjectName = ds.Tables[0].Rows[0]["SubjectName"].ToString();
                data.NatureOfTransaction = ds.Tables[0].Rows[0]["NatureOfTransaction"].ToString();
                data.Author = ds.Tables[0].Rows[0]["Author"].ToString();
                data.Publisher = ds.Tables[0].Rows[0]["Publisher"].ToString();
                data.PublicationDetails = ds.Tables[0].Rows[0]["PublicationDetails"].ToString();
                data.Source = ds.Tables[0].Rows[0]["Source"].ToString();
            }
            else
            {
                ViewBag.searchresult = "Kindly wait as we avail the data";
            }
            con.Close();
            return View();
        }
        // GET: SubjectDataController
        //public ActionResult Index1()
        //{
        //    return View();
        //}

        // GET: SubjectDataController/Details/5
        //public ActionResult Search()
        //{

        //    return View();
        //}
        //private void FetchData()
        //{
        //    SqlConnection con = new SqlConnection("Server=(localdb)\\mssqllocaldb;Database=DataGhalaDbContext;Trusted_Connection=True;MultipleActiveResultSets=true");
        //    con.Open();

        //    SqlCommand cmd = new SqlCommand("select * from dbo.Subject", con);
        //    cmd.ExecuteNonQuery();

        //    SqlDataReader reader = cmd.ExecuteReader();
        //    if (reader.HasRows)
        //    {
        //        while (reader.Read())
        //        {
        //            Console.WriteLine("Data Found");
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine("Kindy wait as we load the data");
        //    }

            
        //}

    }
}
