using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using E_BANK.Models;
using System.Data.Entity;
using E_BANK.Database;
using System.Net;
using System.Web.Script.Serialization;

namespace E_BANK.Controllers
{
    public class UserController : Controller
    {
        E_Bank_DBEntities1 edbe = new E_Bank_DBEntities1();
        // GET: User
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult AccountDetails()

        {
            var c = Convert.ToInt32(Session["UserId"]);
            var query = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
            ViewBag.Name = query.FirstName;
            int r = Convert.ToInt32(Session["UserId"]);
            
            return View(edbe.tb_Account.Where(a => a.UserID == r).ToList());

        }
        public ActionResult BeneficiaryDetails()
        {
            var c = Convert.ToInt32(Session["UserId"]);
            var query = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
            ViewBag.Name = query.FirstName;
            int r = Convert.ToInt32(Session["UserId"]);
            
            return View(edbe.tb_Beneficiary.Where(a => a.CustomerID == r).ToList());
        }

        public ActionResult TransactionHistory()
        {
            var c = Convert.ToInt32(Session["UserId"]);
            var query = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
            ViewBag.Name = query.FirstName;
            int r = Convert.ToInt32(Session["UserId"]);
            
            return View(edbe.tb_Transaction.Where(a => a.CustomerID == r).ToList());
        }

        public ActionResult Profile()

        {
            var c = Convert.ToInt32(Session["UserId"]);
            var query = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
            ViewBag.Name = query.FirstName;
            int r = Convert.ToInt32(Session["UserId"]);

            return View(edbe.tb_Customer.Where(a => a.UserId == r).ToList());

        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            Session.RemoveAll();
            return RedirectToAction("Login", "Site");
        }

        public ActionResult ChangePassword()
        {
            var c = Convert.ToInt32(Session["UserId"]);
            var s = edbe.tb_Customer.Find(c);
            return View(s);
        }
        // POST:Admin: Change Password
        [HttpPost]
        public ActionResult ChangePassword(tb_Customer reg, string NewPassword, string ConfirmPassword)
        {
            if (NewPassword == ConfirmPassword)
            {
                reg.Password = NewPassword;
                edbe.Entry(reg).State = EntityState.Modified;
                edbe.SaveChanges();
                ViewBag.Message = "Password Changed Sucessfully";
                return View();
            }
            else
            {
                ViewBag.Message = "Invalid";
            }
            return View();
        }
        public ActionResult Home()
        {
            var c = Convert.ToInt32(Session["UserId"]);
            var query = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
            ViewBag.Name = query.FirstName;
            return View();
        }

        // GET: User/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: User/Create
        public ActionResult Create()
        {

            var AccountTypeList = (from AccountType in edbe.AccountTypes
                                   select new SelectListItem()
                                   {
                                       Text = AccountType.AccountTypeName,
                                       Value = AccountType.AccountTypeId.ToString(),
                                   }).ToList();

            AccountTypeList.Insert(0, new SelectListItem()
            {
                Text = "----Select----",
                Value = string.Empty
            });

            ViewBag.AccountType = AccountTypeList;
            return View();

        }

        // POST: User/Create
        [HttpPost]
        public ActionResult Create(tb_Account ac)
        {
            try
            {
                var c = Convert.ToInt32(Session["UserId"]);
                var query = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
                ViewBag.Name = query.FirstName;

                using (E_Bank_DBEntities1 eb = new E_Bank_DBEntities1())
                {
                    var AccountTypeList = (from AccountType in edbe.AccountTypes
                                           select new SelectListItem()
                                           {
                                               Text = AccountType.AccountTypeName,
                                               Value = AccountType.AccountTypeId.ToString(),
                                           }).ToList();

                    AccountTypeList.Insert(0, new SelectListItem()
                    {
                        Text = "----Select----",
                        Value = string.Empty
                    });
                    ac.AccountStatus = "InActive";
                    ViewBag.AccountType = AccountTypeList;                   
                    ac.UserID = Convert.ToInt32(c);
                    eb.tb_Account.Add(ac);
                    eb.SaveChanges();
                    ViewBag.Message = "Successfully Saved!";
                    return RedirectToAction("AccountDetails");
                }
            
            }
            catch(Exception ex)
            {
                return View(ex);
            }
        }
        public ActionResult AddBeneficiary()
        {
            return View();
        }

        // POST: User/Create
        [HttpPost]
        public ActionResult AddBeneficiary(tb_Beneficiary ac)
        {
            try
            {
                var c = Convert.ToInt32(Session["UserId"]);
                var query = edbe.tb_Customer.Where(a => a.UserId == c).FirstOrDefault();
                ViewBag.Name = query.FirstName;

                // TODO: Add insert logic here
                ac.CustomerID = Convert.ToInt32(c);
                edbe.tb_Beneficiary.Add(ac);
                edbe.SaveChanges();
                ViewBag.Message = "Successfully Saved!";
                return RedirectToAction("BeneficiaryDetails");
            }
            catch(Exception ex)
            {
                return View(ex);
            }
        }

        // GET: User/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: User/Edit/5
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

        public ActionResult AmountTransfer()
        {
            return View();
        }

        // POST: User/Edit/5
        [HttpPost]
        public ActionResult AmountTransfer(tb_Transaction ts)
        {
            
            try
            {
                using (E_Bank_DBEntities1 eb = new E_Bank_DBEntities1())
                {
                    eb.tb_Transaction.Add(ts);
                    eb.SaveChanges();
                    ViewBag.Message = "Successfully Transfer!";


                    return View();
                }
            }
            catch
            {
                return View();
            }
        }
        [HttpPost]
        public ActionResult Converts(Rate rate) 
        {
            string url = string.Format("http://rate-exchange.appspot.com/currency?from={0}&to={1}");


            //string url = string.Format("http://rate-exchange.appspot.com/currency?from={0}&to={1}", ddlFrom.SelectedItem.Value, ddlTo.SelectedItem.Value);
            WebClient client = new WebClient();
                string rates = client.DownloadString(url);
                //Rate rate = new JavaScriptSerializer().Deserialize<Rate>(rates);
                //double converted_amount = Rate.rate * rate.rate;
            //string message = ddlFrom.SelectedItem.Value + ": " + amount + "\\n";
            //message += ddlTo.SelectedItem.Value + ": " + converted_amount + "\\n";
            //message += "Rate: 1 " + ddlFrom.SelectedItem.Value + " = " + rate.rate + " " + ddlTo.SelectedItem.Value;
            //ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + message + "');", true);
            //}
            //else
            //{
            //    //ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Invalid amount value.');", true);
            //}
            return View();
        }






        // GET: User/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: User/Delete/5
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
