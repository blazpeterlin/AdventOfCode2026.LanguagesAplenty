# puts "Hello, World!"


def add (a, b)
    a+b
end

lines = File.readlines(File.join(__dir__, "input.txt"), chomp: true)


gridLst = 
    lines.map.with_index { 
        |ln, j| ln.chars.map.with_index { 
            |ch, i| [[i,j],ch=="#"] 
        } 
    }.flat_map { it }
grid = gridLst.to_h

maxX = grid.keys.map { | (x, y) | x }.max
maxY = grid.keys.map { | (x, y) | y }.max

squares = 0
rotatedSquares = 0

# puts grid

for x in 0..maxX-1
    for y in 0..maxY-1
        next unless grid[[x,y]]

        for w in 1..(maxX)
            if grid[[x+w,y]] 
                && grid[[x,y+w]] 
                && grid[[x+w,y+w]]

                squares+=1                  
            end
            

            for rot in 0..(w-1)
                x1 = x + w - rot
                y1 = y + rot

                x2 = x + w - 2*rot
                y2 = y + w

                x3 = x - rot
                y3 = y + w - rot

                if grid[[x1,y1]]
                    && grid[[x2,y2]]
                    && grid[[x3,y3]]

                    rotatedSquares += 1    
                end
            end
        end
    end
end

puts "----- part 1 -----"
puts squares
puts "----- part 2 -----"
puts rotatedSquares
puts "============"