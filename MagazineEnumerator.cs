using System.Collections;

namespace TeamProject
{
    class MagazineEnumerator : IEnumerator
    {
        private ArrayList articles;
        private ArrayList editors;
        private int position = -1;

        public MagazineEnumerator(ArrayList articles, ArrayList editors)
        {
            this.articles = articles;
            this.editors = editors;
        }

        public bool MoveNext()
        {
            while (position < articles.Count - 1)
            {
                position++;
                Article article = (Article)articles[position];
                if (!editors.Contains(article.Author))
                {
                    return true;
                }
            }
            return false;
        }

        public void Reset()
        {
            position = -1;
        }

        public object Current
        {
            get { return articles[position]; }
        }
    }
}
