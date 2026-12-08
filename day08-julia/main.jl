let
println("Hello, World!")

lines = readlines("input.txt")

seed = split(lines[1], ": ")[2]
inputStart = parse(Int, split(lines[2], ": ")[2])
inputLength = parse(Int, split(lines[3], ": ")[2])

function getPassword(pwStart, pwLen)
    ourStr = seed
    i = 1
    while length(ourStr) < pwStart+pwLen
        appendage = ourStr[i:(2*i-1)]
        ourStr = ourStr * reverse(appendage)
        i+=1
    end

    return ourStr[pwStart:(pwStart+pwLen-1)]
end



println("--- part 1 ---")
println(getPassword(inputStart, inputLength))


part2Start = big(inputStart) + big"100000000000000"

# figure out the source ("left marker") of part 2 start
nextLeft = 1
lastLeft = 0
lastRight = big(length(seed))
nextRight = big(length(seed)+1)
while (nextRight <= part2Start)
    lastLeft = nextLeft
    lastRight = nextRight

    nextRight = nextRight + big(nextLeft)
    nextLeft += 1
end
println("---------------")

# generate from lastLeft, and grab password of an offset + pwLen, then revert it
# the offset should be: nextRight - (part2Start + pwLen)
offset = nextRight - (part2Start +  big(inputLength))


println(lastRight)
println(part2Start+big(inputLength))
println(nextRight)

pw2Inverted = getPassword(lastLeft+offset,inputLength)
pw2 = reverse(pw2Inverted)

println("--- part 2 ---")
println(pw2)
end