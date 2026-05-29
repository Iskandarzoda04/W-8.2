using Domain;

var  cities = new List<City>()
{
    new City { Id = 1, Name = "Dushanbe" },
    new City { Id = 2, Name = "Khujand" },
    new City { Id = 3, Name = "Kulob" },
    new City { Id = 4, Name = "Bokhtar" },
    new City { Id = 5, Name = "Panjakent" },
    new City { Id = 6, Name = "Tursunzoda" }
};

List<Person> persons = new List<Person>()
{
    new Person { Id = 1, Name = "Ali", Age = 20, CityId = 1 },
    new Person { Id = 2, Name = "Zarina", Age = 25, CityId = 2 },
    new Person { Id = 3, Name = "Farid", Age = 30, CityId = 3 },
    new Person { Id = 4, Name = "Madina", Age = 22, CityId = 1 },
    new Person { Id = 5, Name = "Rustam", Age = 28, CityId = 4 },
    new Person { Id = 6, Name = "Sabina", Age = 19, CityId = 5 }
};

//task 1
//var Oldmen = persons 
//.Where(p => p.Age > 25)
//.Select(p => new
//{
//   p.Name,
//   p.Age
//
//});
//
//foreach (var per in persons)
//{
//    Console.WriteLine($"{per.Name} {per.Age}");
//}

//queru
//var Oldmen1 = from p in  persons
//where p.Age > 25
//select new
//{
//   p.Name,
//   p.Age
//};
//
//foreach (var old in Oldmen1)
//{
//    Console.WriteLine($"{old.Name} {old.Age}");
//}


//task2
//var per = persons
//    .OrderBy(p => p.Age)
//    .ThenBy(p => p.Name);
//
//foreach (prs item in per)
//{
//    Console.WriteLine($"{prs.Name} {prs.Age}");
//}

//querey
//var per = from p in persons
//          orderby p.Age, p.Name
//          select p;
//
//foreach (var prs in per)
//{
//    Console.WriteLine($"{prs.Name} {prs.Age}");
//}


//TAsk 3
//var FirstLeeter = persons
//    .GroupBy(p => p.Name[0]);
//
//foreach (var group in FirstLeeter)
//{
//    Console.WriteLine($"Letter: {group.Key}");
//
//    foreach (var person in group)
//    {
//        Console.WriteLine($"{person.Name}");
//    }
//}  

//quere
//var FirstLetter1 = from p in persons
//    group p by p.Name[0] into g
//    select g;
//
//foreach (var group in FirstLetter1)
//{
//    Console.WriteLine($"Letter: {group.Key}");
//
//    foreach (var person in group)
//    {
//        Console.WriteLine($"{person.Name}");
//    }
//}  

//task 4
//var join =  persons
//.Join(cities,
// p=> p.CityId,
// c => c.Id,
// (p,c) => new 
//  {
//        PersonName = p.Name,
//        CityName = c.Name
//    });
//
//foreach(var item in join)
//{
//    Console.WriteLine($"{item.PersonName} {item.CityName}");
//}


//querey
//var join1= from p in persons
//  join c in cities
// on p.CityId equals c.Id
//  select new
//  {
//     PersonName = p.Name,
//     CityName = c.Name
// };
//
//  foreach(var item in join1)
//{
//    Console.WriteLine($"{item.PersonName} {item.CityName}");
//}

//task 5
//var vowels = new char[] { 'A', 'E', 'I', 'O', 'U',
//                          'a', 'e', 'i', 'o', 'u' };
//
//var filtr = persons
//    .Where(p => vowels.Contains(p.Name[0]));
//
//var sumAge = filtr.Sum(p => p.Age);
//
//foreach (var p in filtr)
//{
//    System.Console.WriteLine($"{p.Name} {p.Age}");
//}

//qyery

