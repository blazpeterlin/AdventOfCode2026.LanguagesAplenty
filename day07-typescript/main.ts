import { equal } from "node:assert";
import { readFileSync } from "node:fs";
import { VibeCodedIntegerEquationSolver } from "./VibeCodedIntegerEquationSolver.ts";



const input = readFileSync(new URL("./input.txt", import.meta.url), "utf8");
const lines = input === "" ? [] : input.split(/\r?\n/);


type ItemAt = { 
    item: string; 
    coords: [number, number]; 
}

type ItemRelated = {
    item: string;
    related: string;
    relativeCoords: [number, number];
}

type ItemBetween = {
    item: string;
    between: [string, string];

}

function allItems(ib : ItemBetween): string[] {
    return [ib.between[0], ib.item, ib.between[1]];
}

const itemsAt: ItemAt[] = 
    lines
    .filter(ln => ln.indexOf("is at")>0)
    .map(ln => ln.replaceAll(",", " ").split(" "))
    .map(tkns => ({ item: tkns[0], coords: [Number(tkns.at(-2)), Number(tkns.at(-1))] }));

const itemsRelated: ItemRelated[] =
    lines
    .filter(ln => ln.indexOf("from")>0)
    .map(ln => ln.replace(" is ","|").replace(" from ","|").replace(",", "|").split("|"))
    .map(tkns => ({ item: tkns[0], related: tkns[3], relativeCoords:[Number(tkns[1]), Number(tkns[2])]}))

const itemsBetween: ItemBetween[] =
    lines
    .filter(ln => ln.indexOf("between")>0)
    .map(ln => ln.replace(" and ","|").replace(" is between ","|").split("|"))
    .map(tkns => ({ item: tkns[0], between:[tkns[1],tkns[2]]}))




let remainingItemsAt = itemsAt
let remainingRelated = itemsRelated
let remainingBetween = itemsBetween
// eat at itemsRelated and itemsBetween while any remains

function Add(a:[number,number],b:[number,number]): [number,number] {
    return [a[0]+b[0],a[1]+b[1]]
}
function Subtract(a:[number,number],b:[number,number]): [number,number] {
    return [a[0]-b[0],a[1]-b[1]]
}
function Between(a:[number,number],b:[number,number]): [number,number] {
    return [(a[0]+b[0])/2,(a[1]+b[1])/2]
}
function Delta(a:[number,number],b:[number,number]): [number,number] {
    return [b[0]-a[0],b[1]-a[1]]
}
function Extend(a:[number,number],b:[number,number]): [number,number] {
    let delta = Delta(a,b)
    return Add(b, delta)
}

///// tried to manually solve the puzzle, sadly the big gun equation solver seems to be required
// function SubstituteAt(ia:ItemAt, x: string, y: string): ItemAt {
//     if (ia.item==x) {
//         return ({item:y, coords:ia.coords})
//     }
//     return ia;
// }
// function SubstituteRelated(ir:ItemRelated, x: string, y: string): ItemRelated {
//     if (ir.item==x) {
//         return ({item: y, related: ir.related, relativeCoords: ir.relativeCoords})}
//     if (ir.related==x) {
//         return ({item: ir.item, related: y, relativeCoords: ir.relativeCoords})}
//     return ir
// }
// function SubstituteBetween(ib:ItemBetween, x: string, y: string): ItemBetween {
//     if (ib.item==x) {
//         return ({item: y, between: ib.between})}
//     if (ib.between[0]==x) {
//         return ({item: ib.item, between: [y, ib.between[1]]})}
//     if (ib.between[1]==x) {
//         return ({item: ib.item, between: [ib.between[0], y]})}
//     return ib
// }

// while (true) {
//     let equalities = []

//     for (let ib1 of remainingBetween) {
//         if (equalities.length>0) {break}
//         for (let ib2 of remainingBetween) {
//             if (ib1 == ib2){continue}

//             let items1 = allItems(ib1)
//             let items2 = allItems(ib2)
//             let intersection = new Set(items1).intersection(new Set(items2))
//             let disjunction = new Set([...items1, ...items2]).difference(intersection)

//             if (intersection.size == 2) {
//                 if (items1[1]==items2[1]) {
//                     let stragglers = [...disjunction.values()]
//                     // equality found
//                     equalities.push({ item: stragglers[0], related: stragglers[1] })
//                     break
//                 } else if (items1[0]==items2[0] && items1[2]==items2[2]) {
//                     // equality found
//                     equalities.push({ item: items1[1], related: items2[1] })
//                     break
//                 } else if (items1[0]==items2[2] && items1[2]==items2[0]) {
//                     // same as above
//                     equalities.push({ item: items1[1], related: items2[1] })
//                     break
//                 } else {
//                     let humph = true
//                 }
//             }

