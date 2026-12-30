using System;

namespace TeamProject
{
    class Edition
    {
        protected string name;
        protected DateTime releaseDate;
        protected int circulation;

        public Edition(string name, DateTime releaseDate, int circulation)
        {
            this.name = name;
            this.releaseDate = releaseDate;
            Circulation = circulation;
        }

        public Edition()
        {
            name = "Издание";
            releaseDate = new DateTime(2025, 1, 1);
            circulation = 1000;
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public DateTime ReleaseDate
        {
            get { return releaseDate; }
            set { releaseDate = value; }
        }

        public int Circulation
        {
            get { return circulation; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Тираж не может быть отрицательным. Допустимые значения: 0 и больше.");
                }
                circulation = value;
            }
        }

        public virtual object DeepCopy()
        {
            return new Edition(name, releaseDate, circulation);
        }

        public override bool Equals(object obj)
        {
            Edition edition = obj as Edition;
            if (edition == null)
            {
                return false;
            }
            return name == edition.name && releaseDate == edition.releaseDate && circulation == edition.circulation;
        }

        public static bool operator ==(Edition e1, Edition e2)
        {
            if (ReferenceEquals(e1, e2))
            {
                return true;
            }
            if (ReferenceEquals(e1, null) || ReferenceEquals(e2, null))
            {
                return false;
            }
            return e1.Equals(e2);
        }

        public static bool operator !=(Edition e1, Edition e2)
        {
            return !(e1 == e2);
        }

        public override int GetHashCode()
        {
            return name.GetHashCode() ^ releaseDate.GetHashCode() ^ circulation.GetHashCode();
        }

        public override string ToString()
        {
            return "Название: " + name + ", дата выхода: " + releaseDate.ToShortDateString() + ", тираж: " + circulation;
        }
    }
}
