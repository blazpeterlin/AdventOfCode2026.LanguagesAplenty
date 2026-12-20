import java.io.File
import java.util.PriorityQueue
import kotlin.math.abs
import kotlin.collections.filter
import kotlin.collections.mutableListOf
import kotlin.times

fun main() {
    val lines = File("input.txt").readLines()

    val regions = lines.fold(mutableListOf(mutableListOf<String>())) { acc, line ->
        if (line == "") {
            acc.add(mutableListOf<String>())
        } else {
            acc.last().add(line)
        }

        acc
    }

    val regionRooms: List<Region> = regions.map { region -> parseToRooms(region) }


    val part1regionRoomDists: List<List<Int>> = regionRooms.map { region -> region.rooms.map { room -> room.distStoF() } }
    val part1regionTotalDists: List<Long> = part1regionRoomDists.map { dists -> dists.sum().toLong() }
    val part1score: Long = part1regionTotalDists.fold(1) { acc, totalDist -> acc * totalDist }

    println("--- part 1 ---")
    println(part1score)

    val part2regionTotalDists: List<Long> = regionRooms.map { region -> region.broadcastDist().toLong() }
    val part2score: Long = part2regionTotalDists.fold(1) { acc, totalDist -> acc * totalDist }

    println("--- part 2 ---")
    println(part2score)
}

enum class Move { LEFT, RIGHT, UP, DOWN }
val moves: List<Move> = listOf(Move.LEFT, Move.RIGHT, Move.UP, Move.DOWN)
val offsetsByMoves =mapOf(
    Move.LEFT to Pos(-1, 0),
    Move.RIGHT to Pos(1, 0),
    Move.UP to Pos(0, -1),
    Move.DOWN to Pos(0, 1),
)

data class Pos(val x: Int, val y: Int)
class Room(public val cells:Map<Pos,Boolean> = mapOf<Pos,Boolean>(), val start: Pos, val finish: Pos) {

    fun distStoF(): Int {
        return bfs(cells, start)[finish]!!
    }

    val distsToFinish: Map<Pos, Int> by lazy { bfs(cells, finish) }

    fun bfs(grid: Map<Pos, Boolean>, start: Pos): Map<Pos, Int> {
        val dist = mutableMapOf(start to 0)
        val queue = ArrayDeque(listOf(start))

        while (queue.isNotEmpty()) {
            val p = queue.removeFirst()
            // for (n in listOf(Pos(p.x + 1, p.y), Pos(p.x - 1, p.y), Pos(p.x, p.y + 1), Pos(p.x, p.y - 1))) {
            for (move in moves) {
                val offset= offsetsByMoves[move]!!
                val n = Pos(p.x + offset.x, p.y + offset.y)

                if (grid[n] == false && n !in dist) {
                    dist[n] = dist[p]!! + 1
                    queue.addLast(n)
                }
            }
        }
        return dist
    }

}

class Region(public val rooms: List<Room>) {

    fun broadcastDist(): Int {
        return multiAStarToFinish_VibedFromBFS(rooms.map{ r-> r.cells}, rooms.map{r -> r.start}, rooms.map{r -> r.finish})
    }

    // wasnt fast enough
    fun multiBfsToFinish(grids: List<Map<Pos, Boolean>>, starts: List<Pos>, finishes: List<Pos>): Int {
        val dist = mutableMapOf(starts to 0)
        val queue = ArrayDeque(listOf(starts))

        while (queue.isNotEmpty() && !dist.containsKey(finishes)) {
            val ps: List<Pos> = queue.removeFirst()
            for (move in moves) {
                val offset = offsetsByMoves[move]!!
                val nextPs: List<Pos> = ps.zip(grids) { p, grid ->
                    val potentialNextP = Pos(p.x + offset.x, p.y + offset.y)
                    val nextP = if(grid[potentialNextP] == true) p else potentialNextP
                    nextP
                }

                if (nextPs !in dist) {
                    dist[nextPs] = dist[ps]!! + 1
                    queue.addLast(nextPs)
                }
            }
        }

        return dist[finishes]!!
    }

    /* instructions:
        a modification that is really A* , the heuristic would be distance of every cell to Finish,
        Divided by 2 let's say. So the bonus is just there kind-of, but not like
        totaly decisive - were searching for the best result)

        ---

        additional corections:
            heuristic divided by 10
     */
    fun multiAStarToFinish_VibedFromBFS(grids: List<Map<Pos, Boolean>>, starts: List<Pos>, finishes: List<Pos>): Int {
        val distMaps = rooms.map { r -> r.distsToFinish }

        fun h(ps: List<Pos>): Int =
            ps.indices.sumOf { i ->
                distMaps[i][ps[i]] ?: (abs(ps[i].x - finishes[i].x) + abs(ps[i].y - finishes[i].y))
            } / 10

        val best = mutableMapOf(starts to 0)
        // Triple(f = g + h, g, state)
        val open = PriorityQueue<Triple<Int, Int, List<Pos>>>(compareBy { it.first })
        open.add(Triple(h(starts), 0, starts))

        while (open.isNotEmpty()) {
            val (_, g, ps) = open.poll()
            if (ps == finishes) return g
            if (g > best[ps]!!) continue   // stale entry

            for (move in moves) {
                val offset = offsetsByMoves[move]!!
                val nextPs: List<Pos> = ps.zip(grids) { p, grid ->
                    val potentialNextP = Pos(p.x + offset.x, p.y + offset.y)
                    if (grid[potentialNextP] == true) p else potentialNextP
                }
                val ng = g + 1
                if (ng < (best[nextPs] ?: Int.MAX_VALUE)) {
                    best[nextPs] = ng
                    open.add(Triple(ng + h(nextPs), ng, nextPs))
                }
            }
        }
        error("unreachable")
    }

}

fun parseToRooms(region: List<String>): Region {
    val w:Int = region[0].length

    val robotStarts: MutableList<Int> = region[1].indices.filter { region[1][it] == '@' }.toMutableList()
    robotStarts.add(w)
    val roomSlices: List<Pair<Int, Int>> = robotStarts.windowed(2).map { starts -> Pair(starts[0]-1, starts[1]-1)}

    val rooms = roomSlices.map { (a,b) ->
        region.map { ln -> ln.slice(a..b)}
    }.map { roomLines ->
        val map : Map<Pos, Boolean> = roomLines.flatMapIndexed { y, line ->
            line.mapIndexed { x, ch -> Pos(x,y) to (ch == '#')}
        }.toMap()

        val w = map.keys.maxOf { p -> p.x }
        val h = map.keys.maxOf { p -> p.y }

        Room(map, Pos(1,1), Pos(w-1,h-1))
    }

    return Region(rooms)
}
