using System;
using System.Collections;
using System.Collections.Generic;

public class EditionStackManager
{
	private readonly Stack editions;

	public EditionStackManager()
	{
		editions = new Stack();
		SeedEditions();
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
					PushEdition();
					break;
				case "2":
					PopEdition();
					break;
				case "3":
					PrintAll();
					break;
				case "4":
					CountBooks();
					break;
				case "5":
					PrintTextbooksInStock();
					break;
				case "6":
					PrintEditionsAfterYear();
					break;
				case "7":
					CloneStack();
					break;
				case "8":
					SortAndSearch();
					break;
				case "0":
					isRunning = false;
					break;
				default:
					Console.WriteLine("Неизвестная команда.");
					break;
			}
		}
	}

	public void PrintAll()
	{
		if (editions.Count == 0)
		{
			Console.WriteLine("Стек пуст.");
			return;
		}

		Console.WriteLine("\n\tСодержимое стека\n");
		foreach (object item in editions)
		{
			if (item is PrintedEdition edition)
			{
				edition.Show();
			}
		}
	}

	public void CountBooks()
	{
		var bookCount = 0;
		foreach (object item in editions)
		{
			if (item is Book)
			{
				bookCount++;
			}
		}

		Console.WriteLine($"\nКоличество книг (включая учебники): {bookCount}");
	}

	public void PrintTextbooksInStock()
	{
		var minCopies = ReadInt("Введите минимальный остаток экземпляров учебника: ");
		Console.WriteLine($"\n\tУчебники с остатком не менее {minCopies}\n");
		var foundCount = 0;

		foreach (object item in editions)
		{
			if (item is Textbook textbook && textbook.CopiesInStock >= minCopies)
			{
				textbook.Show();
				foundCount++;
			}
		}

		if (foundCount == 0)
		{
			Console.WriteLine("  Подходящих учебников не найдено.");
		}
	}

	public void PrintEditionsAfterYear()
	{
		var minYear = ReadInt("Введите минимальный год издания: ");
		Console.WriteLine($"\n\tИздания, вышедшие не ранее {minYear} года\n");
		var foundCount = 0;

		foreach (object item in editions)
		{
			if (item is PrintedEdition edition && edition.Year >= minYear)
			{
				edition.Show();
				foundCount++;
			}
		}

		if (foundCount == 0)
		{
			Console.WriteLine("  Подходящих изданий не найдено.");
		}
	}

	public void CloneStack()
	{
		var clonedStack = (Stack)editions.Clone();
		Console.WriteLine($"\n\tКлонированный стек (элементов: {clonedStack.Count})\n");
		foreach (object item in clonedStack)
		{
			if (item is PrintedEdition edition)
			{
				Console.WriteLine($"  {edition}");
			}
		}
	}

	public void SortAndSearch()
	{
		if (editions.Count == 0)
		{
			Console.WriteLine("Стек пуст.");
			return;
		}

		var sortedEditions = new List<PrintedEdition>();
		foreach (object item in editions)
		{
			if (item is PrintedEdition edition)
			{
				sortedEditions.Add(edition);
			}
		}

		sortedEditions.Sort();
		Console.WriteLine("\n\tОтсортированные по названию издания\n");
		foreach (var edition in sortedEditions)
		{
			edition.Show();
		}

		Console.Write("\nВведите точное название издания для поиска: ");
		var targetTitle = Console.ReadLine() ?? string.Empty;
		var targetYear = ReadInt("Введите год издания: ");
		var targetCirculation = ReadInt("Введите тираж: ");

		var foundIndex = -1;
		for (var i = 0; i < sortedEditions.Count; i++)
		{
			if (string.Equals(sortedEditions[i].Title, targetTitle.Trim(), StringComparison.OrdinalIgnoreCase)
				&& sortedEditions[i].Year == targetYear
				&& sortedEditions[i].Circulation == targetCirculation)
			{
				foundIndex = i;
				break;
			}
		}

		if (foundIndex >= 0)
		{
			Console.WriteLine($"Элемент найден на позиции {foundIndex}: {sortedEditions[foundIndex]}");
		}
		else
		{
			Console.WriteLine("Элемент не найден.");
		}
	}

	private void SeedEditions()
	{
		editions.Push(new PrintedEdition("Справочник", 2010, 3000));
		editions.Push(new Book("Мастер и Маргарита", 1967, 25000, "М. Булгаков", 480));
		editions.Push(new Magazine("Наука и жизнь", 2023, 12000, 4, 12));
		editions.Push(new Textbook("Алгоритмы", 2021, 5000, "Т. Кормен", 900, "Информатика", 35));
	}

	private void PrintMenu()
	{
		Console.WriteLine("\n\tЗадание 1. Коллекция Stack\n");
		Console.WriteLine("1. Добавить издание в стек");
		Console.WriteLine("2. Удалить верхний элемент");
		Console.WriteLine("3. Просмотреть все элементы");
		Console.WriteLine("4. Запрос 1: Подсчитать количество книг");
		Console.WriteLine("5. Запрос 2: Вывести учебники с остатком >= заданного");
		Console.WriteLine("6. Запрос 3: Вывести издания не ранее заданного года");
		Console.WriteLine("7. Клонировать коллекцию");
		Console.WriteLine("8. Отсортировать и выполнить поиск элемента");
		Console.WriteLine("0. Назад");
		Console.Write("Выберите пункт: ");
	}

	private void PushEdition()
	{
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
		editions.Push(created);
		Console.WriteLine("Элемент добавлен в стек.");
	}

	private void PopEdition()
	{
		if (editions.Count == 0)
		{
			Console.WriteLine("Стек пуст.");
			return;
		}

		var removed = editions.Pop();
		Console.WriteLine($"Извлечен элемент: {removed}");
	}

	private static int ReadInt(string prompt)
	{
		Console.Write(prompt);
		int value;

		while (!int.TryParse(Console.ReadLine(), out value))
		{
			Console.Write("Некорректный ввод. Введите целое число: ");
		}

		return value;
	}
}