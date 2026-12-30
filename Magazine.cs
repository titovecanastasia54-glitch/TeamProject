using System;

namespace TeamProject
{
    class Magazine
    {
        private string name;
        private Frequency frequency;
        private DateTime releaseDate;
        private int circulation;
        private Article[] articles;

        public Magazine(string name, Frequency frequency, DateTime releaseDate, int circulation)
        {
            this.name = name;
            this.frequency = frequency;
            this.releaseDate = releaseDate;
            this.circulation = circulation;
            articles = new Article[0];
        }

        public Magazine()
        {
            name = "Журнал";
            frequency = Frequency.Monthly;
            releaseDate = new DateTime(2025, 1, 1);
            circulation = 1000;
            articles = new Article[0];
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public Frequency Frequency
        {
            get { return frequency; }
            set { frequency = value; }
        }

        public DateTime ReleaseDate
        {
            get { return releaseDate; }
            set { releaseDate = value; }
        }

        public int Circulation
        {
            get { return circulation; }
            set { circulation = value; }
        }

        public Article[] Articles
        {
            get { return articles; }
            set { articles = value; }
        }

        public double AverageRating
        {
            get
            {
                if (articles.Length == 0)
                {
                    return 0;
                }
                double sum = 0;
                for (int i = 0; i < articles.Length; i++)
                {
                    sum = sum + articles[i].Rating;
                }
                return sum / articles.Length;
            }
        }

        public bool this[Frequency frequency]
        {
            get { return this.frequency == frequency; }
        }

        public void AddArticles(params Article[] newArticles)
        {
            Article[] temp = new Article[articles.Length + newArticles.Length];
            for (int i = 0; i < articles.Length; i++)
            {
                temp[i] = articles[i];
            }
            for (int i = 0; i < newArticles.Length; i++)
            {
                temp[articles.Length + i] = newArticles[i];
            }
            articles = temp;
        }

        public override string ToString()
        {
            string result = "Название: " + name + ", периодичность: " + frequency +
                ", дата выхода: " + releaseDate.ToShortDateString() + ", тираж: " + circulation + "\nСтатьи:";
            foreach (Article article in articles)
            {
                result = result + "\n" + article.ToString();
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
