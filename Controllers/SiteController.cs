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
    public class SiteController : Controller
    {
        E_Bank_DBEntities1 edbe = new E_Bank_DBEntities1();
        // GET: Site
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult AboutUs()
        {
            return View();
        }

        public ActionResult ContactUs()
        {
            return View();
        }

        // GET: Site/Details/5
        public ActionResult Details()
        {
            return View();
        }
        public ActionResult Login()
        {
            Session.Clear();
            Session.RemoveAll();
            Session.Abandon();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(tb_Customer cust, tb_LoginDetails ld)
        {
            var log = edbe.tb_Customer.Where(a => a.Username == cust.Username).ToArray();
            if (log.Any(l => l.Username == cust.Username && l.Password == cust.Password && l.RoleId == 1))//Check Admin
            {
                Session["UserId"] = log[0].UserId.ToString();
                Session["FirstName"] = log[0].FirstName.ToString();
                Session["RoleId"] = log[0].RoleId.ToString();
                return RedirectToAction("Home", "Admin");
            }
            else if (log.Any(l => l.Username == cust.Username && l.Password == cust.Password && l.RoleId == 2 && l.Status == "Active" ))//Check user
            {
                Session["UserId"] = log[0].UserId.ToString();
                Session["Name"] = log[0].FirstName.ToString();
                Session["RoleId"] = log[0].RoleId.ToString();
                int regid = Convert.ToInt32(Session["UserId"]);
                var logdet = edbe.tb_LoginDetails.Where(u => u.Uid == regid).FirstOrDefault();
                if (logdet == null)
                {
                    int c = 0;

                    var date = System.DateTime.Today.ToShortDateString();
                    ld.LastLoginDate = DateTime.Parse(date);
                    ld.Uid = regid;
                    var time = DateTime.Now.ToShortTimeString();
                    ld.LastLoginTime = time.ToString();
                    ld.TotalLogin = c + 1;
                    edbe.tb_LoginDetails.Add(ld);
                    edbe.SaveChanges();
                    return RedirectToAction("Home", "User");
                }
                else
                {

                    int c = Convert.ToInt32(logdet.TotalLogin);
                    var date = System.DateTime.Today.ToShortDateString();
                    logdet.LastLoginDate = DateTime.Parse(date);

                    var time = DateTime.Now.ToShortTimeString();
                    logdet.LastLoginTime = time;
                    logdet.TotalLogin = c + 1;
                    edbe.Entry(logdet).State = EntityState.Modified;
                    edbe.SaveChanges();
                    return RedirectToAction("Home", "User");
                }


            }
            else
            {
                ModelState.AddModelError("", "Not an Autherized user..");
            }
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.RemoveAll();
            Session.Abandon();
            return RedirectToAction("Login", "Site");
        }

        // GET: Site/Create
        public ActionResult Create()
        {
            ViewBag.Designation = new SelectList(edbe.tb_Roles, "RoleId", "RoleName");
            return View();
        }

        // POST: Site/Create
        [HttpPost]
        public ActionResult Create(tb_Customer reg)
        {
            try
            {
                // TODO: Add insert logic here


                ViewBag.Designation = new SelectList(edbe.tb_Roles, "RoleId", "RoleName");
                reg.RoleId = 2;
                reg.Status = "InActive";
                edbe.tb_Customer.Add(reg);
                edbe.SaveChanges();
                ViewBag.Message = "Registration Sucessfully";
                return RedirectToAction("Login", "Site");



                ////return RedirectToAction("Login", "Site");
                //return View();
            }
            catch
            {
                return View();
            }
        }
        // GET: Site/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Site/Edit/5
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

        // GET: Site/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Site/Delete/5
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
