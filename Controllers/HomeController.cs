using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVCApp.Models;
using MVCApp.Repository;

namespace MVCApp.Controllers
{
    
    public class HomeController : Controller
    {
       
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly Iproductinterface _productinterface;
        public HomeController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, Iproductinterface productinterface)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _productinterface = productinterface;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost("action")]
        public async Task<ActionResult> creatuser(Loginpage loginpage)
        {
            if (!await _roleManager.RoleExistsAsync(loginpage.role))
            {
                await _roleManager.CreateAsync(new IdentityRole(loginpage.role));
            }

            var user = new IdentityUser
            {
                UserName = loginpage.username,
                Email = loginpage.username
            };

            var creatinguser = await _userManager.CreateAsync(user, loginpage.password);

            if (creatinguser.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, loginpage.role);
                return RedirectToAction("Logins", "Home");
            }
            return Content("Error");
        }

        [HttpGet("[action]")]
        public IActionResult Logins()
        {
            return View();
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> createproduct(Produtclass product)
        {
            var productcreate = await _productinterface.creteproduct(product);
            return RedirectToAction("productcrudview", "Home"); 
        }

        [HttpPost("{Id}")]
        public async Task<IActionResult> deleteproduct(int Id)
        {
            var productdelete = await _productinterface.deleteproduct(Id);
            return RedirectToAction("productcrudview");
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> productcrudview()
        {
            var productall = await _productinterface.getallproduct();
            return View(productall);
        }

        [HttpGet("[action]")]
        public IActionResult Productcrud()
        {
            return View();
        }
    }
}
