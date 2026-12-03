using System.Collections.Immutable;

namespace AdventOfCode.Common;

public static class Grid2D
{
    public static Grid2D<T> Parse<T>(string input, Func<char, T> cell) =>
        input.SplitByNewline(line => line.TrimEnd())
            .ToList()
            .Map(lines => lines.Select(l => l.Length).Distinct().Count() > 1
                ? throw new ArgumentException("Every row of a grid must be the same length", nameof(input))
                : new Grid2D<T>(
                    [.. lines.SelectMany(line => line.Select(cell))],
                    lines.FirstOrDefault()?.Length ?? 0,
                    lines.Count));

    public static Grid2D<char> Parse(string input) => Parse(input, c => c);

    public static Grid2D<T> Create<T>(int width, int height, Func<Point, T> cell) =>
        new([.. Enumerable.Range(0, height).SelectMany(y => Enumerable.Range(0, width).Select(x => cell(new Point(x, y))))],
            width, height);
}

public sealed record Grid2D<T>(ImmutableArray<T> Values, int Width, int Height)
{
    private int IndexOf(Point p) => p.Y * Width + p.X;

    private Point PointAt(int index) => new(index % Width, index / Width);

    public T this[Point p] =>
        InBounds(p) ? Values[IndexOf(p)] : throw new ArgumentOutOfRangeException(nameof(p), p, "Outside the grid");

    public T this[int x, int y] => this[new Point(x, y)];

    public bool InBounds(Point p) => p.X >= 0 && p.X < Width && p.Y >= 0 && p.Y < Height;

    public T GetOrDefault(Point p, T fallback) => InBounds(p) ? Values[IndexOf(p)] : fallback;

    public IEnumerable<Point> Points => Enumerable.Range(0, Values.Length).Select(PointAt);

    public IEnumerable<(Point Point, T Value)> Cells => Values.Select((v, i) => (PointAt(i), v));

    public IEnumerable<Point> Neighbours4(Point p) => p.Neighbours4().Where(InBounds);

    public IEnumerable<Point> Neighbours8(Point p) => p.Neighbours8().Where(InBounds);

    public IEnumerable<Point> RayFrom(Point start, Point direction) =>
        start.Ray(direction).Skip(1).TakeWhile(InBounds);

    public IEnumerable<Point> FindAll(Func<T, bool> predicate) =>
        Cells.Where(c => predicate(c.Value)).Select(c => c.Point);

    public IEnumerable<Point> FindAll(T value) => FindAll(v => EqualityComparer<T>.Default.Equals(v, value));

    public Point Find(T value) => FindAll(value).First();

    public IEnumerable<T> Row(int y) => Enumerable.Range(0, Width).Select(x => this[x, y]);

    public IEnumerable<T> Column(int x) => Enumerable.Range(0, Height).Select(y => this[x, y]);

    public IEnumerable<IEnumerable<T>> Rows => Enumerable.Range(0, Height).Select(Row);

    public IEnumerable<IEnumerable<T>> Columns => Enumerable.Range(0, Width).Select(Column);

    public Grid2D<T> With(Point p, T value) =>
        InBounds(p)
            ? this with { Values = Values.SetItem(IndexOf(p), value) }
            : throw new ArgumentOutOfRangeException(nameof(p), p, "Outside the grid");

    public Grid2D<T> With(IEnumerable<(Point Point, T Value)> changes) =>
        this with
        {
            Values = changes.Aggregate(Values.ToBuilder(), (b, c) =>
            {
                b[IndexOf(InBounds(c.Point) ? c.Point : throw new ArgumentOutOfRangeException(nameof(changes), c.Point, "Outside the grid"))] = c.Value;
                return b;
            }).ToImmutable()
        };

    public Grid2D<TOut> Select<TOut>(Func<Point, T, TOut> transform) =>
        new([.. Cells.Select(c => transform(c.Point, c.Value))], Width, Height);

    public Grid2D<TOut> Select<TOut>(Func<T, TOut> transform) => Select((_, v) => transform(v));

    public string Render(Func<T, char> draw) =>
        string.Join(Environment.NewLine, Rows.Select(r => new string([.. r.Select(draw)])));

    public bool Equals(Grid2D<T>? other) =>
        other is not null && Width == other.Width && Height == other.Height && Values.SequenceEqual(other.Values);

    public override int GetHashCode() =>
        Values.Aggregate(HashCode.Combine(Width, Height), (h, v) => HashCode.Combine(h, v));
}
