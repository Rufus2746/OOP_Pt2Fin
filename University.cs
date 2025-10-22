namespace pt2
{
   public class University : IUniversity
   {
      public IEnumerable<IPerson> Persons => _people.OrderBy((person) => person.LastName);

      public IEnumerable<Student> Students =>
          from person in Persons
          where person is Student
          select person as Student;

      public IEnumerable<Teacher> Teachers =>
          from person in Persons
          where person is Teacher
          select person as Teacher;

      public void Add(IPerson person)
      {
         _people.Add(person);
      }
      public void Remove(IPerson person)
      {
         _people.Remove(person);
      }

      public IEnumerable<IPerson> FindByLastName(string lastName) =>
          from person in Persons
          where person.LastName == lastName
          select person;
      public IEnumerable<Student> FindByAvrPoint(float avrPoint) =>
          from student in Students
          where student.AvrPoint >= avrPoint
          orderby student.AvrPoint descending
          select student;

      private readonly List<IPerson> _people = [];
   }
}