using System;
using System.Collections.Generic;
using System.Diagnostics;

public class TestCollections
{
	private readonly List<Book> books;
	private readonly List<string> bookDescriptions;
	private readonly Dictionary<PrintedEdition, Book> editionToBook;
	private readonly Dictionary<string, Book> stringToBook;

	public TestCollections(int initialCount = 1000)
	{
		books = new List<Book>(initialCount);
		bookDescriptions = new List<string>(initialCount);
		editionToBook = new Dictionary<PrintedEdition, Book>(initialCount);
		stringToBook = new Dictionary<string, Book>(initialCount);
		Populate(initialCount);
	}

	public void AddBook(Book book)
	{
		if (book == null)
		{
			throw new ArgumentNullException(nameof(book));
		}

		var baseKey = book.BaseEdition;
		var description = book.ToString();
		if (editionToBook.ContainsKey(baseKey) || stringToBook.ContainsKey(description))
		{
			return;
		}

		books.Add(book);
		bookDescriptions.Add(description);
		editionToBook.Add(baseKey, book);
		stringToBook.Add(description, book);
	}

	public bool RemoveBook(Book book)
	{
		if (book == null)
		{
			return false;
		}

		var baseKey = book.BaseEdition;
		var description = book.ToString();
		var isRemoved = editionToBook.Remove(baseKey);
		stringToBook.Remove(description);
		bookDescriptions.Remove(description);
		books.Remove(book);
		return isRemoved;
	}

	public void MeasureSearchTimes()
	{
		if (books.Count == 0)
		{
			Console.WriteLine("Коллекции пусты.");
			return;
		}

		var firstBook = CloneBookByValue(books[0]);
		var middleBook = CloneBookByValue(books[books.Count / 2]);
		var lastBook = CloneBookByValue(books[books.Count - 1]);
		var missingBook = new Book("Несуществующая книга", 1900, 1, "Неизвестный", 1);

		var candidates = new[]
		{
			("Первый элемент", firstBook),
			("Центральный элемент", middleBook),
			("Последний элемент", lastBook),
			("Элемент вне коллекции", missingBook)
		};

		foreach (var entry in candidates)
		{
			var label = entry.Item1;
			var targetBook = entry.Item2;
			var targetKey = targetBook.BaseEdition;
			var targetString = targetBook.ToString();

			var listBookTicks = MeasureTicks(
				() => books.Contains(targetBook),
				out var foundInBookList);
			var listStringTicks = MeasureTicks(
				() => bookDescriptions.Contains(targetString),
				out var foundInStringList);
			var dictEditionKeyTicks = MeasureTicks(
				() => editionToBook.ContainsKey(targetKey),
				out var foundByEditionKey);
			var dictStringKeyTicks = MeasureTicks(
				() => stringToBook.ContainsKey(targetString),
				out var foundByStringKey);
			var dictValueTicks = MeasureTicks(
				() => editionToBook.ContainsValue(targetBook),
				out var foundByValue);

			Console.WriteLine($"\n\t{label}\n");
			Console.WriteLine($"  List<Book>.Contains:                 {listBookTicks} тиков (найдено: {foundInBookList})");
			Console.WriteLine($"  List<string>.Contains:               {listStringTicks} тиков (найдено: {foundInStringList})");
			Console.WriteLine($"  Dictionary<PrintedEdition,Book>.Key: {dictEditionKeyTicks} тиков (найдено: {foundByEditionKey})");
			Console.WriteLine($"  Dictionary<string,Book>.Key:         {dictStringKeyTicks} тиков (найдено: {foundByStringKey})");
			Console.WriteLine($"  Dictionary<PrintedEdition,Book>.Val: {dictValueTicks} тиков (найдено: {foundByValue})");
		}
	}

	private void Populate(int count)
	{
		for (var i = 0; i < count; i++)
		{
			var book = CreateBook(i);
			var baseKey = book.BaseEdition;
			var description = book.ToString();
			books.Add(book);
			bookDescriptions.Add(description);
			editionToBook.Add(baseKey, book);
			stringToBook.Add(description, book);
		}
	}

	private Book CreateBook(int index)
	{
		var title = $"Книга №{index:D4}";
		var year = 1950 + (index % 75);
		var circulation = 1000 + index * 10;
		var author = $"Автор {index % 50}";
		var pages = 120 + (index % 400);
		return new Book(title, year, circulation, author, pages);
	}

	private Book CloneBookByValue(Book source)
	{
		return new Book(
			source.Title,
			source.Year,
			source.Circulation,
			source.Author,
			source.PagesCount);
	}

	private long MeasureTicks(Func<bool> searchAction, out bool isFound)
	{
		var stopwatch = Stopwatch.StartNew();
		isFound = searchAction();
		stopwatch.Stop();
		return stopwatch.ElapsedTicks;
	}
}