using codefirst.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace codefirst.Controllers
{
    public class UserController : Controller
    {
        private appdbcontext db=new appdbcontext();
        public ActionResult Index()
        {
            return View(db.users.ToList());
        }

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(User users)
        {
            if(ModelState.IsValid)
            {
                db.users.Add(users);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(users);
        }
        public ActionResult Details(int id)
        {
            var user=db.users.Find(id);
            if(user==null)
            {
                return HttpNotFound();
            }
            return View(user);
        }

        public ActionResult Edit(int id)
        {
            var user = db.users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }
        [HttpPost]
        public ActionResult Edit(User users)
        { 
            if(ModelState.IsValid)
            {
                db.Entry(users).State=System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(users);
        }
        public ActionResult Delete(int id)
        {
            var users = db.users.Find(id);
            if(users==null)
            {
                return HttpNotFound();
            }
            return View(users);
        }
        [HttpPost,ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var user= db.users.Find(id);
            if(user==null)
            {
                return HttpNotFound();
            }
            db.users.Remove(user);
            db.SaveChanges();
            return RedirectToAction("Index");

        }
       
        
    }
}