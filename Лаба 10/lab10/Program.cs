using System;
using System.Collections;
using System.Collections.Generic;

public class Program
{
	public static void Main(string[] args)
	{
		Console.OutputEncoding = System.Text.Encoding.UTF8;

		RunPartOne();
		RunPartTwo();
		RunPartThree();
	}

	private static void RunPartOne()
	{
		Console.WriteLine("\tЧасть 1. Иерархия классов и полиморфизм\n");

		var editions = new PrintedEdition[4];
		editions[0] = new PrintedEdition();
		editions[1] = new Book("Мастер и Маргарита", 1967, 25000, "М. Булгаков", 480);
		editions[2] = new Magazine();
		editions[3] = new Textbook();

		editions[0].RandomInit();
		editions[2].RandomInit();
		editions[3].RandomInit();

		Console.WriteLine("\tПросмотр через виртуальный метод Show()\n");
		foreach (var edition in editions)
			edition.Show();

		Console.WriteLine("\n\tПросмотр через невиртуальный метод ShowNonVirtual()\n");
		foreach (var edition in editions)
			edition.ShowNonVirtual();

		var copyBook = new Book((Book)editions[1]);
		Console.WriteLine($"\nПроверка Equals для копии книги: {editions[1].Equals(copyBook)}");
	}

	private static void RunPartTwo()
	{
		Console.WriteLine("\n\tЧасть 2. RTTI (is, as) и запросы\n");

		var random = new Random();
		var catalog = new PrintedEdition[12];

		for (var i = 0; i < catalog.Length; i++)
		{
			var kind = random.Next(4);
			PrintedEdition item = kind switch
			{
				0 => new PrintedEdition(),
				1 => new Book(),
				2 => new Magazine(),
				_ => new Textbook()
			};
			item.RandomInit();
			catalog[i] = item;
		}

		Console.WriteLine("\tСгенерированный каталог изданий\n");
		foreach (var item in catalog)
			item.Show();

		Console.Write("\nВведите минимальный год выпуска книг: ");
		if (int.TryParse(Console.ReadLine(), out var minYear))
		{
			PrintBooksFromYear(catalog, minYear);
		}
		else
		{
			Console.WriteLine("Некорректный год.");
		}

		var totalTextbooks = CountTotalTextbooks(catalog);
		Console.WriteLine($"\nСуммарное количество учебников в каталоге: {totalTextbooks}");

		Console.Write("\nВведите минимальный тираж для поиска журналов: ");
		if (int.TryParse(Console.ReadLine(), out var minCirculation))
		{
			PrintMagazinesByCirculation(catalog, minCirculation);
		}
		else
		{
			Console.WriteLine("Некорректный тираж.");
		}
	}

	private static void PrintBooksFromYear(PrintedEdition[] items, int minYear)
	{
		Console.WriteLine($"\n\tКниги, вышедшие не ранее {minYear} года\n");
		var foundCount = 0;

		foreach (var item in items)
		{
			if (item.GetType() == typeof(Book) && item.Year >= minYear)
			{
				var book = (Book)item;
				Console.WriteLine($"{book.Title} ({book.Year} г.)");
				foundCount++;
			}
		}

		if (foundCount == 0)
		{
			Console.WriteLine("  Подходящих книг не найдено.");
		}
	}

	private static int CountTotalTextbooks(PrintedEdition[] items)
	{
		var count = 0;
		foreach (var item in items)
		{
			var textbook = item as Textbook;
			if (textbook != null)
			{
				count++;
			}
		}
		return count;
	}

	private static void PrintMagazinesByCirculation(PrintedEdition[] items, int minCirculation)
	{
		Console.WriteLine($"\n\tЖурналы с тиражом не менее {minCirculation}\n");
		var foundCount = 0;

		foreach (var item in items)
		{
			if (item is Magazine magazine && magazine.Circulation >= minCirculation)
			{
				Console.WriteLine($"  - {magazine.Title} (тираж: {magazine.Circulation})");
				foundCount++;
			}
		}

		if (foundCount == 0)
		{
			Console.WriteLine("  Подходящих журналов не найдено.");
		}
	}

	private static void RunPartThree()
	{
		Console.WriteLine("\n\tЧасть 3. Интерфейсы, сортировка, поиск и клонирование\n");

		var sortableItems = new PrintedEdition[5];
		sortableItems[0] = new Book("Война и мир", 1980, 15000, "Л. Толстой", 1200);
		sortableItems[1] = new Magazine("Афиша", 2022, 10000, 5, 12);
		sortableItems[2] = new Textbook("Базы данных", 2018, 5000, "А. Кузнецов", 320, "БД", 40);
		sortableItems[3] = new Book("Горе от ума", 1975, 20000, "А. Грибоедов", 210);
		sortableItems[4] = new PrintedEdition("Справочник", 2010, 3000);

		Array.Sort(sortableItems);
		Console.WriteLine("\tСортировка по названию (IComparable)\n");
		foreach (var item in sortableItems)
			item.Show();

		Array.Sort(sortableItems, new SortByYearComparer());
		Console.WriteLine("\n\tСортировка по году издания (IComparer)\n");
		foreach (var item in sortableItems)
			item.Show();

		var target = new PrintedEdition("Справочник", 2010, 3000);
		var index = Array.BinarySearch(sortableItems, target, new SortByYearComparer());
		Console.WriteLine($"\nРезультат бинарного поиска по году (2010): индекс {index}");

		IInit[] initItems =
		{
			new PrintedEdition(),
			new Book(),
			new Magazine(),
			new Textbook(),
			new StationeryItem()
		};

		Console.WriteLine("\n\tМассив элементов интерфейса IInit (RandomInit)\n");
		foreach (var initItem in initItems)
		{
			initItem.RandomInit();
			ShowInitItem(initItem);
		}

		Console.WriteLine("\n\tДемонстрация метода Init()\n");
		IInit manuallyInitialized = new Book();
		manuallyInitialized.Init();
		Console.WriteLine("\nРезультат ручной инициализации:");
		ShowInitItem(manuallyInitialized);

		Console.WriteLine("\n\tРазница между ShallowCopy и Clone\n");
		var original = new Book("Онегин", 1985, 12000, "А. Пушкин", 250);
		original.Keywords.Add("роман");
		original.Keywords.Add("классика");

		var shallow = (Book)original.ShallowCopy();
		var deepClone = (Book)original.Clone();

		shallow.Keywords.Add("добавлено в shallow");
		deepClone.Keywords.Add("добавлено в clone");
		deepClone.Title = "Онегин (Клон)";

		Console.WriteLine("Оригинал:");
		ShowBookWithKeywords(original);
		Console.WriteLine("Поверхностная копия (ShallowCopy):");
		ShowBookWithKeywords(shallow);
		Console.WriteLine("Глубокая копия (Clone):");
		ShowBookWithKeywords(deepClone);
	}

	private static void ShowInitItem(IInit item)
	{
		if (item is PrintedEdition edition)
		{
			edition.Show();
		}
		else if (item is StationeryItem stationery)
		{
			stationery.Show();
		}
	}

	private static void ShowBookWithKeywords(Book book)
	{
		Console.WriteLine($"  {book.Title}; ключевые слова: {string.Join(", ", book.Keywords)}");
	}
}
