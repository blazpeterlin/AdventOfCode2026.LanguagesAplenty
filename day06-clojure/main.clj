(println "Hello, World!")

(def x (+ 1 1))
(println "a")
(println x)
x



(require '[clojure.string :as str])
(def lines (str/split-lines (slurp "input.txt")))

lines

; pairs of strings
(def neighboursOneSide
  (mapcat (fn [line]
            (let [[fst sndToken] (str/split line #"-")
                  listSnd (str/split sndToken #",")]
              (mapv (fn [snd] [fst snd]) listSnd)))
          lines))

(def neighboursOtherSide
  (map (fn [[fst snd]] [snd fst]) neighboursOneSide))

(def neighbours
  (concat neighboursOneSide neighboursOtherSide))

(def neighByElt
  (update-vals
   (group-by first neighbours)
   (fn [group] (mapv second group))))

neighByElt




; now let's just find the center element the easy way, by chipping at least-neighbour elements
;  remove least-neighbour keys from neighByElt, remove their mentions
;  keep doing it
;  last state is a singular element that solves part 1

(defn peel [graph]
  (let [min-degree (apply min (map count (vals graph)))
        removed (set (for [[node neighbours] graph
                           :when (= (count neighbours) min-degree)]
                       node))]
    (-> (apply dissoc graph removed)
        (update-vals #(filterv (complement removed) %)))))


(def remaining
  (loop [graph neighByElt]
    (if (<= (count graph) 1)
      graph
      (let [next-graph (peel graph)]
        (recur next-graph)))))

(def solutionPart1 (first (keys remaining)))

solutionPart1

(println "--- Part 1 ---")
(println solutionPart1)




; seems we can't escape filling the entire grid


; how to set up a proper grid (unneeded?)
; take any elt with 2 neighs
;    place it at [0 0], remove connections
;    continue with lowest-edges neighbour, place it at x+1
;    at some point that neighbour has less edges, at that point turn left and continue

(def initial
  (->> neighByElt
       (filter (fn [[_key vals]] (= (count vals) 2)))
       first
       ))


(def initialKey (first initial))
(def initialNeigh (->> initial second first))

(defn turnLeft [direction]
  (case direction
    [1 0]  [0 1]
    [0 1]  [-1 0]
    [-1 0] [0 -1]
    [0 -1] [1 0]))


(defn move [position direction]
  (mapv + position direction))

(def gridSize (long (Math/sqrt (count neighByElt))))

(defn freePosition? [[x y :as position] grid]
  (and (<= 0 x (dec gridSize))
       (<= 0 y (dec gridSize))
       (not (contains? grid position))))


(defn adjacentPositions [position]
  (mapv (fn [direction] (move position direction))
        [[1 0] [0 1] [-1 0] [0 -1]]))

(def grid
  (loop [current initialKey
         position [0 0]
         direction [1 0]
         visited #{initialKey}
         result {[0 0] initialKey}]
    (if (= (count visited) (count neighByElt))
      result
      (let [forward (move position direction)
            direction (if (freePosition? forward result)
                        direction
                        (turnLeft direction))
            nextPosition (move position direction)]

        (when-not (freePosition? nextPosition result)
          (throw (ex-info "No free position" {:position position})))

        (let [adjacent (adjacentPositions nextPosition)
              expectedDegree (count (filter #(freePosition? % {}) adjacent))
              placedNeighbours (keep result adjacent)
              candidates (filter
                          (fn [id]
                            (let [edges (set (neighByElt id))]
                              (and (not (contains? visited id))
                                   (= expectedDegree (count edges))
                                   (every? edges placedNeighbours))))
                          (neighByElt current))
              candidates (if (= 1 (count visited))
                           (filter #(= initialNeigh %) candidates)
                           candidates)]

          (when (not= 1 (count candidates))
            (throw (ex-info "Cannot uniquely choose next node"
                            {:position nextPosition
                             :candidates candidates})))

          (let [nextId (first candidates)]
            (recur nextId nextPosition direction
                   (conj visited nextId)
                   (assoc result nextPosition nextId))))))))

grid


; fit to the input

(def definitePoints {"1" [47 30]
           "2" [29 59]
           "3" [56 35]})

(def orientations
  [(fn [[x y]] [x y])
   (fn [[x y]] [(- y) x])
   (fn [[x y]] [(- x) (- y)])
   (fn [[x y]] [y (- x)])
   (fn [[x y]] [(- x) y])
   (fn [[x y]] [(- y) (- x)])
   (fn [[x y]] [x (- y)])
   (fn [[x y]] [y x])])


(def grids
  (mapv (fn [transform]
          (into {}
                (map (fn [[position id]]
                       [(transform position) id])
                     grid)))
        orientations))

grids

(defn alignIfMatching [candidate]
  (let [positions (into {} (map (fn [[position id]] [id position])
                                candidate))] 
    (let [offset (mapv - (definitePoints "1") (positions "1"))
          fits? (every? (fn [[id expected]]
                          (= expected (mapv + (positions id) offset)))
                        definitePoints)]
      (when fits?
        (into {} (map (fn [[position id]]
                        [(mapv + position offset) id])
                      candidate))))))


(def matches (vec (keep alignIfMatching grids)))



(def alignedGrid
  (if (= 1 (count matches))
    (first matches)
    (throw (ex-info "Expected one matching grid"
                    {:matches (count matches)}))))

alignedGrid

(def ourPoint
  (filter (fn [[_coord key]] (= key "2026"))
  alignedGrid))

ourPoint

(def ourKey (->> ourPoint first first))
(def ourResultPart2 (str (first ourKey) "," (second ourKey)))

ourResultPart2

(println "--- Part 2 ---")
(println ourResultPart2)
(println "--- ====== ---")