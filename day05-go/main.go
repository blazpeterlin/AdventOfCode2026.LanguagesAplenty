package main

import (
	"bufio"
	"fmt"
	"log"
	"os"
	"strconv"
	"strings"
)

type FancyOperation int

const (
	Append FancyOperation = iota
	Multiply
	Divide
	Substitute
	Octal
	Backspace
)

type FancyButton struct {
	Op   FancyOperation
	Num1 int
	Num2 int
}

func (fb FancyButton) Press(screen string) string {
	switch fb.Op {
	case Append:
		returnS := strings.TrimLeft(screen+strconv.Itoa(fb.Num1), "0")
		if len(returnS) == 0 {
			return "0"
		}
		return returnS
	case Multiply:
		screenN, _ := strconv.Atoi(screen)
		return strconv.Itoa(screenN * fb.Num1)
	case Divide:
		screenN, _ := strconv.Atoi(screen)
		return strconv.Itoa(screenN / fb.Num1)
	case Substitute:
		prev := strconv.Itoa(fb.Num1)
		next := strconv.Itoa(fb.Num2)
		returnS := strings.TrimLeft(strings.ReplaceAll(screen, prev, next), "0")
		if len(returnS) == 0 {
			return "0"
		}
		return returnS
	case Octal:
		screenN, _ := strconv.ParseInt(screen, 10, 64)
		return strconv.FormatInt(screenN, 8)
	case Backspace:
		if len(screen) == 1 {
			return "0"
		}
		return screen[0 : len(screen)-1]
	default:
		return "big oof"
	}
}

func main() {
	fmt.Println("Hello, World!")

	words := readFile()
	buttons := ParseButtons(words)

	seenPart1 := findScreensPart1(buttons)
	totalPart1 := sumSeen(seenPart1)

	seenPart2 := findScreensPart2(buttons)
	totalPart2 := sumSeen(seenPart2)

	fmt.Println("--- Part 1 ---")
	fmt.Println(totalPart1)

	fmt.Println("--- Part 2 ---")
	fmt.Println(totalPart2)
}

func sumSeen(seen map[string]bool) int {
	total := 0
	for key := range seen {
		num, _ := strconv.Atoi(key)
		total += num
	}

	return total
}

func findScreensPart1(buttons []FancyButton) map[string]bool {
	s0 := "0"
	seenScreen := make(map[string]bool)

	seenScreen[s0] = true

	for _, b1 := range buttons {
		s1 := b1.Press(s0)
		seenScreen[s1] = true
		for _, b2 := range buttons {
			s2 := b2.Press(s1)
			seenScreen[s2] = true
			for _, b3 := range buttons {
				s3 := b3.Press(s2)
				seenScreen[s3] = true
			}
		}
	}

	return seenScreen
}

func findScreensPart2(buttons []FancyButton) map[string]bool {
	s0 := "0"

	seenScreen := make(map[string]bool)
	seenScreen[s0] = true
	horizonScreen := []string{s0}

	for len(horizonScreen) > 0 {
		currentScreen := horizonScreen[0]
		horizonScreen = horizonScreen[1:]

		for _, btn := range buttons {
			nextScreen := btn.Press(currentScreen)
			if len(nextScreen) > 4 {
				continue
			}

			if _, exists := seenScreen[nextScreen]; !exists {
				seenScreen[nextScreen] = true
				horizonScreen = append(horizonScreen, nextScreen)
			}
		}
	}

	return seenScreen
}

func ParseButtons(words []string) []FancyButton {
	var buttons []FancyButton

	for _, word := range words {
		nums := GrabNums(word)
		body := strings.Trim(word, "[]")

		var op FancyOperation

		if strings.Contains(body, "*") {
			op = Multiply
		} else if strings.Contains(body, "/") {
			op = Divide
		} else if strings.Contains(body, "->") {
			op = Substitute
		} else if strings.Contains(body, "oct") {
			op = Octal
		} else if strings.Contains(body, "bksp") {
			op = Backspace
		}

		buttons = append(buttons, FancyButton{Op: op, Num1: nums[0], Num2: nums[1]})
	}

	return buttons
}

func GrabNums(s string) []int {
	replaceSpace := []string{"[", "]", "*", "/", "->", "oct", "bksp"}

	iter := s
	for _, rep := range replaceSpace {
		iter = strings.ReplaceAll(iter, rep, " ")
	}

	numStrings := strings.Fields(iter)

	var resultNums []int

	for _, ns := range numStrings {
		n, _ := strconv.Atoi(ns)
		resultNums = append(resultNums, n)
	}

	for len(resultNums) < 2 {
		resultNums = append(resultNums, 0)
	}

	return resultNums
}

func readFile() []string {
	file, err := os.Open("input.txt")
	if err != nil {
		log.Fatal(err)
	}
	defer file.Close()

	scanner := bufio.NewScanner(file)
	scanner.Split(bufio.ScanWords)

	var words []string
	for scanner.Scan() {
		words = append(words, scanner.Text())
	}

	if err := scanner.Err(); err != nil {
		log.Fatal(err)
	}

	return words
}
