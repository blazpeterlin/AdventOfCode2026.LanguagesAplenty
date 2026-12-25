open System.IO

[<StructuredFormatDisplay("[{Lo}..{Hi}]")>]
type Range = { Lo: int64; Hi: int64 }

type Operation = 
    | Add of Operand: int64
    | SubtractFrom of Operand: int64

type Condition =
    | LessThan of Comparator: int64
    | GreaterThan of Comparator: int64
    | NoCondition

type Instruction = { Op: Operation; Cond: Condition }

let executeOperation acc op =
    match op with 
    | Add(n) -> acc + n
    | SubtractFrom(n) -> n - acc

let rangeExecuteOp (rng:Range) (op:Operation) : Range =
    let (a,b) = (rng.Lo, rng.Hi)
    match op with 
    | Add(n) -> Range(a + n, b + n)
    | SubtractFrom(n) -> Range(n - b, n - a)

let rangeExecuteInverseOp (rng:Range) (op:Operation) : Range =
    let (a,b) = (rng.Lo, rng.Hi)
    match op with
    | Add(n) -> Range(a - n, b - n)
    | SubtractFrom(n) -> Range(n - b, n - a)

let executeInstruction (acc: int64) (ins:Instruction): int64 =
    let shouldRun = 
        match ins.Cond with 
        | NoCondition -> true
        | LessThan(x) -> acc < x
        | GreaterThan(x) -> acc > x

    if not shouldRun then acc else

    executeOperation acc ins.Op

type ConditionResult = KEEP | EXEC

let rangeExecuteInverseIns (rng: Range) (ins:Instruction): Range seq =
    let potentialInverseRngs = seq { rangeExecuteInverseOp rng ins.Op ; rng }

    let potentialRanges = 
        potentialInverseRngs
        |> Seq.collect (fun pir -> 
            match ins.Cond with 
            | NoCondition -> seq {pir,EXEC}
            | LessThan(x) when x > pir.Lo && x <= pir.Hi -> seq { Range(pir.Lo, x-1L),EXEC ; Range(x,pir.Hi),KEEP }
            | LessThan(x) when x <= pir.Lo -> seq {pir,KEEP} 
            | LessThan(x) when x > pir.Hi -> seq {pir,EXEC}
            | GreaterThan(x) when x >= pir.Lo && x < pir.Hi -> seq{ Range(x+1L,pir.Hi),EXEC ; Range(pir.Lo,x),KEEP }
            | GreaterThan(x) when x >= pir.Hi -> seq {pir,KEEP}
            | GreaterThan(x) when x < pir.Lo -> seq {pir,EXEC}
            | _ -> failwith "huh"
        )
        |> List.ofSeq

    let properRanges =
        potentialRanges
        |> Seq.filter(fun (pir:Range,cr:ConditionResult) ->
            let outRng = 
                match cr with 
                | EXEC -> 
                    let a = executeInstruction pir.Lo ins
                    let b = executeInstruction pir.Hi ins
                    if a <= b then Range(a,b) else Range(b,a)
                | KEEP -> pir

            outRng.Lo >= rng.Lo 
                && outRng.Lo <= rng.Hi 
                && outRng.Hi >= rng.Lo
                && outRng.Hi <= rng.Hi
        )
        |> Seq.map fst
        |> List.ofSeq

    properRanges

    //rangeExecuteOp
    //executeOperation acc ins.Op

let tryInt (s: string) =
    match System.Int64.TryParse s with
    | true, n -> Some n
    | _ -> None

let parseToInstruction (line: string) : Instruction =
    let nums = line.Split() |> Seq.choose(tryInt) |> List.ofSeq

    let op = 
        if line.Contains("+") then Add(List.head nums)
        elif line.Contains("-") then SubtractFrom(List.head nums)
        else failwith "huh"

    let cnd = 
        if line.Contains("if acc <") then LessThan(List.last nums)
        elif line.Contains("if acc >") then GreaterThan(List.last nums)
        else NoCondition

    { Op=op; Cond=cnd }



let oppositeInterpretations (rng:Range) (ins:Instruction): Range seq =
    //let candidates : Range = rangeExecuteInverseOp rng ins.Op
    //candidates
    rangeExecuteInverseIns rng ins
    //rng
    //|> Seq.filter (fun cand -> (rangeExecuteInverseIns cand ins) = acc)

let lines = File.ReadAllLines "input.txt" |> List.ofArray

let instructions = lines |> List.filter (fun ln -> ln <> "") |> List.map parseToInstruction

let part1start = 2026
let part1final: int64 = 
    instructions
    |> Seq.fold (fun acc ins -> executeInstruction acc ins) part1start

let part1 = part1final


printfn "--- part 1 ---"
printfn "%d" part1






let joinRanges (acc: Range list) (nextRng: Range) : Range list =
    let (a2,b2)=(nextRng.Lo,nextRng.Hi)
    match acc with 
    | [] -> [nextRng]
    | {Lo=a1;Hi=b1}::tail when (b1+1L) >= a2 -> Range(a1, max b1 b2)::tail
    | {Lo=a1;Hi=b1}::tail -> nextRng::acc


let conjoin (rngs: Range seq) =
    rngs
        |> Seq.sortBy (fun rng -> rng.Lo)
        |> Seq.distinct 
        |> Seq.fold joinRanges []
        |> Seq.sortBy (fun rng -> rng.Lo)

let part2finalRange: Range list = [Range(2026,2026)]
let part2locationRanges: Range list =
    instructions 
    |> List.rev
    |> Seq.fold (fun listAcc ins -> 
        listAcc 
        |> Seq.map (fun acc -> oppositeInterpretations acc ins) 
        |> Seq.concat 
        |> conjoin
      ) part2finalRange
    |> conjoin
    |> List.ofSeq

let part2 = 
    part2locationRanges 
    |> Seq.map (fun rng -> rng.Hi - rng.Lo + 1L) 
    |> Seq.sum
    

printfn "--- part 2 ---"
printfn "%d" part2

printfn "-------"