//         }
//     }

//     if (equalities.length == 0) { break }

//     // only process first equality, whatever it gets too jumbled up otherwise
//     let eq = equalities[0]
//     if (eq.item == "X" ||eq.related == "X") {
//         throw Error("TODO implement logic to keep X after equality substitutions");
//     }

//     remainingItemsAt = remainingItemsAt.map(ia => SubstituteAt(ia, eq.item, eq.related))
//     remainingRelated = remainingRelated.map(ir => SubstituteRelated(ir, eq.item, eq.related))
//     remainingBetween = remainingBetween.map(ib => SubstituteBetween(ib, eq.item, eq.related))
// }

let foundItems = new Map (remainingItemsAt.map(x => [x.item, x.coords]))

for (let i = 0; (remainingRelated.length>0 || remainingBetween.length>0) && i<10000; i++) {
    console.log([remainingRelated.length, remainingBetween.length])


    if (i % 10 == 0) {
        let huh = true
    }

    let relatedFound = remainingRelated.filter(i => foundItems.has(i.related))
    let relatedFound2 = remainingRelated.filter(i => foundItems.has(i.item))
    
    for(let ir of relatedFound) {
        foundItems.set(ir.item, Add(foundItems.get(ir.related)!,ir.relativeCoords));
    }
    for(let ir of relatedFound2) {
        foundItems.set(ir.related, Subtract(foundItems.get(ir.item)!,ir.relativeCoords));
    }
    
    let betweenFound_FirstAndSecond = remainingBetween.filter(i => foundItems.has(i.between[0]) && foundItems.has(i.between[1]))
    let betweenFound_ItemAndFirst = remainingBetween.filter(i => foundItems.has(i.item) && foundItems.has(i.between[0]))
    let betweenFound_ItemAndSecond = remainingBetween.filter(i => foundItems.has(i.item) && foundItems.has(i.between[1]))


    for(let ir of betweenFound_FirstAndSecond) {
        foundItems.set(ir.item, Between(foundItems.get(ir.between[0])!,foundItems.get(ir.between[1])!));
    }
    for(let ir of betweenFound_ItemAndFirst) {
        foundItems.set(ir.between[1], Extend(foundItems.get(ir.between[0])!,foundItems.get(ir.item)!));
    }
    for(let ir of betweenFound_ItemAndSecond) {
        foundItems.set(ir.between[0], Extend(foundItems.get(ir.between[1])!,foundItems.get(ir.item)!));
    }

    
    let rfSet = new Set([...relatedFound, ...relatedFound2]);
    remainingRelated = remainingRelated.filter(i => !rfSet.has(i))
    let bfSet = new Set([...betweenFound_FirstAndSecond, ...betweenFound_ItemAndFirst, ...betweenFound_ItemAndSecond]);
    remainingBetween = remainingBetween.filter(i => !bfSet.has(i))

    if (rfSet.size==0 && bfSet.size==0) {
        break;
    }
}

let coordsPart1 = foundItems.get("SHOVEL")!
let resultPart1 = ""+coordsPart1[0]+","+coordsPart1[1]

console.log("--- part 1 ---")
console.log(resultPart1)



// for part two, we require an equation solver. 
// vibecoded solver, but not the path to using it.
let solver = new VibeCodedIntegerEquationSolver();
for(let ia of itemsAt) {
    // item*1 = coords
    solver.add([[ia.item+"_X", 1]], ia.coords[0])
    solver.add([[ia.item+"_Y", 1]], ia.coords[1])
}
for (let ir of itemsRelated) {
    // item*1 + related*-1 = coords
    solver.add([[ir.item+"_X", 1], [ir.related+"_X", -1]], ir.relativeCoords[0])
    solver.add([[ir.item+"_Y", 1], [ir.related+"_Y", -1]], ir.relativeCoords[1])
}
for (let ib of itemsBetween) {
    let a = ib.between[0]
    let b = ib.item
    let c = ib.between[1]

    // a --- b --- c
    // a*1 + c*1 + b*(-2) = 0
    solver.add([[a+"_X",1],[c+"_X",1],[b+"_X",-2]],0)
    solver.add([[a+"_Y",1],[c+"_Y",1],[b+"_Y",-2]],0)
}
let solved = solver.solve()

let coordsPart1_via_solver = [solved.get("SHOVEL_X"),solved.get("SHOVEL_Y")]

let coordsPart2 = [solved.get("X_X"),solved.get("X_Y")]
let resultPart2 = ""+coordsPart2[0]+","+coordsPart2[1]

console.log("--- part 2 ---")
console.log(resultPart2)


let a = 1