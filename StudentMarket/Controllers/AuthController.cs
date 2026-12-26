using Microsoft.AspNetCore.Mvc;
using StudentMarket.Data;
using StudentMarket.Models;
using System.Security.Claims;

namespace StudentMarket.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
          
        }
    }
}