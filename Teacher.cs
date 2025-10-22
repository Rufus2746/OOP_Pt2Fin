using System.Globalization;

namespace pt2
{
   public class Teacher(string lastname, string name, string patronymic, DateTime date, string faculty, int experience, Positions post) : IPerson
   {
      public string LastName { get; } = lastname;
      public string Name { get; } = name;
      public string Patronymic { get; } = patronymic;
      public DateTime Date { get; } = date;
      public int Age
      {
         get
         {
            int age;
            DateTime today = DateTime.Today;
            age = today.Year - Date.Year;
            if (Date.AddYears(age) > today) age--;
            return age;
         }
      }
      public string Faculty { get; } = faculty;
      public int Experience { get; } = experience;
      public Positions Position { get; } = post;

      public static Teacher Parse(string str)
      {
         string[] splittedStr = str.Split(' ');

         string lastname = splittedStr[0];
         string name = splittedStr[1];
         string patronymic = splittedStr[2];
         DateTime date = DateTime.ParseExact(splittedStr[3], "dd.MM.yyyy", CultureInfo.InvariantCulture);
         string faculty = splittedStr[4];
         int experience = int.Parse(splittedStr[5]);
         Positions post = Enum.Parse<Positions>(splittedStr[6]);

         return new Teacher(lastname, name, patronymic, date, faculty, experience, post);
      }

      public override string ToString()
      {
         return $"{LastName,-16} {Name,-16} {Patronymic,-16} {Date:dd'/'MM'/'yyyy} {Age,-8} {Faculty,-12} {Experience,-8} {Position,-12}";
      }

   }
   public enum Positions
   {
      Ассистент = 1,
      Старший_Преподаватель,
      Доцент,
      Профессор
   }
}