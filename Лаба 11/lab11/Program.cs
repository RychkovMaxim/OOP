using System;

public class Program
{
	public static void Main(string[] args)
	{
		Console.OutputEncoding = System.Text.Encoding.UTF8;
		var isRunning = true;

		while (isRunning)
		{
			Console.WriteLine("\n\tПрактическая работа № 11.\n");
			Console.WriteLine("1. Stack");
			Console.WriteLine("2. Dictionary");
			Console.WriteLine("3. Test");
			Console.WriteLine("0. Выход");
			Console.Write("Задание: ");

			var choice = Console.ReadLine();
			switch (choice)
			{
				case "1":
					var stackManager = new EditionStackManager();
					stackManager.RunMenu();
					break;
				case "2":
					var catalogManager = new EditionCatalogManager();
					catalogManager.RunMenu();
					break;
				case "3":
					RunTestCollections();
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

	private static void RunTestCollections()
	{
		Console.WriteLine("\n\t3. Сравнение времени поиска в коллекциях\n");
		var testCollections = new TestCollections(1000);
		testCollections.MeasureSearchTimes();

		var extraBook = new Book("Дополнительная книга", 2024, 5000, "И. Петров", 250);
		testCollections.AddBook(extraBook);
		Console.WriteLine($"\nДобавлен элемент: {extraBook}");

		var wasRemoved = testCollections.RemoveBook(
			new Book("Дополнительная книга", 2024, 5000, "И. Петров", 250));
		Console.WriteLine($"Удаление по содержимому выполнено: {wasRemoved}");
	}
}