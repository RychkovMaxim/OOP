using System;
using System.Drawing;
using System.Globalization;
using System.Text;

public class Program
{
	private const int MaxArraySize = 20;

	public static void Main()
	{
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		Console.OutputEncoding = Encoding.UTF8;
		Console.InputEncoding = Encoding.UTF8;
		var choice = -1;
		do
		{
			choice = ConsoleUI.ShowMenu(
				"Вариант 9 (Point)",
				"Часть 1. Класс Point",
				"Часть 2. Перегруженные операции",
				"Часть 3. Класс-коллекция PointArray",
				"Выход");
			try
			{
				switch (choice)
				{
					case 1:
						RunPartOne();
						break;
					case 2:
						RunPartTwo();
						break;
					case 3:
						RunPartThree();
						break;
				}
			}
			catch (Exception exception)
			{
				ConsoleUI.ShowError(exception.Message);
			}
		}
		while (choice != 4);
	}

	public static Point FindClosestToOrigin(PointArray points)
	{
		if (points is null || points.Length == 0)
			throw new ArgumentException("Массив точек пуст.");
		var closest = points[0];
		for (var i = 1; i < points.Length; i++)
		{
			if (points[i].GetDistanceToOrigin() < closest.GetDistanceToOrigin())
				closest = points[i];
		}
		return closest;
	}

	private static void RunPartOne()
	{
		ConsoleUI.ShowTitle("Часть 1. Класс Point");
		var origin = new Point();
		var userPoint = ConsoleUI.ReadPoint("Введите координаты точки:");
		var copy = new Point(userPoint);
		ConsoleUI.ShowPoint("Точка по умолчанию", origin);
		ConsoleUI.ShowPoint("Введённая точка", userPoint);
		ConsoleUI.ShowPoint("Копия введённой точки", copy);
		ConsoleUI.ShowNumber(
			"Расстояние до начала координат (статическая функция)",
			Point.CalculateDistanceToOrigin(userPoint));
		ConsoleUI.ShowNumber(
			"Расстояние до начала координат (метод класса)",
			userPoint.GetDistanceToOrigin());
		ConsoleUI.ShowObjectsCount();
	}

	private static void RunPartTwo()
	{
		ConsoleUI.ShowTitle("Часть 2. Перегруженные операции");
		var point = ConsoleUI.ReadPoint("Введите точку p:");
		var other = ConsoleUI.ReadPoint("Введите точку q:");
		var number = ConsoleUI.ReadInt("Введите целое число n: ");
		ConsoleUI.ShowPoint("p", point);
		ConsoleUI.ShowPoint("q", other);
		var decremented = point;
		--decremented;
		ConsoleUI.ShowPoint("--p (x и y уменьшены на 1)", decremented);
		ConsoleUI.ShowPoint("-p (x и y поменялись местами)", -point);
		int integerX = point;
		ConsoleUI.ShowNumber("(int)p — целая часть x (неявное приведение)", integerX);
		ConsoleUI.ShowNumber("(double)p — координата y (явное приведение)", (double)point);
		ConsoleUI.ShowPoint("p - n (уменьшается x)", point - number);
		ConsoleUI.ShowPoint("n - p (уменьшается y)", number - point);
		ConsoleUI.ShowNumber("p - q (расстояние между точками)", point - other);
		ConsoleUI.ShowObjectsCount();
	}

	private static void RunPartThree()
	{
		ConsoleUI.ShowTitle("Часть 3. Класс-коллекция PointArray");
		var points = new PointArray();
		var choice = -1;
		do
		{
			choice = ConsoleUI.ShowMenu(
				"МАССИВ ТОЧЕК",
				"Создать пустой массив",
				"Создать массив со случайными значениями",
				"Создать массив, введя точки с клавиатуры",
				"Показать элементы массива",
				"Обратиться к элементу по индексу",
				"Найти точку, ближайшую к началу координат",
				"Показать количество созданных объектов",
				"Назад");
			try
			{
				points = ProcessPartThreeChoice(choice, points);
			}
			catch (ArgumentException exception)
			{
				ConsoleUI.ShowError(exception.Message);
			}
		}
		while (choice != 8);
	}

	private static PointArray ProcessPartThreeChoice(int choice, PointArray points)
	{
		switch (choice)
		{
			case 1:
				points = new PointArray();
				ConsoleUI.ShowPoints(points);
				break;
			case 2:
				points = CreateRandomArray();
				ConsoleUI.ShowPoints(points);
				break;
			case 3:
				points = CreateArrayFromKeyboard();
				ConsoleUI.ShowPoints(points);
				break;
			case 4:
				ConsoleUI.ShowPoints(points);
				break;
			case 5:
				ShowElementByIndex(points);
				break;
			case 6:
				ShowClosestPoint(points);
				break;
			case 7:
				ConsoleUI.ShowObjectsCount();
				break;
		}
		return points;
	}

	private static PointArray CreateRandomArray()
	{
		var size = ConsoleUI.ReadInt($"Количество точек (1-{MaxArraySize}): ", 1, MaxArraySize);
		var minValue = ConsoleUI.ReadDouble("Минимальное значение координат: ");
		var maxValue = ConsoleUI.ReadDouble("Максимальное значение координат: ");
		return new PointArray(size, minValue, maxValue);
	}

	private static PointArray CreateArrayFromKeyboard()
	{
		var size = ConsoleUI.ReadInt($"Количество точек (1-{MaxArraySize}): ", 1, MaxArraySize);
		return new PointArray(ConsoleUI.ReadPoints(size));
	}

	private static void ShowElementByIndex(PointArray points)
	{
		var index = ConsoleUI.ReadInt("Индекс элемента: ");
		ConsoleUI.ShowPoint($"Элемент [{index}]", points[index]);
	}

	private static void ShowClosestPoint(PointArray points)
	{
		if (points.Length == 0)
		{
			ConsoleUI.ShowMessage("Массив пустой, искать нечего.");
			return;
		}
		var closest = FindClosestToOrigin(points);
		ConsoleUI.ShowPoint("Точка, ближайшая к началу координат", closest);
		ConsoleUI.ShowNumber("Расстояние до начала координат", closest.GetDistanceToOrigin());
	}
}
