using System;
using System.Collections.Generic;
using System.Linq;

public class EditionCatalogManager
{
	private readonly Dictionary<string, PrintedEdition> catalog;

	public EditionCatalogManager()
	{
		catalog = new Dictionary<string, PrintedEdition>(StringComparer.OrdinalIgnoreCase);
		SeedCatalog();
	}

	public void RunMenu()
	{
		var isRunning = true;
		while (isRunning)
		{
			PrintMenu();
			var choice = Console.ReadLine();
			switch (choice)
			{
				case "1":
					AddEntry();
					break;
				case "2":
					RemoveEntry();
					break;
				case "3":
					PrintAll();
					break;
				case "4":
					CountMagazines();
					break;
				case "5":
					PrintBooksByAuthor();
					break;
				case "6":
					PrintTotalCirculation();
					break;
				case "7":
					CloneCatalog();
					break;
				case "8":
					SortAndSearchByKey();
					break;
				case "0":
					isRunning = false;
					break;
				default:
					Console.WriteLine("Ошибка");
					break;
			}
		}
	}

	public void PrintAll()
	{
		if (catalog.Count == 0)
		{
			Console.WriteLine("Словарь пуст.");
			return;
		}

		Console.WriteLine("\n\tСодержимое словаря\n");
		foreach (var pair in catalog)
		{
			Console.WriteLine($"Ключ [{pair.Key}]: {pair.Value}");
		}
	}

	public void CountMagazines()
	{
		var magazineCount = catalog.Values.Count(item => item is Magazine);
		Console.WriteLine($"\nКоличество журналов в словаре: {magazineCount}");
	}

	public void PrintBooksByAuthor()
	{
		Console.Write("Введите имя автора: ");
		var authorFilter = (Console.ReadLine() ?? string.Empty).Trim();
		Console.WriteLine($"\n\tКниги автора \"{authorFilter}\"\n");
		var foundCount = 0;

		foreach (var pair in catalog)
		{
			if (pair.Value is Book book
				&& string.Equals(book.Author, authorFilter, StringComparison.OrdinalIgnoreCase))
			{
				Console.WriteLine($"  [{pair.Key}] {book}");
				foundCount++;
			}
		}

		if (foundCount == 0)
		{
			Console.WriteLine("  Книги указанного автора не найдены.");
		}
	}

	public void PrintTotalCirculation()
	{
		var totalCirculation = 0;
		foreach (var item in catalog.Values)
		{
			totalCirculation += item.Circulation;
		}

		Console.WriteLine($"\nСуммарный тираж всех изданий: {totalCirculation}");
	}

	public void CloneCatalog()
	{
		var clonedCatalog = new Dictionary<string, PrintedEdition>(
			catalog.Count,
			StringComparer.OrdinalIgnoreCase);
		foreach (var pair in catalog)
		{
			clonedCatalog.Add(pair.Key, (PrintedEdition)pair.Value.Clone());
		}

		Console.WriteLine($"\n\tКлонированный словарь (записей: {clonedCatalog.Count})\n");
		foreach (var pair in clonedCatalog)
		{
			Console.WriteLine($"  [{pair.Key}] {pair.Value}");
		}
	}

	public void SortAndSearchByKey()
	{
		var sortedEntries = catalog
			.OrderBy(pair => pair.Value)
			.ToList();
		Console.WriteLine("\n\tЗаписи, отсортированные по названию издания\n");
		foreach (var pair in sortedEntries)
		{
			Console.WriteLine($"  [{pair.Key}] {pair.Value}");
		}

		Console.Write("\nВведите ключ для поиска: ");
		var key = (Console.ReadLine() ?? string.Empty).Trim();
		if (catalog.TryGetValue(key, out var foundEdition))
		{
			Console.WriteLine($"Найдено по ключу [{key}]: {foundEdition}");
		}
		else
		{
			Console.WriteLine("Ключ не найден.");
		}
	}

	private void SeedCatalog()
	{
		catalog["ED-01"] = new Book("Война и мир", 1980, 15000, "Л. Толстой", 1200);
		catalog["ED-02"] = new Magazine("Афиша", 2022, 10000, 5, 12);
		catalog["ED-03"] = new Textbook("Базы данных", 2018, 5000, "А. Кузнецов", 320, "БД", 40);
		catalog["ED-04"] = new PrintedEdition("Альманах", 2015, 2500);
	}

	private void PrintMenu()
	{
		Console.WriteLine("\n\tЗадание 2. Обобщенный словарь Dictionary\n");
		Console.WriteLine("1. Добавить запись");
		Console.WriteLine("2. Удалить запись по ключу");
		Console.WriteLine("3. Просмотреть все записи");
		Console.WriteLine("4. Запрос 1: Подсчитать количество журналов");
		Console.WriteLine("5. Запрос 2: Вывести книги заданного автора");
		Console.WriteLine("6. Запрос 3: Вывести суммарный тираж");
		Console.WriteLine("7. Клонировать словарь");
		Console.WriteLine("8. Отсортировать и найти элемент по ключу");
		Console.WriteLine("0. Назад");
		Console.Write("Выберите пункт: ");
	}

	private void AddEntry()
	{
		Console.Write("Введите уникальный ключ: ");
		var key = (Console.ReadLine() ?? string.Empty).Trim();
		if (string.IsNullOrWhiteSpace(key))
		{
			Console.WriteLine("Ключ не может быть пустым.");
			return;
		}

		if (catalog.ContainsKey(key))
		{
			Console.WriteLine("Такой ключ уже существует.");
			return;
		}

		Console.WriteLine("Тип: 1 - PrintedEdition, 2 - Book, 3 - Magazine, 4 - Textbook");
		var typeChoice = Console.ReadLine();
		IInit created = typeChoice switch
		{
			"2" => new Book(),
			"3" => new Magazine(),
			"4" => new Textbook(),
			_ => new PrintedEdition()
		};

		created.Init();
		catalog.Add(key, (PrintedEdition)created);
		Console.WriteLine("Запись добавлена.");
	}

	private void RemoveEntry()
	{
		Console.Write("Введите ключ для удаления: ");
		var key = (Console.ReadLine() ?? string.Empty).Trim();
		if (catalog.Remove(key))
		{
			Console.WriteLine("Запись удалена.");
		}
		else
		{
			Console.WriteLine("Ключ не найден.");
		}
	}
}