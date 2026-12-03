namespace AdventOfCode.Common;

public readonly record struct Point(int X, int Y)
{
    public static readonly Point Zero = new(0, 0);
    public static readonly Point Up = new(0, -1);
    public static readonly Point Down = new(0, 1);
    public static readonly Point Left = new(-1, 0);
    public static readonly Point Right = new(1, 0);
    public static readonly Point UpLeft = Up + Left;
    public static readonly Point UpRight = Up + Right;
    public static readonly Point DownLeft = Down + Left;
    public static readonly Point DownRight = Down + Right;

    public static readonly IReadOnlyList<Point> Directions4 = [Up, Right, Down, Left];

    public static readonly IReadOnlyList<Point> Directions8 =
        [Up, UpRight, Right, DownRight, Down, DownLeft, Left, UpLeft];

    public static readonly IReadOnlyList<Point> Diagonals = [UpRight, DownRight, DownLeft, UpLeft];

    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
    public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);
    public static Point operator -(Point a) => new(-a.X, -a.Y);
    public static Point operator *(Point a, int scale) => new(a.X * scale, a.Y * scale);
    public static Point operator *(int scale, Point a) => a * scale;

    public int ManhattanLength => Math.Abs(X) + Math.Abs(Y);

    public int ManhattanDistance(Point other) => (this - other).ManhattanLength;

    public int ChebyshevDistance(Point other) => Math.Max(Math.Abs(X - other.X), Math.Abs(Y - other.Y));

    public Point RotateClockwise() => new(-Y, X);

    public Point RotateAntiClockwise() => new(Y, -X);

    public IEnumerable<Point> Neighbours4() => Around(this, Directions4);

    public IEnumerable<Point> Neighbours8() => Around(this, Directions8);

    private static IEnumerable<Point> Around(Point centre, IEnumerable<Point> directions) =>
        directions.Select(d => centre + d);

    public IEnumerable<Point> Ray(Point direction)
    {
        for (var p = this; ; p += direction)
            yield return p;
    }

    public static Point FromChar(char c) => char.ToUpperInvariant(c) switch
    {
        '^' or 'U' or 'N' => Up,
        'V' or 'D' or 'S' => Down,
        '<' or 'L' or 'W' => Left,
        '>' or 'R' or 'E' => Right,
        _ => throw new ArgumentOutOfRangeException(nameof(c), c, "Not a direction")
    };

    public override string ToString() => $"({X},{Y})";
}