//var vowels = new char[] { 'A', 'E', 'I', 'O', 'U',
//                          'a', 'e', 'i', 'o', 'u' };
//
//var filtr1 =
//    from p in persons
//    where vowels.Contains(p.Name[0])
//    select p;
//var sumAge = filtr1.Sum(p => p.Age);
//
//foreach (var p in filtr1)
//{
//    System.Console.WriteLine($"{p.Name} {p.Age}");
//}
//



//task6
//var evry = persons
//    .GroupBy(p => p.Name[0])
//    .Select(g => new
//    {
//        Letter = g.Key,
//        Count = g.Count()
//    });
//
//foreach (var group in evry)
//{
//    Console.WriteLine($"{group.Letter}: {group.Count}");
//}

//qyryue
//var evry1 =  from p in  persons
// group p by p.Name[0] into g
// select new
//    {
//        Letter = g.Key,
//        Count = g.Count()
//    };
//
//foreach (var group in evry1)
//{
//    Console.WriteLine($"{group.Letter}: {group.Count}");
//}

//task 7
///var city = persons
/// .GroupBy(p => p.CityId)
/// .OrderByDescending(g => g.Count())
/// .First();
///
///Console.WriteLine($"{city.Key} : {city.Count()}");
/// 


//query
//var city =
// (from p in persons
//group p by p.CityId into g
//orderby g.Count() descending
//select g).First();
//
//Console.WriteLine($"{city.Key} : {city.Count()}");


//task8

//var children = persons
//    .Join(cities,
//          p => p.CityId,
//          c => c.Id,
//          (p, c) => new
//          {
//              p.Name,
//              p.Age,
//              CityName = c.Name
//          })
//    .Where(x => x.Age >= 2 && x.Age <= 7  && x.CityName.StartsWith("a"));
//
//foreach (var item in children)
//{
//    Console.WriteLine($"{item.Name} {item.Age} {item.CityName}");
//}



//query syntax
//var children =
//    from p in persons
//    join c in cities
//    on p.CityId equals c.Id
//    where p.Age >= 2 && p.Age <= 7 && c.Name.StartsWith("a")
//    select new
//    {
//        p.Name,
//        p.Age,
//        CityName = c.Name
//    };
//
//foreach (var item in children)
//{
//    Console.WriteLine($"{item.Name} {item.Age} {item.CityName}");
//

//////////////////////////////////////////////////////////////////
        var  students = new List<Student>
        {
            new Student { StudentId = 1, Name = "Alice", DateOfBirth = new DateTime(2000, 5, 15) },
            new Student { StudentId = 2, Name = "Bob", DateOfBirth = new DateTime(1999, 8, 25) },
            new Student { StudentId = 3, Name = "Charlie", DateOfBirth = new DateTime(2001, 3, 10) }
        };

        var courses = new List<Course>
        {
            new Course { CourseId = 101, Title = "Mathematics", Credits = 4 },
            new Course { CourseId = 102, Title = "Computer Science", Credits = 3 },
            new Course { CourseId = 103, Title = "Physics", Credits = 4 }
        };

        var enrollments = new List<Enrollment>
        {
            new Enrollment { EnrollmentId = 1, StudentId = 1, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 15) },
            new Enrollment { EnrollmentId = 2, StudentId = 1, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 20) },
            new Enrollment { EnrollmentId = 3, StudentId = 2, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 18) },
            new Enrollment { EnrollmentId = 4, StudentId = 3, CourseId = 103, EnrollmentDate = new DateTime(2023, 1, 22) },
            new Enrollment { EnrollmentId = 5, StudentId = 3, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 25) },
            new Enrollment { EnrollmentId = 6, StudentId = 3, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 30) }
        };



 //task 1
var result = students
    .Join(enrollments,
        s => s.StudentId,
        e => e.StudentId,
        (s, e) => new
        {
            Student = s,
            Enrollment = e
        })

    .Join(courses,
        se => se.Enrollment.CourseId,
        c => c.CourseId,
        (s, c) => new
        {
            Student = s.Student,
            Course = c
        })

    .Where(x => x.Course.Title == "Mathematics")
    .Select(x => x.Student);

foreach (var s in result)
{
    Console.WriteLine(s.Name);
}