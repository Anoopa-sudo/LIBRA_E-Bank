using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using E_BANK.Models;
using System.Data.Entity;
using E_BANK.Database;

namespace E_BANK.Controllers
{
    public class AdminController : Controller
    {
        E_Bank_DBEntities1 edbe = new E_Bank_DBEntities1();
        // GET: Admin
        public ActionResult Index()
        {
            var c = Convert.ToInt32(Session["UserId"]);
            var query = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
            ViewBag.Name = query.FirstName;
            return View();
        }

        public ActionResult Home()
        {
            var c = Convert.ToInt32(Session["UserId"]);
            var query = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
            ViewBag.Name = query.FirstName;
            return View();
        }

        public ActionResult AccountDetails()
        {
            var c = Convert.ToInt32(Session["UserId"]);
            var query = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
            ViewBag.Name = query.FirstName;
            return View(edbe.tb_Account.Where(a=>a.AccountStatus=="InActive").ToList());
        }

        public ActionResult AllActiveAccountDetails()
        {
            var c = Convert.ToInt32(Session["UserId"]);
            var query = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
            ViewBag.Name = query.FirstName;
            return View(edbe.tb_Account.Where(a => a.AccountStatus == "Active").ToList());
        }

        public ActionResult AllInActiveCustomerDetails()
        {
            var c = Convert.ToInt32(Session["UserId"]);
            var query = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
            ViewBag.Name = query.FirstName;
            return View(edbe.tb_Customer.Where(a => a.Status == "InActive" && a.RoleId == 2).ToList());
        }
        public ActionResult AllActiveCustomerDetails()
        {
            var c = Convert.ToInt32(Session["UserId"]);
            var query = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
            ViewBag.Name = query.FirstName;
            return View(edbe.tb_Customer.Where(a => a.Status == "Active" && a.RoleId == 2).ToList());
        }

        public ActionResult UserLoginReport()
        {
            var c = Convert.ToInt32(Session["UserId"]);
            var query = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
            ViewBag.Name = query.FirstName;
            return View(edbe.tb_LoginDetails.ToList());
        }
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            Session.RemoveAll();
            return RedirectToAction("Login", "Site");
        }
        // GET: Admin/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Admin/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Admin/Edit/5
        public ActionResult ActivateAccount(int id)
        {
            var c = Convert.ToInt32(Session["UserId"]);
            var cc = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
            ViewBag.Name = cc.FirstName;
            var query = edbe.tb_Account.Where(a => a.AccountId == id).FirstOrDefault();
            query.AccountStatus = "Active";
            edbe.Entry(query).State = EntityState.Modified;
            edbe.SaveChanges();
            return RedirectToAction("AllActiveAccountDetails", "Admin");
       
        }
        public ActionResult ActivateUser(int id)
        {
            var c = Convert.ToInt32(Session["UserId"]);
            var cc = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
            ViewBag.Name = cc.FirstName;
            var query = edbe.tb_Account.Where(a => a.AccountId == id).FirstOrDefault();
            query.AccountStatus = "Active";
            edbe.Entry(query).State = EntityState.Modified;
            edbe.SaveChanges();
            return RedirectToAction("AllActiveCustomerDetails", "Admin");

        }
        // GET: Admin/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }
            // POST: Admin/Edit/5
            [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Admin/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Admin/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
