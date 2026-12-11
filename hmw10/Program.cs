using System;
using System.Collections.Generic;

public class Event
{
    public string EventName { get; set; }
    public Event(string name) { EventName = name; }
}

public class Hobby
{
    public string HobbyName { get; set; }
    public List<Event> Events { get; set; }

    public Hobby(string name, Event[] events)
    {
        HobbyName = name;
        Events = new List<Event>();
        for (int i = 0; i < events.Length; i++)
        {
            Events.Add(events[i]);
        }
    }

    public bool IsInterestedIn(string eventName)
    {
        for (int i = 0; i < Events.Count; i++)
        {
            if (Events[i].EventName.Equals(eventName, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    public void DisplayInfo()
    {
       
        string names = "";
        for (int i = 0; i < Events.Count; i++)
        {
            if (i > 0) names += ", ";
            names += Events[i].EventName;
        }
        Console.WriteLine($"Hobby: {HobbyName} (events: {names})");
    }
}

public class Person
{
    public string Name { get; set; }
    public Hobby Hobby { get; set; }

    public Person(string name, Hobby hobby)
    {
        Name = name;
        Hobby = hobby;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}");
        if (Hobby != null)
            Hobby.DisplayInfo();
    }

    public void ReactTo(string eventName)
    {
        if (Hobby != null && Hobby.IsInterestedIn(eventName))
            Console.WriteLine($"{Name} reacts: «{eventName}» — это же моё хобби «{Hobby.HobbyName}»! 🎉");
    }
}

public class Program
{
    public static void Main()
    {
        Hobby reading = new Hobby("Чтение", new Event[]
        {
            new Event("Выход новой книги")
        });

        Hobby cinema = new Hobby("Кино", new Event[]
        {
            new Event("Премьера сериала")
        });

        Hobby music = new Hobby("Музыка", new Event[]
        {
            new Event("Концерт")
        });

        Person[] people = new Person[]
        {
            new Person("Иван", reading),
            new Person("Мария", cinema),
            new Person("Пётр", music)
        };

    
        Console.Write("Введите событие: ");
        string input = Console.ReadLine();

        bool found = false;
        for (int i = 0; i < people.Length; i++)
        {
            if (people[i].Hobby.IsInterestedIn(input))
            {
                people[i].ReactTo(input);
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("Никого не заинтересовало это событие.");
    }
}