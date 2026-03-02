using System;

namespace HomeTask2
{
    public class Dog
    {
        private string? name { get; set; }
        private string? breed { get; set; }
        private int? age { get; set; }
        public Dog(string name, string breed, int age)
        {
            this.name = name;
            this.breed = breed;
            this.age = age;
        }
        public override string ToString()
        {
            return $"Name:{name}\nbreed: {breed}\nAge: {age}";
        }
    }
}
