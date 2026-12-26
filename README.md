# Laboratory Work No. 3 in the Basics of Programming course (variant 4)

English | [Russian (Русский)](README_ru.md)

## Overview
The program implements 4 functional modes accessible via the main menu, along with one utility exit command.
All options are controlled using keys 1-5.

[This laboratory in flowcharts (draw.io)](Homework-IntroductionToSpeciality/draw.io-Lab3) (also this homework for Introduction to the Specialty course)

## Run
```bash
dotnet run
```

## Example of how the programm works
```
Добро пожаловать в программу «Лабораторная работа №3»
=====================================================
1. Отгадай ответ
2. Простой математический тест
3. Сортировка массива
4. Об авторе
5. Выход
=====================================================
Выберите необходимый пункт меню: 2

Сколько будет 9 + 0?
9 + 0 = 9
Сколько будет 3 * 8?
3 * 8 = 24
Сколько будет 3 - 4?
3 - 4 = 1
Количество правильных ответов: 2/3
Для выхода в меню нажмите на любую клавишу...
```

## Menu of program
### 1. Guess Function's Answer (method: `GuessAnswer`)
User inputs 2 number: `a` and `b`, after which program calculates the function value.
```text
f(a, b) = (cos(π)^7 + √(ln(b⁴))) / sin²(π/2 + a·π/180)
```
Pre-calculation checks:
- **Domain:** $b>0$ (otherwise, a message "no solutions" is displayed)
- **Validity of the expression under the square root:** $\ln(b^4) \ge 0$;
- **Division by zero** in the denominator
The result is rounded to 2 decimal places.
Then, a mini-game is launched: the user is given 3 attempts to guess the calculated answer. An exact match wins the game; otherwise, the correct answer is displayed.

### 2. Simple Math Test (method: `SimpleMathTest`)
Generates 3 random math problems with operands ranging from 0 to 9. The operator (+, -, *) is chosen randomly. The user inputs answers, and the number of correct amswers out of 3 is displayed at the end.

### 3. Sorting the Array  (method: `SortingArray`)
The user sets the array length (as an `int`).  The array is filled with random numbers (from 1 to 99). Then:
- create 2 copies of the original array;
- first copy sorts by Bubble sort, second - by Shell sort;
- the execution time is measured for each sorts using `Stopwatch`;
- if length of array is $\le 10$, the arrays are displayed (before and after sorting); 
- the time difference between the two algorithms is displayed in milliseconds

### 4. About author (method: `AboutAuthor`)
Just displays information ~~about me :)~~ about the author of the program.

### 5. Quit (method: `QuitProgram`)
Prompts for confirmation of quit using keys `д`/`н` (or `y`/`n`). Protected against invalid input.

## Helper Methods

| Method                                           | Description                                              |
| ------------------------------------------------ | -------------------------------------------------------- |
| `ReadInt()`/`ReadDouble()`                       | Safe input of an integer/floating-point number with validation   |
| `PrintArray()`                                   | Displays the array (only if length $\le 10$)                |
| `ReadLengthArray()`                              | Input of an integer length array with validation ($>0$) |
| `CreateArray()` / `InitArray()` / `CloneArray()` | Create, fill and copy array                              |
