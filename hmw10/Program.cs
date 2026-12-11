using System;
using System.Collections.Generic;
using System.IO;

class Student
{
    public int Id;
    public string Name;
    public string Group;
}

class Event
{
    public int Id;
    public string Title;
    public DateTime Date;
    public int Need;
    public List<int> Participants = new List<int>();
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>();

        if (File.Exists("students.txt"))
        {
            string[] lines = File.ReadAllLines("students.txt");
            foreach (string line in lines)
            {
                if (line == "") continue;

                string[] parts = line.Split('|');
                if (parts.Length < 3) continue;

                int id;
                if (!int.TryParse(parts[0], out id)) continue;

                Student s = new Student();
                s.Id = id;
                s.Name = parts[1];
                s.Group = parts[2];
                students.Add(s);
            }
        }

          List<Event> events = new List<Event>();

        if (File.Exists("events.txt"))
        {
            string[] lines = File.ReadAllLines("events.txt");
            foreach (string line in lines)
            {
                if (line == "") continue;

                string[] parts = line.Split('|');
                if (parts.Length < 4) continue;

                int id;
                if (!int.TryParse(parts[0], out id)) continue;

                DateTime date;
                if (!DateTime.TryParse(parts[2], out date)) continue;

                int need;
                if (!int.TryParse(parts[3], out need)) continue;

                Event ev = new Event();
                ev.Id = id;
                ev.Title = parts[1];
                ev.Date = date;
                ev.Need = need;

                if (parts.Length > 4)
                {
                    string[] ids = parts[4].Split(',');
                    foreach (string idsPart in ids)
                    {
                        int pid;
                        if (int.TryParse(idsPart.Trim(), out pid))
                            ev.Participants.Add(pid);
                    }
                }
                events.Add(ev);
            }
        }

        Console.Write("Название мероприятия: ");
        string title = Console.ReadLine();

        Console.Write("Сколько участников нужно: ");
        int needCount = int.Parse(Console.ReadLine());

        int newId = 1;
        foreach (Event e in events)
            if (e.Id >= newId) newId = e.Id + 1;

        List<Event> lastThree = new List<Event>();
        List<Event> sorted = new List<Event>(events);
        sorted.Sort((a, b) => b.Date.CompareTo(a.Date)); 
        for (int i = 0; i < sorted.Count && i < 3; i++)
            lastThree.Add(sorted[i]);

        List<int> counts = new List<int>();
        for (int i = 0; i < students.Count; i++)
        {
            int count = 0;
            foreach (Event ev in lastThree)
                if (ev.Participants.Contains(students[i].Id))
                    count++;
            counts.Add(count);
        }

        List<Student> chosen = new List<Student>();
        List<bool> taken = new List<bool>();
        for (int i = 0; i < students.Count; i++)
            taken.Add(false);

        for (int k = 0; k < needCount; k++)
        {
            int bestIndex = -1;
            int bestCount = int.MaxValue;

            for (int i = 0; i < students.Count; i++)
            {
                if (taken[i]) continue;
                if (counts[i] < bestCount)
                {
                    bestCount = counts[i];
                    bestIndex = i;
                }
            }

     
        if (bestIndex == -1) break; 
            taken[bestIndex] = true;
            chosen.Add(students[bestIndex]);
        }

     
        Event newEvent = new Event();
        newEvent.Id = newId;
        newEvent.Title = title;
        newEvent.Date = DateTime.Today;
        newEvent.Need = needCount;

        foreach (Student s in chosen)
            newEvent.Participants.Add(s.Id);

        events.Add(newEvent);

        List<string> outLines = new List<string>();
        foreach (Event e in events)
        {
            string idsStr = "";
            for (int i = 0; i < e.Participants.Count; i++)
            {
                if (i > 0) idsStr += ",";
                idsStr += e.Participants[i];
            }

            string line = e.Id + "|" + e.Title + "|" +
                          e.Date.ToString("yyyy-MM-dd") + "|" +
                          e.Need + "|" + idsStr;
            outLines.Add(line);
        }

        File.WriteAllLines("events.txt", outLines);

        Console.WriteLine();
        Console.WriteLine("Мероприятие #" + newId + " создано.");
        Console.WriteLine("Участники:");
        foreach (Student s in chosen)
            Console.WriteLine("  " + s.Name + " (" + s.Group + ")");
    }
}