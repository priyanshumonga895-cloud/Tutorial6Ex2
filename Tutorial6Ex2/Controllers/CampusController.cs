using Microsoft.AspNetCore.Mvc;

namespace Tutorial6Ex2.Controllers
{
    public class CampusController : Controller
    {
        // GET: Campus/Overview
        public string Overview()
        {
            return "This page provides an overview of our campus facilities, services, and student environment.";
        }

        // GET: Campus/Locations
        public string Locations()
        {
            return "Our campuses are located in Sydney CBD, Parramatta, and Melbourne City. Each campus offers modern classrooms and student services.";
        }
    }
}
