using Blogy.BusinessLayer.Abstract;
using Blogy.EntityLayer.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Blogy.WebUI.Areas.Writer.Controllers
{
    [Area("Writer")]
    public class BlogController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IArticleService _articleService;
        private readonly ICategoryService _categoryService;
        private readonly ICommentService _commentService;

        public BlogController(UserManager<AppUser> userManager, IArticleService articleService, ICategoryService categoryService, ICommentService commentService )
        {
            _userManager = userManager;
            _articleService = articleService;
            _categoryService = categoryService;
            _commentService = commentService;
        }

        public async Task<IActionResult> MyBlogList()
        {
            if (User?.Identity?.Name != null)
            {
                var user = await _userManager.FindByNameAsync(User.Identity.Name);
                //ViewBag.id = user.Id+ "" + user.Name + "" + user.Surname;

                var values = _articleService.TGetArticlesByWriter(user.Id);
                return View(values);
                // Kullanıcıyla ilgili işlemler
            }
            else
            {
                // User.Identity.Name null ise yapılacak işlemler (örn. hata mesajı gösterme)
                throw new ArgumentNullException("Kullanıcı adı boş olamaz");
            }
            
        }
        [HttpGet]
        public IActionResult CreateBlog() 
        {
            List<SelectListItem> values = (from x in _categoryService.TGetListAll()
                                           select new SelectListItem
                                           {
                                               Text = x.CategoryName,
                                               Value= x.CategoryId.ToString()
                                           }).ToList();
            ViewBag.v = values;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateBlog(Article article)
        {
            var user = await _userManager.FindByNameAsync(User.Identity?.Name);
            article.AppUserId = user.Id;
            article.WriterId = 3;
            article.CreatedDate = DateTime.Now;
            _articleService.TInsert(article);
            return RedirectToAction("MyBlogList");
        }
        public IActionResult DeleteBlog(int id)
        {
            _articleService.TDelete(id);
            return RedirectToAction("MyBloglist");
        }

        //Güncelleme işlemleri
        [HttpGet]
        public async Task<IActionResult> UpdateBlog(int id) 
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var article = _articleService.TGetById(id);

            //Başka yazarın bloğunu güncelleyemesin
            if (article == null || article.AppUserId != user.Id)
            return RedirectToAction("MyBlogList");

            LoadCategories(article.CategoryId);
            return View(article);

            
        }
        [HttpPost]
        public async Task<IActionResult> UpdateBlog(Article model)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var article = _articleService.TGetById(model.ArticleId);

            if (article == null || article.AppUserId != user.Id)
                return RedirectToAction("MyBlogList");

            article.Title = model.Title;
            article.CategoryId = model.CategoryId;
            article.CoverImageUrl = model.CoverImageUrl;
            article.Description = model.Description;
            
            
            _articleService.TUpdate(article);
            return RedirectToAction("MyBlogList");
        }
        private void LoadCategories(int? selectedId = null)
        {
            ViewBag.v = _categoryService.TGetListAll()
                .Select (x => new SelectListItem
                {
                    Text = x.CategoryName,
                    Value = x.CategoryId.ToString(),
                    Selected = x.CategoryId == selectedId
                }).ToList();
                
        }

        public async Task<IActionResult> BlogComments(int id)
        {
            var user = await _userManager.FindByNameAsync(User.Identity?.Name);
            var article = _articleService.TGetById(id);

            if (article == null || article.AppUserId != user.Id)
                return RedirectToAction("MyBlogList");

            var comments = _commentService.TGetListAll()
                .Where(x => x.ArticleId == id)
                .OrderByDescending(x => x.CommentDate)
                .ToList();
            ViewBag.Title = article.Title;
            ViewBag.ArticleId = id;

            return View(comments);
        }

        [HttpPost]
        public IActionResult AddComment(Comment comment)
        {
            comment.CommentDate = DateTime.Now;
            comment.Status = true;
            _commentService.TInsert(comment);
            return Redirect(Request.Headers["Referer"].ToString());
        }   
    }
}
