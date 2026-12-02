
local lines = {}
for iL in  io.lines("input.txt") do
    lines[#lines + 1] = iL
end

--  tonumber()
local function head(t)
    local huh = 1
    return t[1]
end

local pattern = "roygbv"
local patternMaxLen = "oygbvr"
local patternX2 = pattern .. pattern

-- print((patternX2:find("r", 1, true)))
-- print((patternX2:find("r", 2, true)))
-- print((patternX2:find("r", 2, true)))

function travelDist (idxBefore, nextStr)
    local idxNext = patternX2:find(nextStr, idxBefore + 1, true)
    local dist = idxNext - idxBefore
    if (idxNext > 6) then idxNext = idxNext - 6 end

    return idxNext, dist
end

-- print("hi")

local inputProgram = lines[1]

function calcTotalDist(program)
    local loc = 1
    local totalDist = 0

    for idxCh = 1, program:len() do
        local str = program:sub(idxCh, idxCh)
        local dist = 0
        loc, dist = travelDist(loc, str)
        totalDist = totalDist + dist
    end

    return totalDist
end

function modifyForMaxDist(program)
    -- sort chars by their index of pattern
    local finalStrs = {}

    for i = 1, patternMaxLen:len() do
        finalStrs[i] = ""
    end

    for idxCh = 1, program:len() do
        local str = program:sub(idxCh, idxCh)
        local patternIdx = patternMaxLen:find(str, 1, true)
        finalStrs[patternIdx] = finalStrs[patternIdx] .. str
    end

    local totalStr = ""
    for i = #finalStrs, 1, -1  do
        totalStr = totalStr .. finalStrs[i]
    end

    return totalStr
end


print("----- part 1 -----")
print(calcTotalDist(inputProgram))
print("=====")


print("----- part 2 -----")
--print(totalDist)
local maxDistProgram = modifyForMaxDist(inputProgram)
print(maxDistProgram)
print(calcTotalDist(maxDistProgram))
print("=====")

-- print(head(lines))