using System;

namespace Task_3;

public class Dog
{
    private string name;
    private string breed;
    private int age;

    public Dog(string name, string breed, int age)
    {
        this.name = name;
        this.breed = breed;
        this.age = age;
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public string Breed
    {
        get { return breed; }
        set { breed = value; }
    }

    public int Age
    {
        get { return age; }
        set { age = value; }
    }

    public override string ToString()
    {
        return $"Name: {name}, Breed: {breed}, Age: {age}";
    }
}
