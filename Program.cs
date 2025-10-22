using System;
using System.Globalization;

namespace pt2
{
   internal class Program
   {
      static void Main()
      {
         Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
         Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
         String studentsFP = "C:/Users/rufus/Desktop/Repositories/C#/OOP/Pt2/Pt2/!students.txt";
         String teachersFP = "C:/Users/rufus/Desktop/Repositories/C#/OOP/Pt2/Pt2/!teachers.txt";
         University university = new();
         int counter = 0;
         while (true)
         {
            PrintMenu();
            var cmd = Console.ReadLine();
            switch (cmd)
            {
               case ("1"):
                  using (StreamReader studentReader = new(studentsFP))
                  using (StreamReader teacherReader = new(teachersFP))
                  {
                     string? info;

                     while ((info = studentReader.ReadLine()) != null)
                     {
                        university.Add(Student.Parse(info));
                     }

                     while ((info = teacherReader.ReadLine()) != null)
                     {
                        university.Add(Teacher.Parse(info));
                     }
                  }
                  break;

               case ("2"):
                  if (university.Persons.Any())
                  {
                     PrintHeader(true);
                     foreach (IPerson person in university.Students) Console.WriteLine(person);
                     PrintHeader(false);
                     foreach (IPerson person in university.Teachers) Console.WriteLine(person);
                  }
                  else
                     Console.WriteLine("Список людей пуст");
                  break;

               case ("3"):
                  Console.WriteLine("Введите фамилию:");
                  string lastName = Console.ReadLine()!;
                  counter = 0;
                  foreach (IPerson person in university.FindByLastName(lastName))
                  {
                     Console.WriteLine(person);
                     counter++;
                  }
                  if (counter == 0) Console.WriteLine($"Человека с фамилией {lastName} найдено не было");
                  break;

               case ("4"):
                  Console.WriteLine("Введите средний балл: ");
                  String avrPoint = Console.ReadLine()!;
                  avrPoint = avrPoint.Replace(",", ".");
                  counter = 0;
                  foreach (var person in university.FindByAvrPoint(float.Parse(avrPoint)))
                  {
                     PrintHeader(true);
                     Console.WriteLine(person);
                     counter++;
                  }
                  if (counter == 0) Console.WriteLine($"Человека с ретингом {float.Parse(avrPoint)} и выше найдено не было");
                  break;

               case ("5"):
                  Console.WriteLine("Ввeдите фамилию: ");
                  lastName = Console.ReadLine()!;
                  counter = 0;
                  foreach (var person in university.FindByLastName(lastName))
                  {
                     Console.Write($"{counter + 1}) ");
                     Console.WriteLine(person);
                     counter++;
                  }

                  if (counter == 0) Console.WriteLine($"Человека с фамилией {lastName} найдено не было");

                  Console.WriteLine("Выберете номер, который будет удалён");
                  int personNum = int.Parse(Console.ReadLine()!);
                  if (personNum == -1)break;
                  else
                  {
                     university.Remove((from person in university.Persons
                                        where person.LastName == lastName
                                        orderby person.LastName
                                        select person).ElementAt(personNum - 1));
                     Console.WriteLine("Пользователь успешно удален!");
                  }
                     break;

               case ("6"):
                  return;

               default:
                  Console.WriteLine("Неверная команда");
                  break;
            }
         }
      }

      static void PrintHeader(bool student)
      {
         Console.WriteLine();
         Console.WriteLine(
             $"{"Фамилия",-16}" +
             $"{"Имя",-16}" +
             $"{"Отчество",-16}" +
             $"{"Дата рождения",-15}" +
             $"{"Возраст",-8}" +
             (student
                 ? $"{"Курс",-10}{"Группа",-10}{"Рейтинг",-10}"
                 : $"{"Факультет",-12}{"Опыт",-8}{"Должность",-12}"
             )
         );

      }
      static void PrintMenu()
      {
         Console.WriteLine("\nВыберите команду:");
         Console.WriteLine("[1] - Ввод всей информации из файла");
         Console.WriteLine("[2] - Показать всю информацию");
         Console.WriteLine("[3] - Поиск по фамилии");
         Console.WriteLine("[4] - Поиск по среднему баллу");
         Console.WriteLine("[5] - Удалить человека из списка");
         Console.WriteLine("[6] - Выход из программы\n");
      }
   }
}