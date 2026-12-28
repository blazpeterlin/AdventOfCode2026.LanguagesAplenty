
using System.Net;

List<string> inputLines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "input.txt")).ToList();

string simplified = string.Join("\n", inputLines);
List<string> inputByRooms = simplified.Split("\n\n\n").ToList();
List<RoomInput> inputRooms =
    inputByRooms.Select(multiLine =>
    {
        var sections = multiLine.Split("\n\n");
        char key = sections[0][6];

        List<string> recurseSection = sections[1].Split("\n").ToList();
        List<string> wallSection = sections[2].Split("\n").ToList();

        Dictionary<Coordinate, char> coordToRecurse =
            recurseSection.SelectMany((str, j) =>
                str.Select((ch, i) => (new Coordinate(i, j), ch)
                )).ToDictionary(tpl => tpl.Item1, tpl => tpl.Item2);

        Dictionary<Coordinate, bool> coordToWall =
            wallSection.SelectMany((str, j) =>
                str.Select((ch, i) => (new Coordinate(i, j), ch == '#')
                )).ToDictionary(tpl => tpl.Item1, tpl => tpl.Item2);

        return new RoomInput { Key = key, CoordToRecurse = coordToRecurse, CoordToWall = coordToWall };
    }
    ).ToList();

int width = inputRooms[0].CoordToWall.Keys.Select(c => c.x).Max();
int half = width / 2;
Dictionary<Enum, Coordinate> dirToCoord = new()
{
    [Dir.Left] = new Coordinate(0, half),
    [Dir.Right] = new Coordinate(width, half),
    [Dir.Top] = new Coordinate(half, 0),
    [Dir.Bottom] = new Coordinate(half, width),
};
List<(Dir from, Dir to)> movements =
[
    (Dir.Left, Dir.Top),
    (Dir.Left, Dir.Right),
    (Dir.Left, Dir.Bottom),
    (Dir.Top, Dir.Right),
    (Dir.Top, Dir.Bottom),
    (Dir.Right, Dir.Bottom),
];

List<RoomAtLevel> roomsLevel0 =
    inputRooms.Select(r =>
    {
        var rGrid = r.CoordToWall.ToDictionary(
            kvp => new GridPoint(kvp.Key.x, kvp.Key.y),
            kvp => new GridNode(kvp.Value)
            );

        Dictionary<(Dir, Dir), long> costPerMovement = movements.Select(movement =>
        {
            var c0 = dirToCoord[movement.from];
            var cN = dirToCoord[movement.to];

            var gp0 = new GridPoint(c0.x, c0.y);
            var gpN = new GridPoint(cN.x, cN.y);

            var bfsResult = GraphAlgorithmsVibed.Find(rGrid, gp0);

            ((Dir, Dir), long)? res = null;
            if (bfsResult.Costs.ContainsKey(gpN))
            {
                res = (movement, bfsResult.Costs[gpN]+1L);
            }

            return res;
        }).Where(x => x != null).Select(x => x!.Value).ToDictionary(kvp => kvp.Item1, kvp => kvp.Item2);

        return new RoomAtLevel
        {
            RecursionLevel = 0,
            Key = r.Key,
            CostPerMovement = costPerMovement,
        };
    })
    .ToList();

Dictionary<int, Dictionary<char, RoomAtLevel>> roomsPerLevelThenPerKey =
    new() {
        [0] = roomsLevel0.ToDictionary(rl0 => rl0.Key),
    };

GridSide dir2GridSide(Dir dir)
{
    return dir switch
    {
        Dir.Left => GridSide.Left,
        Dir.Right => GridSide.Right,
        Dir.Top => GridSide.Top,
        Dir.Bottom => GridSide.Bottom,
        _ => throw new("oof")
    };
}

for (int recursionLevel = 1; recursionLevel <= 8+1; recursionLevel++)
{
    roomsPerLevelThenPerKey[recursionLevel] = new();
    foreach (RoomInput r in inputRooms)
    {
        var prevRooms = roomsPerLevelThenPerKey[recursionLevel - 1];
        long? costPer(char roomKey, Dir d1, Dir d2)
        {
            var costPerM = prevRooms[roomKey].CostPerMovement;
            if (costPerM.TryGetValue((d1, d2), out long val)) { return val; }
            return null;
        }

        var weightedGrid = r.CoordToRecurse.ToDictionary(
            kvp => new GridPoint(kvp.Key.x, kvp.Key.y),
            kvp => new WeightedGridNode
            {
                LeftToTop = costPer(kvp.Value, Dir.Left, Dir.Top),
                LeftToRight = costPer(kvp.Value, Dir.Left, Dir.Right),
                LeftToBottom = costPer(kvp.Value, Dir.Left, Dir.Bottom),
                TopToRight = costPer(kvp.Value, Dir.Top, Dir.Right),
                TopToBottom = costPer(kvp.Value, Dir.Top, Dir.Bottom),
                RightToBottom = costPer(kvp.Value, Dir.Right, Dir.Bottom),
            }
            );

        Dictionary<(Dir, Dir), long> costPerMovement = movements.Select(movement =>
        {
            var c0 = dirToCoord[movement.from];
            var cN = dirToCoord[movement.to];

            var state0 = new WeightedGridState(new GridPoint(c0.x, c0.y), dir2GridSide(movement.from));
            var stateN = new WeightedGridState(new GridPoint(cN.x, cN.y), dir2GridSide(movement.to));

            var weightedResult = GraphAlgorithmsVibed.FindWeighted(weightedGrid, state0);

            ((Dir, Dir), long)? res = null;
            if (weightedResult.Costs.ContainsKey(stateN))
            {
                res = (movement, weightedResult.Costs[stateN]);
            }

            return res;
        }).Where(x => x != null).Select(x => x!.Value).ToDictionary(kvp => kvp.Item1, kvp => kvp.Item2);

        roomsPerLevelThenPerKey[recursionLevel][r.Key] = new RoomAtLevel
        {
            RecursionLevel = recursionLevel,
            Key = r.Key,
            CostPerMovement = costPerMovement,
        };
    }
}

Console.WriteLine("--- part 1 ---");

var lengthIncludingFirstStep = roomsPerLevelThenPerKey[8+1]['T'].CostPerMovement[(Dir.Left, Dir.Right)];
long res = lengthIncludingFirstStep - 1L;
Console.WriteLine(res);
Console.WriteLine("--- part 2 ---");
Console.WriteLine("Merry Christmas!");


record class Coordinate(int x, int y);

record class RoomInput
{
    public char Key { get; init; }
    public Dictionary<Coordinate, char> CoordToRecurse { get; init; }
    public Dictionary<Coordinate, bool> CoordToWall { get; init; }

}

enum Dir { Left, Right, Top, Bottom }
//record class Node { }

record class RoomAtLevel
{
    public char Key { get; init; }
    public int RecursionLevel { get; init; }
    //public Dictionary<Coordinate, Node> RecursiveCoordToNode { get; init; }
    public Dictionary<(Dir, Dir), long> CostPerMovement { get; init; }
}
