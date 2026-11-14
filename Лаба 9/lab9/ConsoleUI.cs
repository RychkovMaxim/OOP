using System;
using System.Globalization;

public static class ConsoleUI
{
	public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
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

	public static double ReadDouble(string prompt)
	{
		while (true)
		{
			Console.Write(prompt);
			try
			{
				var value = double.Parse(Console.ReadLine() ?? string.Empty, NumberStyles.Float, CultureInfo.InvariantCulture);
				if (!double.IsNaN(value) && !double.IsInfinity(value))
					return value;
				Console.WriteLine("Ошибка: число должно быть конечным.");
			}
			catch (FormatException)
			{
				Console.WriteLine("Ошибка: введено не число.");
			}
			catch (OverflowException)
			{
				Console.WriteLine("Ошибка: число слишком большое.");
			}
		}
	}

	public static Point ReadPoint(string title)
	{
		Console.WriteLine(title);
		var x = ReadDouble("  x = ");
		var y = ReadDouble("  y = ");
		return new Point(x, y);
	}

	public static Point[] ReadPoints(int size)
	{
		var points = new Point[size];
		for (var i = 0; i < size; i++)
			points[i] = ReadPoint($"Точка {i + 1}:");
		return points;
	}

	public static int ShowMenu(string title, params string[] items)
	{
		Console.WriteLine();
		Console.WriteLine($"\t{title}\t");
		for (var i = 0; i < items.Length; i++)
			Console.WriteLine($"{i + 1}. {items[i]}");
		return ReadInt("?: ", 1, items.Length);
	}

	public static void ShowTitle(string title)
	{
		Console.WriteLine();
		Console.WriteLine($"\t{title}\t");
	}

	public static void ShowMessage(string message)
	{
		Console.WriteLine(message);
	}

	public static void ShowError(string message)
	{
		Console.WriteLine($"Ошибка: {message}");
	}

	public static void ShowPoint(string name, Point point)
	{
		Console.WriteLine($"{name}: {point}");
	}

	public static void ShowNumber(string name, double number)
	{
		Console.WriteLine($"{name}: {number.ToString("0.####", CultureInfo.InvariantCulture)}");
	}

	public static void ShowPoints(PointArray points)
	{
		Console.WriteLine(points.GetElementsText());
	}

	public static void ShowObjectsCount()
	{
		Console.WriteLine($"Создано объектов Point: {Point.Count}");
		Console.WriteLine($"Создано объектов PointArray: {PointArray.Count}");
	}
}
