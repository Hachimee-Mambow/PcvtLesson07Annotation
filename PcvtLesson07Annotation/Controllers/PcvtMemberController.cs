using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PcvtLesson07Annotation.Models;

namespace PcvtLesson07Annotation.Controllers
{
    public class PcvtMemberController : Controller
    {
        private static List<PcvtMember> pcvtMembers = new List<PcvtMember>();
        // GET: PcvtMemberController
        public ActionResult Index()
        {
            return View(pcvtMembers);
        }

        // GET: PcvtMemberController/Details/5
        public ActionResult Details(int id)
        {
            var pcvtMember = pcvtMembers.FirstOrDefault(x => x.Id == id);
            if (pcvtMember == null)
            {
                return NotFound();
            }
            return View(pcvtMember);
        }

        // GET: PcvtMemberController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PcvtMemberController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PcvtMember pcvtMember)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(pcvtMember);
                }
               
                pcvtMembers.Add(pcvtMember);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PcvtMemberController/Edit/5
        public ActionResult Edit(int id)
        {
            var pcvtMember = pcvtMembers.FirstOrDefault((x) => x.Id == id);
            if (pcvtMember == null) 
            {
                return NotFound();
            }
            return View(pcvtMember);
        }

        // POST: PcvtMemberController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, PcvtMember pcvtMember)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var Member = pcvtMembers.FirstOrDefault(x => x.Id == id);
                    if (Member != null)
                    {
                        Member.PcvtUserName = pcvtMember.PcvtUserName;
                        Member.PcvtPassword = pcvtMember.PcvtPassword;
                        Member.PcvtEmail = pcvtMember.PcvtEmail;
                        Member.PcvtPhone = pcvtMember.PcvtPhone;
                    }
                    return RedirectToAction("Index");
                }
                return View(pcvtMember);

            }
            catch
            {
                return View(pcvtMember);
            }
        }

        // GET: PcvtMemberController/Delete/5
        public ActionResult Delete(int id)
        {
            var pcvtMember = pcvtMembers.FirstOrDefault(x =>x.Id == id);
            if (pcvtMember == null)
            {
                return NotFound();
            }    
            return View(pcvtMember);
        }

        // POST: PcvtMemberController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                var pcvtMember = pcvtMembers.FirstOrDefault(x => x.Id == id);
                if (pcvtMember != null)
                {
                    pcvtMembers.Remove(pcvtMember);
                }    
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
