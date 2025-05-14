using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriEnergy.Models;

namespace FireBasics.Controllers
{
    public class UserController : Controller
    {
        private readonly AgriEnergyContext _context;

        public UserController(AgriEnergyContext context)
        {
            _context = context;
        }

        // GET: User/Index
       public async Task<IActionResult> Index()
{
    var userRole = HttpContext.Session.GetString("Role");
    
    if (string.IsNullOrEmpty(userRole) || !userRole.Equals("EMPLOYEE", StringComparison.OrdinalIgnoreCase))
    {
        return RedirectToAction("Index", "Unauthorized");
    }

    var users = await _context.Users.ToListAsync();
    return View(users);
}

        public IActionResult Profile()
{
    var firebaseUid = HttpContext.Session.GetString("FirebaseUid");

    if (string.IsNullOrEmpty(firebaseUid))
    {
        return RedirectToAction("Signin", "Auth");
    }

    var user = _context.Users.FirstOrDefault(u => u.FirebaseUid == firebaseUid && u.Role == "Farmer");

    if (user == null)
    {
        return Unauthorized();
    }

    var products = _context.Products
                           .Where(p => p.FarmerId == user.UserId)
                           .ToList();

    ViewBag.Farmer = user;
    return View(products);
}


        // GET: User/UserList
        public async Task<IActionResult> UserList()
        {
            var userRole = HttpContext.Session.GetString("Role");
            if (userRole.Equals("EMPLOYEE"))
            {
                var users = await _context.Users.ToListAsync();
                return View(users);
            }
            else
            {
                return RedirectToAction("Index", "Unauthorized");
            }
        }

        // POST: User/ChangeRole
        [HttpPost]
        public async Task<IActionResult> ChangeRole(int id, string role)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            user.Role = role;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(UserList));
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }
    }
}
