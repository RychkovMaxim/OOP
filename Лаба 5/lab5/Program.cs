using System;
using System.Globalization;
using System.Text.RegularExpressions;

public class Program
{
	private const int maxSize = 20;
	private const int minValue = -100;
	private const int maxValue = 100;
	private const string sentencePattern =
		@"(?<lead>[\s,;:]*)(?<body>[^\s.!?,;:](?:[^.!?]*[^\s.!?,;:])?)(?<tail>[\s,;:]*)!";
	private const string separatorsPattern = @"([\s,;:]+)";

	private static readonly Random random = new();
	private static readonly string[] testLines =
	{
		"В лесу родилась елочка! В лесу она росла. Зимой и летом стройная, зеленая была!",
		"Привет, мир! Как дела? Всё хорошо! Спасибо.",
		"Нет восклицательных знаков. Совсем нет?",
		"Один!",
		"  Много   пробелов  здесь  !  Конец."
	};

	public static void Main()
	{
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		Console.OutputEncoding = System.Text.Encoding.UTF8;
		Console.InputEncoding = System.Text.Encoding.UTF8;
		var matrix = new int[0, 0];
		var jagged = new int[0][];
		var text = string.Empty;
		var choice = -1;
		do
		{
			choice = ReadMenuChoice("ГЛАВНОЕ МЕНЮ", "Двумерный массив", "Рваный массив", "Строка", "Выход");
			try
			{
				switch (choice)
				{
					case 1:
						RunMatrixMenu(ref matrix);
						break;
					case 2:
						RunJaggedMenu(ref jagged);
						break;
					case 3:
						RunTextMenu(ref text);
						break;
				}
			}
			catch (Exception exception)
			{
				Console.WriteLine($"Ошибка: {exception.Message}");
			}
		}
		while (choice != 4);
	}

	private static int ReadMenuChoice(string title, params string[] items)
	{
		Console.WriteLine();
		Console.WriteLine($"      {title}      ");
		for (var i = 0; i < items.Length; i++)
			Console.WriteLine($"{i + 1}. {items[i]}");
		return ReadInt("?: ", 1, items.Length);
	}

	private static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
	{
		while (true)
		{
			Console.Write(prompt);
			try
			{
				var value = Convert.ToInt32(Console.ReadLine(), CultureInfo.InvariantCulture);
				if (value >= min && value <= max)
					return value;
				Console.WriteLine($"Ошибка: число должно быть от {min} до {max}.");
			}
			catch (FormatException)
			{
				Console.WriteLine("Ошибка: введено не целое число.");
			}
			catch (OverflowException)
			{
				Console.WriteLine("Ошибка: число слишком большое или слишком маленькое.");
			}
		}
	}

	private static void RunMatrixMenu(ref int[,] matrix)
	{
		var choice = -1;
		do
		{
			choice = ReadMenuChoice(
				"ДВУМЕРНЫЙ МАССИВ",
				"Ввести вручную",
				"Заполнить случайно",
				"Показать массив",
				"Удалить столбцы с нулями",
				"Назад");
			switch (choice)
			{
				case 1:
					matrix = FillManually(CreateMatrix());
					PrintArray(matrix);
					break;
				case 2:
					matrix = FillRandomly(CreateMatrix());
					PrintArray(matrix);
					break;
				case 3:
					PrintArray(matrix);
					break;
				case 4:
					RemoveZeroColumnsDialog(ref matrix);
					break;
			}
		}
		while (choice != 5);
	}

	private static void RunJaggedMenu(ref int[][] jagged)
	{
		var choice = -1;
		do
		{
			choice = ReadMenuChoice(
				"РВАНЫЙ МАССИВ",
				"Ввести вручную",
				"Заполнить случайно",
				"Показать массив",
				"Добавить строку с заданным номером",
				"Назад");
			switch (choice)
			{
				case 1:
					jagged = FillManually(CreateJaggedManually());
					PrintArray(jagged);
					break;
				case 2:
					jagged = FillRandomly(CreateJaggedRandomly());
					PrintArray(jagged);
					break;
				case 3:
					PrintArray(jagged);
					break;
				case 4:
					AddRowDialog(ref jagged);
					break;
			}
		}
		while (choice != 5);
	}

