using Blogy.EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blogy.DataAccessLayer.Abstract
{
    public interface IArticleDal : IGenericDal<Article>
    {
        // Makaleyi yazarıyla beraber getirmek için yazılan metod
        List<Article> GetArticleWithWriter();
        Writer GetWriterInfoByArticleWriter(int id);
        List<Article> GetArticlesByWriter(int id);
        List<Article> GetArticlesByWriterAndCategory(int id);
        List<Article> GetArticleFilterList(string search);
    }
}
