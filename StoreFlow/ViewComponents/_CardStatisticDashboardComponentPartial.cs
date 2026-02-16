using Microsoft.AspNetCore.Mvc;

namespace StoreFlow.ViewComponents
{
    public class _CardStatisticDashboardComponentPartial:ViewComponent
    {
         public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
