using GymMangement.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymMangement.Controllers
{
    public class PlansController : Controller
    {
        private readonly GymDbContext dbcontext;
        public PlansController()
        {
            dbcontext = new GymDbContext();
        }
        //index Action 
        // get base url/ plans / index -> Listing all Plans
        public async Task<IActionResult> Index()
        {
            var plans = await dbcontext.plans.ToListAsync();
            return View(plans);
        }


        //Details Action 
        // get base url/ plans / Details /1

        public async Task<IActionResult> Details(int id) 
        {
            var plan = await dbcontext.plans.FindAsync(id);
            if(plan is null)
               return RedirectToAction(nameof(Index));
            else
                return View(plan);
        }


    }
}
