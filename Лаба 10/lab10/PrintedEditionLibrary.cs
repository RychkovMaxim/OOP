using System;
using System.Collections;
using System.Collections.Generic;

public interface IInit
{
	void Init();
	void RandomInit();
}

public class PrintedEdition : IInit, IComparable, ICloneable
{
	protected string title;
	protected int year;
	protected int circulation;
	public List<string> Keywords { get; } = new List<string>();
	protected static Random randomGenerator = new Random();

	public string Title
	{
		get => title;
		set => title = string.IsNullOrWhiteSpace(value)
			? "Без названия"
			: value.Trim();
	}

	public int Year
	{
		get => year;
		set => year = (value >= 1500 && value <= DateTime.Now.Year)
			? value
			: 2020;
	}

	public int Circulation
	{
		get => circulation;
		set => circulation = value >= 0
			? value
			: 0;
	}

	public PrintedEdition()
	{
		Title = "Неизвестное издание";
		Year = 2020;
		Circulation = 1000;
	}

	public PrintedEdition(string title, int year, int circulation)
	{
		Title = title;
		Year = year;
		Circulation = circulation;
	}

	public PrintedEdition(PrintedEdition other)
	{
		if (other == null)
		{
			Title = "Неизвестное издание";
			Year = 2020;
			Circulation = 1000;
			return;
		}

		Title = other.Title;
		Year = other.Year;
		Circulation = other.Circulation;
		Keywords.AddRange(other.Keywords);
	}

	public virtual void Show()
	{
		Console.WriteLine($"[Издание] \"{title}\", год: {year}, тираж: {circulation}");
	}

	public void ShowNonVirtual()
	{
		Console.WriteLine($"(Невиртуальный вызов PrintedEdition) \"{title}\", год: {year}");
	}

	public virtual void Init()
	{
		Console.Write("Введите название издания: ");
		Title = Console.ReadLine();
		Year = ReadInt("Введите год издания (1500..текущий год): ");
		Circulation = ReadInt("Введите тираж (>= 0): ");
	}

	public virtual void RandomInit()
	{
		string[] sampleTitles = { "Вестник науки", "Хроники эпохи", "Сборник статей", "Альманах" };
		Title = sampleTitles[randomGenerator.Next(sampleTitles.Length)] + $" #{randomGenerator.Next(1, 100)}";
		Year = randomGenerator.Next(1990, DateTime.Now.Year + 1);
		Circulation = randomGenerator.Next(500, 50000);
		Keywords.Clear();
		Keywords.Add("издание");
		Keywords.Add("печатная продукция");
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}

		var other = (PrintedEdition)obj;
		return string.Equals(title, other.title, StringComparison.OrdinalIgnoreCase)
			&& year == other.year
			&& circulation == other.circulation
			&& string.Join("|", Keywords) == string.Join("|", other.Keywords);
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(title?.ToLowerInvariant(), year, circulation, string.Join("|", Keywords));
	}

	public int CompareTo(object obj)
	{
		if (obj is not PrintedEdition other)
		{
			throw new ArgumentException("Объект не является типом PrintedEdition.");
		}

		return string.Compare(Title, other.Title, StringComparison.OrdinalIgnoreCase);
	}

	public PrintedEdition ShallowCopy()
	{
		return (PrintedEdition)MemberwiseClone();
	}

	public virtual object Clone()
	{
		return new PrintedEdition(this);
	}

	protected static int ReadInt(string prompt)
	{
		int value;
		Console.Write(prompt);

		while (!int.TryParse(Console.ReadLine(), out value))
		{
			Console.Write("Некорректный ввод. Введите целое число: ");
		}

		return value;
	}
}

public class Book : PrintedEdition
{
	protected string author;
	protected int pagesCount;

	public string Author
	{
		get => author;
		set => author = string.IsNullOrWhiteSpace(value)
			? "Неизвестный автор"
			: value.Trim();
	}

	public int PagesCount
	{
		get => pagesCount;
		set => pagesCount = value > 0
			? value
			: 10;
	}

