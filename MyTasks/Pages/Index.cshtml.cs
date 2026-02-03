using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyTasks.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IUtilisateurSvc _utilisateurSvc;
        public IndexModel(IUtilisateurSvc utilisateurSvc)
        {
            _utilisateurSvc = utilisateurSvc;
        }
        public void OnGet()
        {

        }
    }
}
