public class Person
{
    public int Id { get; set; }
    public String Name {  get; set; }
    public int age {  get; set; }
    public String Course { get; set; }

    static void Main(string[] args)
    {
        List<Person> people = new List<Person>
        {
         new Person {Id=1,Name="Nisa",age=26,Course=".net"},
         new Person {Id=2,Name="Sreehari",age=20,Course="Go"},
         new Person { Id=3, Name="Bijoy", age=24, Course="Flutter" },
         new Person { Id=4, Name="Thoufeeq", age=23, Course="Go" },
        };
        var persons = from p in people where (p.Course=="Go") select p;
        ;
        foreach (var item in persons)
        {
            Console.WriteLine($"Name : {item.Name} and Courese :{item.Course}");
        }
    }

}