using System;
using System.Collections;


namespace TeamProject
{
    class Magazine : Edition, IRateAndCopy, IEnumerable
    {
        private Frequency frequency;
        private ArrayList editors;
        private ArrayList articles;

        public Magazine(string name, Frequency frequency, DateTime releaseDate, int circulation) : base(name, releaseDate, circulation)
        {
            this.frequency = frequency;
            editors = new ArrayList();
            articles = new ArrayList();
        }

        public Magazine() : base()
        {
            name = "Журнал";
            frequency = Frequency.Monthly;
            editors = new ArrayList();
            articles = new ArrayList();
        }

        public Frequency Frequency
        {
            get { return frequency; }
            set { frequency = value; }
        }

        public ArrayList Articles
        {
            get { return articles; }
            set { articles = value; }
        }

        public ArrayList Editors
        {
            get { return editors; }
            set { editors = value; }
        }

        public double AverageRating
        {
            get
            {
                if (articles.Count == 0)
                {
                    return 0;
                }
                double sum = 0;
                for (int i = 0; i < articles.Count; i++)
                {
                    Article article = (Article)articles[i];
                    sum = sum + article.Rating;
                }
                return sum / articles.Count;
            }
        }

        public double Rating
        {
            get { return AverageRating; }
        }

        public Edition Edition
        {
            get { return new Edition(name, releaseDate, circulation); }
            set
            {
                name = value.Name;
                releaseDate = value.ReleaseDate;
                circulation = value.Circulation;
            }
        }

        public void AddArticles(params Article[] newArticles)
        {
            for (int i = 0; i < newArticles.Length; i++)
            {
                articles.Add(newArticles[i]);
            }
        }

        public void AddEditors(params Person[] newEditors)
        {
            for (int i = 0; i < newEditors.Length; i++)
            {
                editors.Add(newEditors[i]);
            }
        }

        public override object DeepCopy()
        {
            Magazine copy = new Magazine(name, frequency, releaseDate, circulation);
            for (int i = 0; i < articles.Count; i++)
            {
                Article article = (Article)articles[i];
                copy.articles.Add(article.DeepCopy());
            }
            for (int i = 0; i < editors.Count; i++)
            {
                Person editor = (Person)editors[i];
                copy.editors.Add(editor.DeepCopy());
            }
            return copy;
        }

        public IEnumerable GetArticlesWithRating(double rating)
        {
            for (int i = 0; i < articles.Count; i++)
            {
                Article article = (Article)articles[i];
                if (article.Rating > rating)
                {
                    yield return article;
                }
            }
        }

        public IEnumerable GetArticlesWithString(string str)
        {
            for (int i = 0; i < articles.Count; i++)
            {
                Article article = (Article)articles[i];
                if (article.Title.Contains(str))
                {
                    yield return article;
                }
            }
        }

        public IEnumerator GetEnumerator()
        {
            return new MagazineEnumerator(articles, editors);
        }

        public IEnumerable GetArticlesByEditors()
        {
            for (int i = 0; i < articles.Count; i++)
            {
                Article article = (Article)articles[i];
                if (editors.Contains(article.Author))
                {
                    yield return article;
                }
            }
        }

        public IEnumerable GetEditorsWithoutArticles()
        {
            for (int i = 0; i < editors.Count; i++)
            {
                Person editor = (Person)editors[i];
                bool hasArticle = false;
                for (int j = 0; j < articles.Count; j++)
                {
                    Article article = (Article)articles[j];
                    if (article.Author == editor)
                    {
                        hasArticle = true;
                        break;
                    }
                }
                if (!hasArticle)
                {
                    yield return editor;
                }
            }
        }

        public override string ToString()
        {
            string result = "Название: " + name + ", периодичность: " + frequency +
                ", дата выхода: " + releaseDate.ToShortDateString() + ", тираж: " + circulation + "\nСтатьи:";
            foreach (Article article in articles)
            {
                result = result + "\n" + article.ToString();
            }
            result = result + "\nРедакторы:";
            foreach (Person editor in editors)
            {
                result = result + "\n" + editor.ToString();
            }
            return result;
        }

        public virtual string ToShortString()
        {
            return "Название: " + name + ", периодичность: " + frequency +
                ", дата выхода: " + releaseDate.ToShortDateString() + ", тираж: " + circulation +
                ", средний рейтинг: " + AverageRating.ToString("F2");
        }
    }
}
