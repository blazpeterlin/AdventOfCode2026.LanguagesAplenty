--SELECT 'Hello, World!' AS greeting;

CREATE TABLE input AS (SELECT content FROM read_text('input.txt'));
CREATE TABLE nums AS (SELECT CAST(unnest(string_split(content, E'\r\n')) AS INTEGER) AS num FROM input);

WITH Occurences AS (
    SELECT num, COUNT(*) AS c
    FROM nums
    GROUP BY num
), TopThree AS (
    SELECT num 
    FROM Occurences
    ORDER BY c DESC
    LIMIT 3
)
SELECT list_reduce(list(num), lambda acc, x: acc * x) AS SolutionPartOne FROM TopThree;


WITH Occurences AS (
    SELECT num, COUNT(*) AS c
    FROM nums
    GROUP BY num
), BottomThree AS (
    SELECT num 
    FROM Occurences
    ORDER BY c ASC
    LIMIT 3
)
SELECT list_reduce(list(num), lambda acc, x: acc * x) AS SolutionPartTwo FROM BottomThree;