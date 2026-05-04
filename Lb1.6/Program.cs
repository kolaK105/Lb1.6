using System;
using MyLib; 

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        
        MyDoc doc = new MyDoc();

        // 1. Додавання
        doc.Add(new MyLine("Це рядок номер 1"));
        doc.Add(new MyLine("Тут цифри: 42 і 99"));
        doc.Add(new MyLine("Видали мене"));

        Console.WriteLine("Кількість рядків: " + doc.Count());

        // 2. Видалення
        doc.Remove("Видали мене");

        // 3. Заміна
        doc.Replace("Це рядок номер 1", new MyLine("Новий рядок 100"));

        // Показуємо, що вийшло
        Console.WriteLine("\nТекст у контейнері зараз:");
        foreach (MyLine line in doc.Lines)
        {
            Console.WriteLine("- " + line.Txt);
        }

        // 4. Робота інтерфейсу
        Console.WriteLine("\nВсі знайдені цифри: " + doc.GetDigits());

        // 5. Очищення
        doc.Clear();
        Console.WriteLine("Кількість після очищення: " + doc.Count());

        Console.ReadLine();
    }
}