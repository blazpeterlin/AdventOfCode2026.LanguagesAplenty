public readonly record struct GridPoint(int X, int Y);

public readonly record struct GridNode(bool IsWall);

public enum GridSide { Left, Top, Right, Bottom }

public readonly record struct WeightedGridNode(
    long? LeftToTop = null,
    long? LeftToRight = null,
    long? LeftToBottom = null,
    long? TopToRight = null,
    long? TopToBottom = null,
    long? RightToBottom = null)
{
    public long? CostBetween(GridSide from, GridSide to) => (from, to) switch
    {
        (GridSide.Left, GridSide.Top) or (GridSide.Top, GridSide.Left) => LeftToTop,
        (GridSide.Left, GridSide.Right) or (GridSide.Right, GridSide.Left) => LeftToRight,
        (GridSide.Left, GridSide.Bottom) or (GridSide.Bottom, GridSide.Left) => LeftToBottom,
        (GridSide.Top, GridSide.Right) or (GridSide.Right, GridSide.Top) => TopToRight,
        (GridSide.Top, GridSide.Bottom) or (GridSide.Bottom, GridSide.Top) => TopToBottom,
        (GridSide.Right, GridSide.Bottom) or (GridSide.Bottom, GridSide.Right) => RightToBottom,
        _ => null
    };
}

public readonly record struct WeightedGridState(GridPoint Point, GridSide Side);

public sealed class WeightedGridSearchResult
{
    private readonly Dictionary<WeightedGridState, long> costs;
    private readonly Dictionary<WeightedGridState, WeightedGridState> predecessors;

    internal WeightedGridSearchResult(WeightedGridState start, Dictionary<WeightedGridState, long> costs,
        Dictionary<WeightedGridState, WeightedGridState> predecessors)
    {
        Start = start;
        this.costs = costs;
        this.predecessors = predecessors;
    }

    public WeightedGridState Start { get; }
    public IReadOnlyDictionary<WeightedGridState, long> Costs => costs;
    public IReadOnlyDictionary<WeightedGridState, WeightedGridState> Predecessors => predecessors;

    public bool TryGetPath(WeightedGridState destination, out List<WeightedGridState> path)
    {
        path = [];
        if (!costs.ContainsKey(destination))
            return false;

        for (var state = destination; state != Start; state = predecessors[state])
            path.Add(state);

        path.Add(Start);
        path.Reverse();
        return true;
    }
}

public sealed class GridSearchResult
{
    private readonly Dictionary<GridPoint, long> costs;
    private readonly Dictionary<GridPoint, GridPoint> predecessors;

    internal GridSearchResult(GridPoint start, Dictionary<GridPoint, long> costs, Dictionary<GridPoint, GridPoint> predecessors)
    {
        Start = start;
        this.costs = costs;
        this.predecessors = predecessors;
    }

    public GridPoint Start { get; }
    public IReadOnlyDictionary<GridPoint, long> Costs => costs;
    public IReadOnlyDictionary<GridPoint, GridPoint> Predecessors => predecessors;

    public bool TryGetPath(GridPoint destination, out List<GridPoint> path)
    {
        path = [];
        if (!costs.ContainsKey(destination))
            return false;

        for (var point = destination; point != Start; point = predecessors[point])
            path.Add(point);

        path.Add(Start);
        path.Reverse();
        return true;
    }
}

public static class GraphAlgorithmsVibed
{
    private static readonly (int X, int Y)[] Directions = [(0, -1), (-1, 0), (1, 0), (0, 1)];

    public static GridSearchResult Find(IReadOnlyDictionary<GridPoint, GridNode> grid, GridPoint start)
    {
        ArgumentNullException.ThrowIfNull(grid);
        if (!grid.TryGetValue(start, out var startNode) || startNode.IsWall)
            throw new ArgumentException("The start must be a non-wall node in the grid.", nameof(start));

        var costs = new Dictionary<GridPoint, long> { [start] = 0 };
        var predecessors = new Dictionary<GridPoint, GridPoint>();
        var queue = new Queue<GridPoint>();
        queue.Enqueue(start);

        while (queue.TryDequeue(out var current))
        {
            foreach (var (dx, dy) in Directions)
            {
                var neighbor = Offset(current, dx, dy);
                if (neighbor is not GridPoint next || !grid.TryGetValue(next, out var node) || node.IsWall || costs.ContainsKey(next))
                    continue;

                costs[next] = costs[current] + 1;
                predecessors[next] = current;
                queue.Enqueue(next);
            }
        }

        return new GridSearchResult(start, costs, predecessors);
    }

    public static WeightedGridSearchResult FindWeighted(
        IReadOnlyDictionary<GridPoint, WeightedGridNode> grid, WeightedGridState start)
    {
        ArgumentNullException.ThrowIfNull(grid);
        if (!grid.ContainsKey(start.Point) || !Enum.IsDefined(start.Side))
            throw new ArgumentException("The start must identify a side of a node in the grid.", nameof(start));

        foreach (var node in grid.Values)
        {
            if (node.LeftToTop < 0 || node.LeftToRight < 0 || node.LeftToBottom < 0 ||
                node.TopToRight < 0 || node.TopToBottom < 0 || node.RightToBottom < 0)
                throw new ArgumentException("Traversal costs must be non-negative.", nameof(grid));
        }

        var costs = new Dictionary<WeightedGridState, long> { [start] = 0 };
        var predecessors = new Dictionary<WeightedGridState, WeightedGridState>();
        var overflowedStates = new HashSet<WeightedGridState>();
        var queue = new PriorityQueue<WeightedGridState, long>();
        queue.Enqueue(start, 0);

        while (queue.TryDequeue(out var current, out var currentCost))
        {
            if (currentCost != costs[current])
                continue;

            var node = grid[current.Point];
            foreach (var side in Enum.GetValues<GridSide>())
            {
                if (node.CostBetween(current.Side, side) is not long moveCost)
                    continue;

                var next = new WeightedGridState(current.Point, side);
                if (currentCost > long.MaxValue - moveCost)
                {
                    overflowedStates.Add(next);
                    continue;
                }

                Relax(next, currentCost + moveCost);
            }

            var (dx, dy, opposite) = current.Side switch
            {
                GridSide.Left => (-1, 0, GridSide.Right),
                GridSide.Top => (0, -1, GridSide.Bottom),
                GridSide.Right => (1, 0, GridSide.Left),
                GridSide.Bottom => (0, 1, GridSide.Top),
                _ => throw new InvalidOperationException("Invalid grid side.")
            };
            if (Offset(current.Point, dx, dy) is GridPoint neighbor && grid.ContainsKey(neighbor))
                Relax(new WeightedGridState(neighbor, opposite), currentCost);

            void Relax(WeightedGridState next, long nextCost)
            {
                if (costs.TryGetValue(next, out long previousCost) && previousCost <= nextCost)
                    return;

                costs[next] = nextCost;
                predecessors[next] = current;
                queue.Enqueue(next, nextCost);
            }
        }

        if (overflowedStates.Any(state => !costs.ContainsKey(state)))
            throw new OverflowException("A shortest path cost exceeds the maximum supported value.");

        return new WeightedGridSearchResult(start, costs, predecessors);
    }

    private static GridPoint? Offset(GridPoint point, int dx, int dy)
    {
        long x = (long)point.X + dx;
        long y = (long)point.Y + dy;
        if (x < int.MinValue || x > int.MaxValue || y < int.MinValue || y > int.MaxValue)
            return null;

        return new GridPoint((int)x, (int)y);
    }
}
