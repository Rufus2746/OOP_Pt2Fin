namespace pt2
{
   public interface IPerson
   {
      string Name { get; }
      string Patronymic { get; }
      string LastName { get; }
      DateTime Date { get; }
      int Age { get; }
   }
}