using GymManagement.DAL.Repositorities.Classes;
using GymManagement.DAL.Repositorities.Interfaces;
using GymMangement.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymMangement.Controllers
{
    public class PlansController : Controller
    {
        // private readonly GymDbContext dbcontext;
        private readonly IplaneRepository PlanRepository ;

        public PlansController(IplaneRepository PlanRepository)
        {
            this.PlanRepository = PlanRepository;
        }

        //index Action 
        // get base url/ plans / index -> Listing all Plans
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await PlanRepository.GetAllAsync(ct: ct);
            return View(plans);
        }


        //Details Action 
        // get base url/ plans / Details /1

        public async Task<IActionResult> Details(int id ,CancellationToken ct) 
        {
            var plan = await PlanRepository.GetbyIdAsync( id , ct);
            if (plan is null)
               return RedirectToAction(nameof(Index));
            else
                return View(plan);
        }


    }
}
