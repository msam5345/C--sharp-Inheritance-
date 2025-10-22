// See https://aka.ms/new-console-template for more information

                                     //Inheritance

Console.WriteLine("Hello, World!");
dog dog1 = new();
dog1.name = "Zain";
dog1.age = 23;
dog1.breed = "Lakhani";
dog1.Eat();
dog1.Bark();

cat cat1 = new();
cat1.name = "Ahtisham";
cat1.age = 18;
cat1.color = "white";
cat1.Eat();
cat1.Meow();

SpanishCat SpanishCat1 = new();
SpanishCat1.name = "Anas";
SpanishCat1.age = 22;
SpanishCat1.color = "Black";
SpanishCat1.Eat();
SpanishCat1.Meow();
SpanishCat1.SpeakSpanish();

class Animal
{
    public string name;
    public int age;
    public void Eat()

    {
        Console.WriteLine($"{name} is eating");
    }
}

class dog : Animal
{
    public string breed;
    public void Bark()
    {
        Console.WriteLine($"{name} is barking.");
    }
}

class cat : Animal
{
    public string color;
    public void Meow()

    {
        Console.WriteLine($"{name} is meowing.");
    }
}
                    //____________________XXXXXXXX____________________


 //This is Multi level Inheritance 

    class SpanishCat : cat
    {
        public void SpeakSpanish()
        {
            Console.WriteLine($"{name} dice miau.");
        }
    }
                          //------------xxxxxxxxxxxx-----------