	public Book() : base()
	{
		Author = "Неизвестный автор";
		PagesCount = 100;
	}

	public Book(string title, int year, int circulation, string author, int pagesCount)
		: base(title, year, circulation)
	{
		Author = author;
		PagesCount = pagesCount;
	}

	public Book(Book other) : base(other)
	{
		Author = other?.Author ?? "Неизвестный автор";
		PagesCount = other?.PagesCount ?? 100;
	}

	public override void Show()
	{
		Console.WriteLine($"[Книга] \"{title}\", автор: {author}, год: {year}, стр.: {pagesCount}, тираж: {circulation}");
	}

	public new void ShowNonVirtual()
	{
		Console.WriteLine($"(Невиртуальный вызов Book) \"{title}\", автор: {author}");
	}

	public override void Init()
	{
		base.Init();
		Console.Write("Введите автора: ");
		Author = Console.ReadLine();
		PagesCount = ReadInt("Введите количество страниц (> 0): ");
	}

	public override void RandomInit()
	{
		base.RandomInit();
		string[] authors = { "А. Пушкин", "М. Булгаков", "Ф. Достоевский", "И. Тургенев" };
		string[] bookTitles = { "Путь к вершине", "Зимний вечер", "Тихая гавань", "Письма в прошлое" };
		Title = bookTitles[randomGenerator.Next(bookTitles.Length)];
		Author = authors[randomGenerator.Next(authors.Length)];
		PagesCount = randomGenerator.Next(80, 900);
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		var other = (Book)obj;

		return base.Equals(other)
			&& string.Equals(author, other.author, StringComparison.OrdinalIgnoreCase)
			&& pagesCount == other.pagesCount;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(base.GetHashCode(), author?.ToLowerInvariant(), pagesCount);
	}

	public override object Clone()
	{
		return new Book(this);
	}
}

public class Magazine : PrintedEdition
{
	protected int issueNumber;
	protected int issuesPerYear;

	public int IssueNumber
	{
		get => issueNumber;
		set => issueNumber = value > 0
			? value
			: 1;
	}

	public int IssuesPerYear
	{
		get => issuesPerYear;
		set => issuesPerYear = (value >= 1 && value <= 52)
			? value
			: 12;
	}

	public Magazine() : base()
	{
		IssueNumber = 1;
		IssuesPerYear = 12;
	}

	public Magazine(string title, int year, int circulation, int issueNumber, int issuesPerYear)
		: base(title, year, circulation)
	{
		IssueNumber = issueNumber;
		IssuesPerYear = issuesPerYear;
	}

	public Magazine(Magazine other) : base(other)
	{
		IssueNumber = other?.IssueNumber ?? 1;
		IssuesPerYear = other?.IssuesPerYear ?? 12;
	}

	public override void Show()
	{
		Console.WriteLine($"[Журнал] \"{title}\", №{issueNumber} ({issuesPerYear} в год), год: {year}, тираж: {circulation}");
	}

	public new void ShowNonVirtual()
	{
		Console.WriteLine($"(Невиртуальный вызов Magazine) \"{title}\", №{issueNumber}");
	}

	public override void Init()
	{
		base.Init();
		IssueNumber = ReadInt("Введите номер выпуска (> 0): ");
		IssuesPerYear = ReadInt("Введите количество выпусков в год (1..52): ");
	}

	public override void RandomInit()
	{
		base.RandomInit();
		string[] magazineTitles = { "Мир технологий", "Наука и жизнь", "Вокруг света", "Современный код" };
		Title = magazineTitles[randomGenerator.Next(magazineTitles.Length)];
		IssueNumber = randomGenerator.Next(1, 25);
		IssuesPerYear = randomGenerator.Next(4, 25);
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		var other = (Magazine)obj;

		return base.Equals(other)
			&& issueNumber == other.issueNumber
			&& issuesPerYear == other.issuesPerYear;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(base.GetHashCode(), issueNumber, issuesPerYear);
	}

	public override object Clone()
	{
		return new Magazine(this);
	}
}