	private static void RunTextMenu(ref string text)
	{
		var choice = -1;
		do
		{
			choice = ReadMenuChoice(
				"СТРОКА",
				"Ввести с клавиатуры",
				"Выбрать из тестового массива",
				"Показать строку",
				"Перевернуть предложения, оканчивающиеся на «!»",
				"Назад");
			switch (choice)
			{
				case 1:
					Console.Write("Введите строку: ");
					text = Console.ReadLine() ?? string.Empty;
					PrintText(text);
					break;
				case 2:
					text = ChooseTestLine();
					PrintText(text);
					break;
				case 3:
					PrintText(text);
					break;
				case 4:
					ProcessText(text);
					break;
			}
		}
		while (choice != 5);
	}

	private static int ReadRowsCount()
	{
		return ReadInt($"Количество строк (1-{maxSize}): ", 1, maxSize);
	}

	private static int[,] CreateMatrix()
	{
		var rows = ReadRowsCount();
		var columns = ReadInt($"Количество столбцов (1-{maxSize}): ", 1, maxSize);
		return new int[rows, columns];
	}

	private static int[][] CreateJaggedManually()
	{
		var rows = ReadRowsCount();
		var jagged = new int[rows][];
		for (var i = 0; i < rows; i++)
			jagged[i] = new int[ReadInt($"Длина строки {i + 1} (1-{maxSize}): ", 1, maxSize)];
		return jagged;
	}

	private static int[][] CreateJaggedRandomly()
	{
		var rows = ReadRowsCount();
		var minLength = ReadInt($"Минимальная длина строки (1-{maxSize}): ", 1, maxSize);
		var maxLength = ReadInt($"Максимальная длина строки ({minLength}-{maxSize}): ", minLength, maxSize);
		var jagged = new int[rows][];
		for (var i = 0; i < rows; i++)
			jagged[i] = new int[random.Next(minLength, maxLength + 1)];
		return jagged;
	}

	private static int[,] FillManually(int[,] arr)
	{
		for (var i = 0; i < arr.GetLength(0); i++)
		{
			for (var j = 0; j < arr.GetLength(1); j++)
				arr[i, j] = ReadInt($"a[{i},{j}]: ");
		}
		return arr;
	}

	private static int[][] FillManually(int[][] arr)
	{
		for (var i = 0; i < arr.Length; i++)
		{
			for (var j = 0; j < arr[i].Length; j++)
				arr[i][j] = ReadInt($"a[{i},{j}]: ");
		}
		return arr;
	}

	private static int[] FillManually(int[] arr)
	{
		for (var j = 0; j < arr.Length; j++)
			arr[j] = ReadInt($"a[{j}]: ");
		return arr;
	}

	private static int[,] FillRandomly(int[,] arr, int min = -2, int max = 2)
	{
		for (var i = 0; i < arr.GetLength(0); i++)
		{
			for (var j = 0; j < arr.GetLength(1); j++)
				arr[i, j] = random.Next(min, max + 1);
		}
		return arr;
	}

	private static int[][] FillRandomly(int[][] arr, int min = minValue, int max = maxValue)
	{
		for (var i = 0; i < arr.Length; i++)
		{
			for (var j = 0; j < arr[i].Length; j++)
				arr[i][j] = random.Next(min, max + 1);
		}
		return arr;
	}

	private static int[] FillRandomly(int[] arr, int min = minValue, int max = maxValue)
	{
		for (var j = 0; j < arr.Length; j++)
			arr[j] = random.Next(min, max + 1);
		return arr;
	}

	private static bool IsEmpty(int[,] arr)
	{
		return arr.Length == 0;
	}

	private static bool IsEmpty(int[][] arr)
	{
		return arr.Length == 0;
	}

	private static void PrintArray(int[,] arr)
	{
		if (IsEmpty(arr))
		{
			PrintEmptyArrayMessage();
			return;
		}
		for (var i = 0; i < arr.GetLength(0); i++)
		{
			for (var j = 0; j < arr.GetLength(1); j++)
			{
				var element = arr[i, j];
				Console.Write($"{element,6}");
			}
			Console.WriteLine();
		}
	}

	private static void PrintArray(int[][] arr)
	{
		if (IsEmpty(arr))
		{
			PrintEmptyArrayMessage();
			return;
		}
		foreach (var row in arr)
		{
			foreach (var element in row)
				Console.Write($"{element,6}");
			Console.WriteLine();
		}
	}

	private static void PrintEmptyArrayMessage()
	{
		Console.WriteLine("Массив пустой.");
	}

	private static void RemoveZeroColumnsDialog(ref int[,] matrix)
	{
		if (IsEmpty(matrix))
		{
			Console.WriteLine("Ошибка: массив пустой, удалять нечего.");
			return;
		}
		matrix = RemoveZeroColumns(matrix, out var removedCount);
		if (removedCount == 0)
		{
			Console.WriteLine("Столбцов с нулями нет, массив не изменён.");
			return;
		}
		Console.WriteLine($"Удалено столбцов: {removedCount}.");
		PrintArray(matrix);
	}

