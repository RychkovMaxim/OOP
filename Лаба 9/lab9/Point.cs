using System;
using System.Globalization;

public class Point
{
	private static int count;

	private double x;
	private double y;

	public static int Count => count;

	public double X
	{
		get => x;
		set => x = value;
	}

	public double Y
	{
		get => y;
		set => y = value;
	}

	public Point()
		: this(0, 0)
	{
	}

	public Point(double x, double y)
	{
		X = x;
		Y = y;
		count++;
	}

	public Point(Point other)
		: this(other.X, other.Y)
	{
	}

	public static double CalculateDistanceToOrigin(Point point)
	{
		if (point is null)
			throw new ArgumentNullException(nameof(point));
		return Math.Sqrt(point.X * point.X + point.Y * point.Y);
	}

	public double GetDistanceToOrigin()
	{
		return Math.Sqrt(X * X + Y * Y);
	}

	public double GetDistanceTo(Point other)
	{
		if (other is null)
			throw new ArgumentNullException(nameof(other));
		var deltaX = X - other.X;
		var deltaY = Y - other.Y;
		return Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "({0:F2}; {1:F2})", X, Y);
	}

	public static Point operator --(Point point)
	{
		return new Point(point.X - 1, point.Y - 1);
	}

	public static Point operator -(Point point)
	{
		return new Point(point.Y, point.X);
	}

	public static Point operator -(Point point, int number)
	{
		return new Point(point.X - number, point.Y);
	}

	public static Point operator -(int number, Point point)
	{
		return new Point(point.X, point.Y - number);
	}

	public static double operator -(Point first, Point second)
	{
		return first.GetDistanceTo(second);
	}

	public static implicit operator int(Point point)
	{
		return (int)point.X;
	}

	public static explicit operator double(Point point)
	{
		return point.Y;
	}
}