public class Textbook : Book
{
	protected string subject;
	protected int copiesInStock;

	public string Subject
	{
		get => subject;
		set => subject = string.IsNullOrWhiteSpace(value)
			? "Общий курс"
			: value.Trim();
	}

	public int CopiesInStock
	{
		get => copiesInStock;
		set => copiesInStock = value >= 0
			? value
			: 0;
	}

	public Textbook() : base()
	{
		Subject = "Информатика";
		CopiesInStock = 10;
	}

	public Textbook(
		string title,
		int year,
		int circulation,
		string author,
		int pagesCount,
		string subject,
		int copiesInStock)
		: base(title, year, circulation, author, pagesCount)
	{
		Subject = subject;
		CopiesInStock = copiesInStock;
	}

	public Textbook(Textbook other) : base(other)
	{
		Subject = other?.Subject ?? "Общий курс";
		CopiesInStock = other?.CopiesInStock ?? 10;
	}

	public override void Show()
	{
		Console.WriteLine($"[Учебник] \"{title}\" ({subject}), автор: {author}, год: {year}, экз.: {copiesInStock}, тираж: {circulation}");
	}

	public new void ShowNonVirtual()
	{
		Console.WriteLine($"(Невиртуальный вызов Textbook) \"{title}\", предмет: {subject}");
	}

	public override void Init()
	{
		base.Init();
		Console.Write("Введите учебный предмет: ");
		Subject = Console.ReadLine();
		CopiesInStock = ReadInt("Введите количество экземпляров (>= 0): ");
	}

	public override void RandomInit()
	{
		base.RandomInit();
		string[] subjects = { "Алгоритмы", "Базы данных", "Математический анализ", "Операционные системы" };
		Title = $"Учебник: {subjects[randomGenerator.Next(subjects.Length)]}";
		Subject = subjects[randomGenerator.Next(subjects.Length)];
		CopiesInStock = randomGenerator.Next(5, 120);
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		var other = (Textbook)obj;

		return base.Equals(other)
			&& string.Equals(subject, other.subject, StringComparison.OrdinalIgnoreCase)
			&& copiesInStock == other.copiesInStock;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(base.GetHashCode(), subject?.ToLowerInvariant(), copiesInStock);
	}

	public override object Clone()
	{
		return new Textbook(this);
	}
}

public class StationeryItem : IInit
{
	private string name;
	private double price;
	private static Random random = new Random();

	public string Name
	{
		get => name;
		set => name = string.IsNullOrWhiteSpace(value)
			? "Канцелярский товар"
			: value.Trim();
	}

	public double Price
	{
		get => price;
		set => price = value >= 0
			? value
			: 0;
	}

	public StationeryItem()
	{
		Name = "Блокнот";
		Price = 150.0;
	}

	public StationeryItem(string name, double price)
	{
		Name = name;
		Price = price;
	}

	public void Init()
	{
		Console.Write("Введите наименование канцелярского товара: ");
		Name = Console.ReadLine();
		Console.Write("Введите цену: ");
		double parsedPrice;
		while (!double.TryParse(Console.ReadLine(), out parsedPrice))
		{
			Console.Write("Ошибка ввода. Введите число: ");
		}
		Price = parsedPrice;
	}

	public void RandomInit()
	{
		string[] items = { "Закладка магнитная", "Обложка для учебника", "Маркер текстовый", "Блокнот в линейку" };
		Name = items[random.Next(items.Length)];
		Price = Math.Round(random.NextDouble() * 400 + 30, 2);
	}

	public void Show()
	{
		Console.WriteLine($"[Вне иерархии — Канцтовары] {name}, цена: {price:F2} руб.");
	}
}

public class SortByYearComparer : IComparer
{
	public int Compare(object x, object y)
	{
		if (x is not PrintedEdition first || y is not PrintedEdition second)
		{
			throw new ArgumentException("Ожидаются объекты типа PrintedEdition.");
		}

		return first.Year.CompareTo(second.Year);
	}
}
