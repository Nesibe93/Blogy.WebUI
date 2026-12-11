using Blogy.BusinessLayer.Abstract;
using Blogy.EntityLayer.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Blogy.WebUI.ViewComponents.BlogDetailsViewComponents
{
    public class _BlogDetailByWriterInfoComponentPartial : ViewComponent
    {
        private readonly IArticleService _articleService;
        private readonly UserManager<AppUser> _userManager;

        public _BlogDetailByWriterInfoComponentPartial(IArticleService articleService, UserManager<AppUser> userManager)
        {
            _articleService = articleService;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync(int id)
        {
            // 1) Blogu bul
            var article = _articleService.TGetById(id);
            if (article == null)
                return Content("");

            // 2) Blogu yazan kullanıcıyı bul
            var user = await _userManager.FindByIdAsync(article.AppUserId.ToString());
            if (user == null)
                return Content("");

            // 3) Kullanıcıyı View'a gönder
            return View(user);
        }
    }
}