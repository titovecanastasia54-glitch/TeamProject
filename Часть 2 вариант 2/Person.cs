using System;

namespace TeamProject
{
    class Person
    {
        private string name;
        private string surname;
        private DateTime birthDate;

        public Person(string name, string surname, DateTime birthDate)
        {
            this.name = name;
            this.surname = surname;
            this.birthDate = birthDate;
        }

        public Person()
        {
            name = "Имя";
            surname = "Фамилия";
            birthDate = new DateTime(2000, 1, 1);
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Surname
        {
            get { return surname; }
            set { surname = value; }
        }

        public DateTime BirthDate
        {
            get { return birthDate; }
            set { birthDate = value; }
        }

        public int Year
        {
            get { return birthDate.Year; }
            set { birthDate = new DateTime(value, birthDate.Month, birthDate.Day); }
        }

        public override bool Equals(object obj)
        {
            Person person = obj as Person;
            if (person == null)
            {
                return false;
            }
            return name == person.name && surname == person.surname && birthDate == person.birthDate;
        }

        public static bool operator ==(Person p1, Person p2)
        {
            if (ReferenceEquals(p1, p2))
            {
                return true;
            }
            if (ReferenceEquals(p1, null) || ReferenceEquals(p2, null))
            {
                return false;
            }
            return p1.Equals(p2);
        }

        public static bool operator !=(Person p1, Person p2)
        {
            return !(p1 == p2);
        }

        public override int GetHashCode()
        {
            return name.GetHashCode() ^ surname.GetHashCode() ^ birthDate.GetHashCode();
        }

        public virtual object DeepCopy()
        {
            return new Person(name, surname, birthDate);
        }

        public override string ToString()
        {
            return name + " " + surname + ", дата рождения " + birthDate.ToShortDateString();
        }

        public virtual string ToShortString()
        {
            return name + " " + surname;
        }
    }
}