	private static int[,] RemoveZeroColumns(int[,] arr, out int removedCount)
	{
		var rows = arr.GetLength(0);
		var columns = arr.GetLength(1);
		var keptColumns = new int[columns];
		var keptCount = 0;
		for (var j = 0; j < columns; j++)
		{
			if (!HasZeroInColumn(arr, j))
			{
				keptColumns[keptCount] = j;
				keptCount++;
			}
		}
		var result = new int[rows, keptCount];
		for (var i = 0; i < rows; i++)
		{
			for (var k = 0; k < keptCount; k++)
				result[i, k] = arr[i, keptColumns[k]];
		}
		removedCount = columns - keptCount;
		return result;
	}

	private static bool HasZeroInColumn(int[,] arr, int column)
	{
		for (var i = 0; i < arr.GetLength(0); i++)
		{
			if (arr[i, column] == 0)
				return true;
		}
		return false;
	}

	private static void AddRowDialog(ref int[][] jagged)
	{
		var position = ReadInt(
			$"Номер новой строки (1-{jagged.Length + 1}): ",
			1,
			jagged.Length + 1);
		var length = ReadInt($"Длина новой строки (1-{maxSize}): ", 1, maxSize);
		var newRow = new int[length];
		var fillMode = ReadInt("Заполнить строку: 1 - вручную, 2 - случайно: ", 1, 2);
		if (fillMode == 1)
			FillManually(newRow);
		else
			FillRandomly(newRow);
		InsertRow(ref jagged, position, newRow);
		Console.WriteLine("Строка добавлена.");
		PrintArray(jagged);
	}

	private static void InsertRow(ref int[][] arr, int position, int[] newRow)
	{
		if (position < 1 || position > arr.Length + 1)
			throw new ArgumentOutOfRangeException(nameof(position), "Недопустимый номер строки.");
		var index = position - 1;
		var result = new int[arr.Length + 1][];
		Array.Copy(arr, 0, result, 0, index);
		result[index] = newRow;
		Array.Copy(arr, index, result, index + 1, arr.Length - index);
		arr = result;
	}

	private static string ChooseTestLine()
	{
		for (var i = 0; i < testLines.Length; i++)
			Console.WriteLine($"{i + 1}. {testLines[i]}");
		var number = ReadInt($"Номер строки (1-{testLines.Length}): ", 1, testLines.Length);
		return testLines[number - 1];
	}

	private static void PrintText(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			Console.WriteLine("Строка пустая.");
			return;
		}
		Console.WriteLine($"Строка: {text}");
	}

	private static void ProcessText(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			Console.WriteLine("Ошибка: строка пустая, обрабатывать нечего.");
			return;
		}
		var sentencesCount = Regex.Matches(text, sentencePattern).Count;
		if (sentencesCount == 0)
		{
			Console.WriteLine("Предложений, оканчивающихся на «!», нет. Строка не изменилась.");
			return;
		}
		Console.WriteLine($"Исходная строка: {text}");
		Console.WriteLine($"Результат:       {ReverseExclamatorySentences(text)}");
		Console.WriteLine($"Перевёрнуто предложений: {sentencesCount}.");
	}

	private static string ReverseExclamatorySentences(string text)
	{
		return Regex.Replace(text, sentencePattern, ReverseSentence);
	}

	private static string ReverseSentence(Match match)
	{
		var reversedBody = ReverseWordOrder(match.Groups["body"].Value);
		return match.Groups["lead"].Value
			+ reversedBody
			+ match.Groups["tail"].Value
			+ "!";
	}

	private static string ReverseWordOrder(string sentence)
	{
		var parts = Regex.Split(sentence, separatorsPattern);
		if (parts.Length == 1)
			return sentence;
		var firstWord = parts[0];
		var isCapitalized = char.IsUpper(firstWord[0]);
		ReverseRange(parts, 0, parts.Length - 1);
		var result = string.Concat(parts);
		if (!isCapitalized)
			return result;
		var lastWordStart = result.Length - firstWord.Length;
		return char.ToUpper(result[0])
			+ result.Substring(1, lastWordStart - 1)
			+ char.ToLower(result[lastWordStart])
			+ result.Substring(lastWordStart + 1);
	}

	private static void ReverseRange(string[] items, int left, int right)
	{
		if (left >= right)
			return;
		var temp = items[left];
		items[left] = items[right];
		items[right] = temp;
		ReverseRange(items, left + 1, right - 1);
	}
}