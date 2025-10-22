using System.Globalization;

namespace pt2
{
   public class Student(
      string lastName,
      string name,
      string patronymic,
      DateTime date,
      int course,
      string group,
      float avrPoint
      ): IPerson
   {
      public string LastName { get; } = lastName;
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
      public int Course { get; } = course;
      public string Group { get; } = group;
      public float AvrPoint { get; } = avrPoint;

      public static Student Parse(string str)
      {
         string[] splittedStr = str.Split(' ');

         string lastname = splittedStr[0];
         string name = splittedStr[1];
         string patronymic = splittedStr[2];
         DateTime date = DateTime.ParseExact(splittedStr[3], "dd.MM.yyyy", CultureInfo.InvariantCulture);
         int course = int.Parse(splittedStr[4]);
         string group = splittedStr[5];
         float avrPoint = float.Parse(splittedStr[6]);

         return new Student(lastname, name, patronymic, date, course, group, avrPoint);
      }

      public override string ToString()
      {
         return $"{LastName,-16} {Name,-16} {Patronymic,-16} {Date:dd'/'MM'/'yyyy} {Age,-8} {Course,-10} {Group,-10} {AvrPoint,-10}";
      }
   }
}