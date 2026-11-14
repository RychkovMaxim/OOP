using System;
using System.Drawing;
using System.Text;

public class PointArray
{
	private static int count;
	private static readonly Random random = new Random();

	private Point[] arr;

	public static int Count => count;

	public int Length => arr.Length;

	private Point[] Items
	{
		get => arr;
		set => arr = value;
	}

	public PointArray()
		: this(new Point[0])
	{
	}

	public PointArray(int size, double minValue, double maxValue)
		: this(CreateRandomPoints(size, minValue, maxValue))
	{
	}

	public PointArray(Point[] points)
	{
		if (points is null)
			throw new ArgumentException("Массив точек не задан.");
		Items = CopyPoints(points);
		count++;
	}

	public Point this[int index]
	{
		get
		{
			CheckIndex(index);
			return arr[index];
		}
		set
		{
			CheckIndex(index);
			if (value is null)
				throw new ArgumentException("Нельзя записать пустую точку.");
			arr[index] = value;
		}
	}

	public string GetElementsText()
	{
		if (Length == 0)
			return "Массив пустой.";
		var builder = new StringBuilder();
		for (var i = 0; i < Length; i++)
			builder.AppendLine($"[{i}] {arr[i]}");
		return builder.ToString().TrimEnd();
	}

	private static Point[] CreateRandomPoints(int size, double minValue, double maxValue)
	{
		if (size < 0)
			throw new ArgumentException("Размер массива не может быть отрицательным.");
		if (minValue > maxValue)
			throw new ArgumentException("Минимум не может быть больше максимума.");
		var points = new Point[size];
		for (var i = 0; i < size; i++)
		{
			var pointX = GetRandomCoordinate(minValue, maxValue);
			var pointY = GetRandomCoordinate(minValue, maxValue);
			points[i] = new Point(pointX, pointY);
		}
		return points;
	}

	private static double GetRandomCoordinate(double minValue, double maxValue)
	{
		return Math.Round(minValue + random.NextDouble() * (maxValue - minValue), 1);
	}

	private static Point[] CopyPoints(Point[] points)
	{
		var copy = new Point[points.Length];
		for (var i = 0; i < points.Length; i++)
		{
			if (points[i] is null)
				throw new ArgumentException("Массив содержит пустую точку.");
			copy[i] = points[i];
		}
		return copy;
	}

	private void CheckIndex(int index)
	{
		if (index < 0 || index >= arr.Length)
			throw new ArgumentException($"Индекс {index} выходит за границы массива (длина массива: {arr.Length}).");
	}
}
