from pathlib import Path
# from enum import Enum
from collections.abc import Iterator

Coord = tuple[int, int]
Move = Coord
Mainboard = dict[Coord, str]

UP: Move = (0, -1)
DOWN: Move = (0, +1)
LEFT: Move = (-1, 0)
RIGHT: Move = (+1, 0)

PossibleMoves: list[Coord] = [UP, DOWN, LEFT, RIGHT]

def AddCoords(c1:Coord, c2:Coord) -> Coord:
    (x1,y1)=c1
    (x2,y2)=c2
    return (x1+x2,y1+y2)

def MovesNeighbours(m: Mainboard, c: Coord) -> Iterator[(Move, Coord)]:
    for move in PossibleMoves:
        potentialN: Coord = AddCoords(c, move)
        if potentialN in m:
            yield move, potentialN

def PipeDirs(ch: str) -> list[Coord]:
    match ch:
        case "#": return []
        case ".": return [UP, DOWN, LEFT, RIGHT]
        case "|": return [UP, DOWN]
        case "-": return [LEFT, RIGHT]
        case "F": return [DOWN, RIGHT]
        case "7": return [DOWN, LEFT]
        case "L": return [UP, RIGHT]
        case "J": return [UP, LEFT]
        case _: raise ValueError(f"Unexpected char {ch}")

PIPE_CHARS: list[str] = ["|","-","F","7","L","J"]

def GetMovesForDot(m: Mainboard, c: Coord, forced: bool) -> Iterator[Move]:
    if c == (1,2):
        breakpoint: bool =True

    for move, neighbour in MovesNeighbours(m,c):
        if forced and m[neighbour] == ".": continue

        opposite: Move = (-move[0], -move[1])
        pds: list[Coord] = PipeDirs(m[neighbour])
        if opposite in pds:
            yield move
            

traceTime: dict[str, int] = {
    "#": 0,
    ".": 0,
    "|": 2,
    "-": 3,
    "F": 5,
    "7": 7,
    "L": 11,
    "J": 13,
}

def PrintTime(m: Mainboard, c: Coord) -> int:
    tt:int = traceTime[m[c]]
    (x,y) = (c[0], c[1])
    multiplier:int = 1 + y + 1000*x

    return tt*multiplier

def TotalPrintTime(m: Mainboard) -> int:
    return sum (PrintTime(m, c) for c in m)

def printMainboard(m: Mainboard) -> None:
    print("")
    maxX: int = max(x for x,_ in m)
    maxY: int = max(y for _,y in m)

    for y in range(maxY + 1):
        ln: str = ""
        for x in range(maxX + 1):
            ln += m[(x,y)]
        print(ln)

def FindPipeFromMoves(moves: list[Move]) -> str:
    return next(pc for pc in PIPE_CHARS if sorted(PipeDirs(pc)) == sorted(moves))

def MoveFromTo(a: Coord, b: Coord) -> Move:
    (x1,y1) =a
    (x2,y2) = b
    return (x2-x1, y2-y1)

def FindOtherSide(m: Mainboard, startC: Coord, startMove: Move) -> Coord:
    currentC = AddCoords(startC, startMove)
    if currentC == ".": return (-999, -999)

    visited = set([startC])
    while m[currentC] != ".":
        visited.add(currentC)
        nextMoves: list[Move] = PipeDirs(m[currentC])
        possibleNextCoords: list[Coord] = [AddCoords(currentC, mv) for mv in nextMoves]
        currentC = next(c for c in possibleNextCoords if c not in visited)
        
    return currentC

def DecipherMainboard(m: Mainboard, stage: int):
    possibleChanges: bool = True
    while possibleChanges:

        # printMainboard(m)

        possibleChanges = False
        for coord, tile in m.items():
            if tile == ".":
                permissibleMoves: list[Move] = list(GetMovesForDot(m, coord, forced=False))
                if coord == (1,2):
                    breakpoint: bool = True

                if len(permissibleMoves) < 2: continue

                if len(permissibleMoves)==2:
                    possibleChanges = True
                    m[coord] = FindPipeFromMoves(permissibleMoves)

                

                forcedMoves: list[Move] = list(GetMovesForDot(m, coord, forced=True))
                if len(forcedMoves) == 2:
                    possibleChanges = True
                    m[coord] = FindPipeFromMoves(forcedMoves)
                    
                if stage==2 and len(forcedMoves) == 1 and len(permissibleMoves) == 3:
                    fm: Move = forcedMoves[0]
                    # find where forcedMove leads. if it leads to another permissibleMove, discount it and we have our 2-conn
                    otherSideCoord: Coord = FindOtherSide(m, coord, fm)
                    removeMoveTo: Move = MoveFromTo(coord, otherSideCoord)
                    remainingMoves: list[Move] = list(set(permissibleMoves) - set([removeMoveTo]))

                    if len(remainingMoves) != 2: continue

                    possibleChanges = True
                    m[coord] = FindPipeFromMoves(remainingMoves)


def main() -> None:

    lines: list[str] = Path("input.txt").read_text().splitlines()

    m: Mainboard = {}

    for y, ln in enumerate(lines):
        for x, ch in enumerate(ln):
            m[(x,y)] = ch

    print(TotalPrintTime(m))

    DecipherMainboard(m, stage=1)

    print("--- part 1 ---")
    print(TotalPrintTime(m))
    
    DecipherMainboard(m, stage=2)

    print("--- part 2 ---")
    print(TotalPrintTime(m))

    # DecipherMainboard(m, stage=2)
    print ("--------")

if __name__ == "__main__":
    main()
