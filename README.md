# My C# Learning Notes

What I learn while completing the Exercism C# challenges, with examples and mistakes to remember.

## Exercises

<!-- Keep this table in the order: #, Topic, Exercise, Solution, Learning notes. Number entries sequentially from 1 and continue this format when adding exercises. -->

| #   | Topic                                                  | Exercise                          | Solution                                                                                    | Learning notes                              |
| --- | ------------------------------------------------------ | --------------------------------- | ------------------------------------------------------------------------------------------- | ------------------------------------------- |
| 1   | Basics                                                 | Lucian's Luscious Lasagna         | [Code](./Basics/lucians-luscious-lasagna/LuciansLusciousLasagna.cs)                         | [Notes](#lucians-luscious-lasagna)          |
| 2   | Booleans and static methods                            | Annalyn's Infiltration            | [Code](./Booleans/annalyns-infiltration/AnnalynsInfiltration.cs)                            | [Notes](#annalyns-infiltration)             |
| 3   | Numbers, conditions and conversions                    | Cars, Assemble!                   | [Code](./NumbersAndIfs/cars-assemble/CarsAssemble.cs)                                       | [Notes](#cars-assemble)                     |
| 4   | Strings and text processing                            | Log Levels                        | [Code](./Strings/log-levels/LogLevels.cs)                                                   | [Notes](#log-levels)                        |
| 5   | Classes, objects and instance fields                   | Jedlik's Toys                     | [Code](./Classes/jedliks-toys/JedliksToys.cs)                                               | [Notes](#jedliks-toys)                      |
| 6   | Arrays, constructors and loops                         | Bird Watcher                      | [Code](./ArrsAndForLoops/bird-watcher/BirdWatcher.cs)                                       | [Notes](#bird-watcher)                      |
| 7   | Decimals, interest and while loops                     | Interest is Interesting           | [Code](./WhileLoops/interest-is-interesting/InterestIsInteresting.cs)                       | [Notes](#interest-is-interesting)           |
| 8   | Characters, Unicode and text cleanup                   | Squeaky Clean                     | [Code](./Chars/squeaky-clean/SqueakyClean.cs)                                               | [Notes](#squeaky-clean)                     |
| 9   | Generic lists and duplicate checks                     | Tracks on Tracks on Tracks        | [Code](./ListsAndTypes/tracks-on-tracks-on-tracks/TracksOnTracksOnTracks.cs)                | [Notes](#tracks-on-tracks-on-tracks)        |
| 10  | Constructors and object interaction                    | Need for Speed                    | [Code](./Constructors/need-for-speed/NeedForSpeed.cs)                                       | [Notes](#need-for-speed)                    |
| 11  | Randomness and shared instance fields                  | Roll the Die!                     | [Code](./Randomness/roll-the-die/RollTheDie.cs)                                             | [Notes](#roll-the-die)                      |
| 12  | Dates, times, parsing and formatting                   | Booking up for Beauty             | [Code](./Datetimes/booking-up-for-beauty/BookingUpForBeauty.cs)                             | [Notes](#booking-up-for-beauty)             |
| 13  | Nullability, ternaries and null checks                 | Tim from Marketing                | [Code](./Nullability/tim-from-marketing/TimFromMarketing.cs)                                | [Notes](#tim-from-marketing)                |
| 14  | Dictionaries, keys and value collections               | International Calling Connoisseur | [Code](./Dictionaries/international-calling-connoisseur/InternationalCallingConnoisseur.cs) | [Notes](#international-calling-connoisseur) |
| 15  | Inheritance, overrides and polymorphism                | Wizards and Warriors              | [Code](./Inheritance/wizards-and-warriors/WizardsAndWarriors.cs)                            | [Notes](#wizards-and-warriors)              |
| 16  | Extension methods and string ranges                    | Log Analysis                      | [Code](./ExtensionMethods/log-analysis/LogAnalysis.cs)                                      | [Notes](#log-analysis)                      |
| 17  | Tuples, local variables and string ranges              | Phone Number Analysis             | [Code](./Tuples/phone-number-analysis/PhoneNumberAnalysis.cs)                               | [Notes](#phone-number-analysis)             |
| 18  | Switches, type patterns and guards                     | Football Match Reports            | [Code](./Switches/football-match-reports/FootballMatchReports.cs)                           | [Notes](#football-match-reports)            |
| 19  | Enums, parsing and numeric casts                       | Logs, Logs, Logs!                 | [Code](./Enums/logs-logs-logs/LogsLogsLogs.cs)                                              | [Notes](#logs-logs-logs)                    |
| 20  | Exceptions, switch guards and return types             | Calculator Conundrum              | [Code](./Exceptions/calculator-conundrum/CalculatorConundrum.cs)                            | [Notes](#calculator-conundrum)              |
| 21  | Casting, type patterns and exact types                 | Secure Munchester United          | [Code](./Casting/secure-munchester-united/SecureMunchesterUnited.cs)                        | [Notes](#secure-munchester-united)          |
| 22  | Properties, accessors and validation                   | Weighing Machine                  | [Code](./Properties/weighing-machine/WeighingMachine.cs)                                    | [Notes](#weighing-machine)                  |
| 23  | Expression bodies, switch expressions and readonly     | The Weather in Deather            | [Code](./Expressions/the-weather-in-deather/TheWeatherInDeather.cs)                         | [Notes](#the-weather-in-deather)            |
| 24  | Method overloads, reuse and property initialization    | Wizards and Warriors 2.0          | [Code](./Classes2/wizards-and-warriors-2/WizardsAndWarriors2.cs)                            | [Notes](#wizards-and-warriors-20)           |
| 25  | UTC, time zones, daylight saving and cultures          | Beauty Salon Goes Global          | [Code](./Time/beauty-salon-goes-global/BeautySalonGoesGlobal.cs)                            | [Notes](#beauty-salon-goes-global)          |
| 26  | String alignment, Unicode and culture-aware formatting | High School Sweethearts           | [Code](./StringFormatting/high-school-sweethearts/HighSchoolSweethearts.cs)                 | [Notes](#high-school-sweethearts)           |
| 27  | Object initializers, nested objects and dictionaries   | Developer Privileges              | [Code](./ObjectInits/developer-privileges/DeveloperPrivileges.cs)                           | [Notes](#developer-privileges)              |
| 28  | Interfaces, comparison and sorting                     | Remote Control Competition        | [Code](./Interfaces/remote-control-competition/RemoteControlCompetition.cs)                 | [Notes](#remote-control-competition)        |
| 29  | Value equality, hash codes and sets                    | Face ID 2.0                       | [Code](./EqualityAndSets/faceid-2/Faceid2.cs)                                               | [Notes](#face-id-20)                        |
| 30  | Operator overloads, operand order and conversions      | Hyperia Forex                     | [Code](./OperatorOverload/hyperia-forex/HyperiaForex.cs)                                    | [Notes](#hyperia-forex)                     |
| 31  | Parameters, params, ref and out                        | Building Telemetry                | [Code](./Parameters/building-telemetry/BuildingTelemetry.cs)                                | [Notes](#building-telemetry)                |

## Lucian's Luscious Lasagna

### What I learned

- A **class** groups related code. A **method** is a function defined inside a class.
- `public` lets code outside the class call a method. Without an access modifier, methods in a class are private.
- `int` represents a whole number. Before a method name, it specifies the type of value the method returns.
- A **parameter** is a named input in a method definition, such as `int numOfLayers`. An **argument** is the value supplied when calling it, such as `3`.
- `return` sends a value back to the code that called the method. Another method can use that value directly or store it in a local variable.

### Example to remember

These methods belong inside the `Lasagna` class:

```csharp
public int PreparationTimeInMinutes(int numOfLayers)
{
    return numOfLayers * 2;
}

public int ElapsedTimeInMinutes(int numOfLayers, int minutesInOven)
{
    int prepMinutes = PreparationTimeInMinutes(numOfLayers);
    return prepMinutes + minutesInOven;
}
```

For 3 layers and 20 oven minutes, the preparation method returns `6`, and the elapsed-time method returns `26`.

Calling the preparation method reuses the calculation. The local variable `prepMinutes` names its result; using the method call directly in the addition also works.

### Mistake and fix

I initially left out `public`, so the tests could not call my methods. When adding it, I removed `int` by mistake. The correct declaration needs both: `public int MethodName(...)`.

### Verification

My test run reported **7 succeeded, 0 failed, and 0 skipped**. A skipped test does not run and counts as neither passed nor failed.

## Annalyn's Infiltration

### What I learned

- `bool` holds either `true` or `false`. Before a method name, it means the method returns a Boolean value.
- `!` means NOT: it flips `true` to `false` and `false` to `true`.
- `&&` means AND: both conditions must be true. `||` means OR: at least one condition must be true.
- A `static` method belongs to the class itself. I call it using the class name without creating an object.
- Local variables such as `escapeOptionOne` and `escapeOptionTwo` give names to conditions, making the rescue rules easier to follow.

### Example to remember

```csharp
static class QuestLogic
{
    public static bool CanFastAttack(bool knightIsAwake)
    {
        return !knightIsAwake;
    }
}
```

Call it using the class name:

```csharp
bool canAttack = QuestLogic.CanFastAttack(false);
// canAttack is true because the knight is asleep.
```

In `public static bool CanFastAttack(bool knightIsAwake)`, `public` allows callers outside the class to access the method, `static` means no object is needed, and the first `bool` is the return type. `bool knightIsAwake` declares the input parameter.

### Static methods versus instance methods

An **instance** is an individual object created from a class. The earlier `Lasagna` methods are instance methods, so I create a `Lasagna` object first:

```csharp
Lasagna lasagna = new Lasagna();
int prepMinutes = lasagna.PreparationTimeInMinutes(3);
```

The quest methods use the values passed into them and do not need information stored in an individual object, so static methods suit this exercise.

`QuestLogic` is also declared as a **static class**. I cannot create it with `new QuestLogic()`. To turn the earlier example into an instance method, I would need to remove `static` from both the class and the method.

`static` does not mean “cannot change.” A static field (a variable declared in a class) can hold a changing value shared across instances. An instance field gives each object its own value. A static method cannot directly access instance fields without an object to access them through.

### Reading the rescue logic

My solution names two ways to escape:

```csharp
bool escapeOptionOne = petDogIsPresent && !archerIsAwake;
bool escapeOptionTwo = !petDogIsPresent && (prisonerIsAwake && !knightIsAwake && !archerIsAwake);
return escapeOptionOne || escapeOptionTwo;
```

With the dog, the archer must be asleep. Without the dog, the prisoner must be awake and both guards must be asleep. The final `||` returns `true` if either escape option is possible.

### Verification

These examples were checked against the exercise source and test names.

## Cars, Assemble!

### What I learned

- `int` stores whole numbers; `double` can store fractional values such as `0.9` and `1193.4`.
- A range check needs two comparisons joined with `&&`: `speed >= 1 && speed <= 4` means speed is at least 1 AND at most 4.
- Dividing two integers discards the fractional part. `90 / 100` gives `0`, while `90.0 / 100` gives `0.9`.
- A local variable can be declared without a starting value, but every path that reaches a read of it must assign it first.
- A cast such as `(int)19.89` explicitly converts a value to another type. This conversion discards the fractional part, giving `19`; it does not round to the nearest integer.

### Declaring a variable before assigning it

```csharp
double successRate;
```

This declares an **uninitialized local variable**, not an undefined variable. C# knows its name and type, but it has no assigned value yet.

```csharp
double successRate;
if (speed == 0)
{
    successRate = 0.0;
}
else
{
    successRate = 1.0;
}
return successRate;
```

This simplified example is valid because both branches assign a value before `return` reads it. In my full `SuccessRate` method, every `if`/`else if` branch assigns a value, and the final `else` covers the remaining cases. Reading an unassigned local variable causes a compiler error.

### Converting units

The parentheses in `(int)(prodRatePerHr / 60)` make the division happen before the conversion. Casting the hourly rate first and then using integer division also gives the correct result for this exercise's nonnegative values, but dividing first expresses the intended calculation more clearly.

### Mistakes and fixes

| Mistake                          | Why it fails                                                                         | Fix                        |
| -------------------------------- | ------------------------------------------------------------------------------------ | -------------------------- |
| `1 <= speed <= 4`                | C# cannot chain comparisons this way; the first comparison produces a Boolean value. | `speed >= 1 && speed <= 4` |
| `double successRate = 90 / 100;` | Integer division produces `0` before it is stored as a `double`.                     | Use `0.9` or `90.0 / 100`. |
| `int(prodRatePerHr)`             | This is not C# cast syntax.                                                          | Use `(int)prodRatePerHr`.  |

## Log Levels

### What I learned

- String positions, called **indexes**, start at `0`. `IndexOf(":")` finds the first colon's index, or returns `-1` if it is absent.
- `Substring(startIndex)` returns everything from that index to the end. `Substring(startIndex, length)` returns a specified number of characters; the second argument is a count, not an ending index.
- `Trim()` removes whitespace, including spaces, tabs and line breaks, from both ends of a string. It does not remove whitespace inside the string.
- Strings are **immutable**: their text cannot be changed in place. Methods such as `Trim()` and `ToLower()` return a result that I must use or store.
- String interpolation inserts values into text: `$"{message} ({level})"`.

### Extracting the message

My `Message` method finds the colon, takes the text after it, and then trims that text:

```csharp
int colonIndex = logLine.IndexOf(":");
string message = logLine.Substring(colonIndex + 1);
return message.Trim();
```

For `"[ERROR]:  Invalid operation  "`:

```text
Substring → "  Invalid operation  "
Trim      → "Invalid operation"
```

`colonIndex + 1` skips the colon. Trimming after extraction removes the whitespace surrounding the message.

### Understanding the substring length

My `LogLevel` method uses:

```csharp
string level = logLine.Substring(1, colonIndex - 2);
return level.Trim().ToLower();
```

Starting at index `1` skips `[`. Before the colon are the level's letters and two brackets, so subtracting `2` from the colon's index gives the number of letters.

| Input                | Colon index | Length (`colonIndex - 2`) | Extracted text |
| -------------------- | ----------- | ------------------------- | -------------- |
| `"[INFO]: Hello"`    | 6           | 4                         | `"INFO"`       |
| `"[ERROR]: Hello"`   | 7           | 5                         | `"ERROR"`      |
| `"[WARNING]: Hello"` | 9           | 7                         | `"WARNING"`    |

The length adjusts to each level. `ToLower()` then produces `"info"`, `"error"` or `"warning"`.

### Adding one versus incrementing

| Expression       | Value used by `Substring()`                        | Changes `colonIndex`? |
| ---------------- | -------------------------------------------------- | --------------------- |
| `colonIndex + 1` | The next index                                     | No                    |
| `++colonIndex`   | The next index, after increasing the variable      | Yes                   |
| `colonIndex++`   | The original index, before increasing the variable | Yes                   |

`++colonIndex` can skip the colon, but `colonIndex + 1` keeps the variable pointing to the colon. Using `colonIndex++` as the argument would include the colon in the extracted text.

### Mistake and fix

Initially, I trimmed the whole log line before extracting the message. The space after the colon was still inside that line, so trimming could not remove it. I also extracted from the original `logLine`, which still contained any trailing whitespace.

## Jedlik's Toys

### What I learned

- A **class** is a template; an **instance** is an individual object created from it. `new RemoteControlCar()` creates a new car.
- `Buy()` is a **static method**, called on the class: `RemoteControlCar.Buy()`. Its return type is `RemoteControlCar`, so it returns a car object.
- **Instance fields** store each object's information between method calls. Each car has its own `_distance`, starting at `0`, and `_battery`, starting at `100`.
- `private` restricts access to the fields to code inside the class. Public methods let callers drive the car and read its displays.
- A `void` method returns no value. `Drive()` changes the car's stored distance and battery instead.

## Bird Watcher

### What I learned

- An **array** stores a fixed number of elements of the same type. Its indexes start at `0`, so the last element of a nonempty array is at `Length - 1`.
- A **constructor** runs when I create an object with `new`. It has the same name as its class and no return type, not even `void`.
- `this.birdsPerDay` identifies the object's field; `birdsPerDay` in the constructor is the incoming parameter. Assigning the array stores a reference to the same array, not a new copy.
- Assigning an `int` to a local variable copies its value. Changing that variable does not change the array element the value came from.
- A `for` loop gives me an index to use; a `foreach` loop gives me each element's value. I can use either to build a running total or count matching elements.

### Understanding the constructor

```csharp
private int[] birdsPerDay;

public BirdCount(int[] birdsPerDay)
{
    this.birdsPerDay = birdsPerDay;
}
```

The field keeps the array available between method calls, just as the car fields in Jedlik's Toys keep distance and battery information.

```csharp
int[] counts = { 2, 5, 0, 7, 4, 1 };
BirdCount birdCount = new BirdCount(counts);
```

The constructor receives `counts`. The object's field and `counts` refer to the same array, so changing an element through either reference changes that shared array.

### Checking whether a value exists

```csharp
return Array.IndexOf(birdsPerDay, 0) != -1;
```

`Array.IndexOf` returns the first matching index, or `-1` when it cannot find the value. Comparing the result with `-1` checks whether a zero exists.

My original `!= 1` checked whether the result was anything except index `1`. It incorrectly returned `true` when no zero existed, because `-1 != 1` is true. It also returned `false` when the first zero was at index `1`.

### Summing up values

My `CountForFirstDays()` uses `birdsPerDay.AsSpan(0, numberOfDays)`. A **span** is a view of part of an existing array, not a copied array. The second argument is a length, so this selects the requested number of elements starting at index `0`. That length must fit within the array. The loop uses `i < days.Length` because an index equal to the length is already past the last element.

## Interest is Interesting

### What I learned

- `float` and `decimal` both represent numbers with fractional parts. `decimal` is normally used for money because it can represent decimal amounts more precisely.
- A **cast** explicitly converts a value to another type. `InterestRate()` returns a `float`, so I use `(decimal)` before calculating with a `decimal` balance. C# does not directly mix `float` and `decimal` in arithmetic.
- **Compound interest** means each year's interest is calculated using the updated balance, including previous interest. Reusing my methods also selects the correct rate when the balance crosses into a new range.

### Counting years with a while loop

```csharp
public static int YearsBeforeDesiredBalance(decimal balance, decimal targetBalance)
{
    int years = 0;

    while (balance < targetBalance) {
        balance = AnnualBalanceUpdate(balance);
        years++;
    }

    return years;
}
```

Each repetition represents one year:

1. Check whether the current balance is below the target.
2. Calculate and store the balance after one more year.
3. Increase the year count by one, then check the condition again.

## Squeaky Clean

### What I learned

- The five tasks gradually extend one `Clean` method. Each new rule must preserve the behavior required by the earlier tasks.
- A `char` represents one UTF-16 code unit, written with single quotes, such as `'a'`. A `string` contains a sequence of these units, written with double quotes, such as `"a"` or `"CTRL"`. Some symbols, including many emoji, occupy two `char` values.
- `char.IsControl()` detects control characters such as tabs (`'\t'`), line breaks (`'\n'`) and the null character (`'\0'`). `char.IsLetter()` recognizes letters, including letters outside the English alphabet.
- An indexed `for` loop lets me replace array entries and inspect the next entry. Before accessing `letters[i + 1]`, I check `i + 1 < letters.Length`.
- `string.Concat(letters)` joins the array entries. Setting an entry to `""` makes it contribute no text to the result; it does not shorten the array.

### Immutable strings versus reassigning parameters

Strings are immutable, but an ordinary parameter can be reassigned. `Replace` returns a result that I need to store:

```csharp
identifier = identifier.Replace(' ', '_');
```

This makes the local parameter refer to the replacement string. It does not modify the original string or reassign the caller's variable:

```csharp
string original = "my Id";
string cleaned = Identifier.Clean(original);
// original is "my Id"; cleaned is "my_Id".
```

`Replace` was enough for task 1. The later rules need character checks and decisions, so my solution keeps the space replacement and adds a loop.

### Building and updating my array

`Split()` without arguments splits around whitespace, not into individual characters. Instead, I create an array and fill each entry with a one-character string:

```csharp
string[] letters = new string[identifier.Length];

for (int i = 0; i < identifier.Length; i++) {
    letters[i] = identifier[i].ToString();
}
```

The entries are strings so they can later hold `"CTRL"` or `""`. Assigning `character = "CTRL"` only reassigns a local variable; `letters[i] = "CTRL"` updates the array entry that will be joined into the result.

### Why character[0] always uses zero

For input `"ab\tc"`, the array contains `"a"`, `"b"`, `"\t"`, and `"c"`. When `i` is `2`:

```csharp
string character = letters[i]; // "\t": a string containing one tab
char currentChar = character[0]; // '\t': the tab itself
bool isControl = char.IsControl(currentChar); // true
```

`i` selects an array entry. `0` selects the first character inside that entry's string. The tab was at index `2` in the original input, but it is at index `0` in its own one-character string. `char.IsControl(character, 0)` is another way to check that same character.

### Applying the remaining rules

| Rule                    | How my implementation handles it                                                                                    |
| ----------------------- | ------------------------------------------------------------------------------------------------------------------- |
| Control characters      | Replace the entry with `"CTRL"`.                                                                                    |
| Hyphens                 | Set the hyphen entry to `""`, then uppercase the next entry with `ToUpperInvariant()` if it exists.                 |
| Nonletters              | Remove entries for which `!char.IsLetter(currentChar)` is true, except underscores, which task 1 needs to preserve. |
| Lowercase Greek letters | Remove characters in the inclusive range from `'\u03B1'` to `'\u03C9'`.                                             |

`ToUpperInvariant()` uses casing rules that do not depend on the computer's language settings. An `if` / `else if` chain selects just one branch per iteration, so control characters and hyphens get their special handling before the removal rules.

### Unicode lookalikes and the failing tests

I accidentally used `⍵` (U+2375) instead of Greek lowercase `ω` (U+03C9). The larger numeric value made my range too wide and removed letters such as `ḃ` and `Ḃ`. Three tests failed because those letters disappeared.

Unicode escapes avoid that visual mix-up. `\u` followed by four hexadecimal digits identifies the character directly:

```csharp
else if (currentChar >= '\u03B1' && currentChar <= '\u03C9') {
    letters[i] = "";
}
```

`'\u03B1'` means `'α'`, and `'\u03C9'` means `'ω'`. The comparisons include both boundaries. On a Mac, Control + Command + Space opens Character Viewer, but Unicode escapes are easier to distinguish in this check.

### Other ways to build the result

I could also accumulate text with `string result = "";` and `+=`, or use a `StringBuilder` and `Append()`. Repeated string concatenation creates replacement strings and copies the accumulated text. `StringBuilder` uses a mutable buffer, which can avoid repeated copying when there are many additions. My final solution uses an array and joins it once.

`var result = new StringBuilder();` and `StringBuilder result = new StringBuilder();` declare the same type. `var` asks the compiler to infer the type; it does not make the value mutable or change how it works.

## Tracks on Tracks on Tracks

### What I learned

- `List<T>` is a **generic type**: `T` is a placeholder for the type of items it stores. `List<string>` stores strings and can grow or shrink as items are added or removed.
- `new List<string>()` creates an empty list. A collection initializer such as `new List<string> { "C#", "Clojure", "Elm" }` creates a list with starting values in that order.
- `.Count` is a property that gives the number of items; it needs no parentheses. `.Contains(language)` is a method that returns whether an item is present.
- List indexes start at `0`. Before reading an item, I must check that its index is less than `.Count`.
- A method can change a list without returning the list. Its return type tells me what, if anything, I can use from the call.

### Changing a list and returning a value

| List method        | What it changes                              | What it returns                      |
| ------------------ | -------------------------------------------- | ------------------------------------ |
| `Add(language)`    | Adds an item at the end.                     | `void`: no value.                    |
| `Reverse()`        | Reverses the items in the existing list.     | `void`: no value.                    |
| `Remove(language)` | Removes the first matching item, if present. | `bool`: whether an item was removed. |

My exercise methods return `List<string>`, so I first change the list and then return it:

```csharp
public static List<string> AddLanguage(List<string> languages, string language)
{
    languages.Add(language);
    return languages;
}
```

The same pattern works for `ReverseList` and `RemoveLanguage`. The caller and the parameter refer to the same list, so the caller sees these changes too.

My original `return languages.Add(language);` tried to return a value from a `void` method. `languages = languages.Reverse();` had the same problem. `return languages.Remove(language);` returned a Boolean where the exercise method required a list.

### Checking positions safely

`&&` and `||` use **short-circuit evaluation**: `&&` skips its right side when the left side is false; `||` skips its right side when the left side is true.

### Finding duplicates with foreach

```csharp
public static bool IsUnique(List<string> languages)
{
    var uniqueLangs = new List<string>();

    foreach (string lang in languages)
    {
        if (uniqueLangs.Contains(lang))
        {
            return false;
        }

        uniqueLangs.Add(lang);
    }

    return true;
}
```

`uniqueLangs` remembers the languages already visited. I check for a match before adding the current language; adding it first would make every check find a match.

For `"C#", "Elm", "C#"`, the loop remembers the first two languages, then returns `false` when it reaches the repeated `"C#"`. A `return` inside the loop exits the whole method. `return true` belongs after the loop because I can only declare the list unique after checking every item.

My unfinished version declared `bool isUnique;` without assigning it. Returning directly removes the need for that variable and gives every path a result.

## Need for Speed

### What I learned

- A **constructor** sets up a new object. It has the class's name and no return type. `new RemoteControlCar(5, 2)` passes speed and battery drain to the constructor.
- **Instance fields** remember each car's values between method calls. Speed and battery drain describe the car; battery and total distance change as it drives.
- `this.speed = speed;` copies the incoming parameter into the object's field. Receiving a parameter does not automatically save it for other methods.
- A method can change an object, report a value, or create an object. `Drive()` changes the car, `DistanceDriven()` reports its distance, and `Nitro()` creates a new car.
- One object can use another object's public methods. `RaceTrack` drives and checks the supplied car without accessing its private fields.

### Setting up each car

These fields and the constructor belong inside `RemoteControlCar`:

```csharp
private int battery;
private int speed;
private int batteryDrain;
private int distanceDriven = 0;

public RemoteControlCar(int speed, int batteryDrain)
{
    this.speed = speed;
    this.battery = 100;
    this.batteryDrain = batteryDrain;
}
```

`RaceTrack(int distance)` follows the same pattern: `this.distance = distance;` stores the track's length for later use.

### Driving changes the stored values

```csharp
public void Drive()
{
    if (!BatteryDrained())
    {
        this.distanceDriven += this.speed;
        this.battery -= this.batteryDrain;
    }
}
```

`!BatteryDrained()` means the car still has enough charge for a drive. If that condition is false, neither field changes. `+=` adds to the existing value; `-=` subtracts from it.

For a car with speed `5` and battery drain `2`:

`Drive()` returns `void` because it changes the car rather than returning a result. `DistanceDriven()` returns the saved total without changing it.

### A drained battery does not have to be empty

The question is whether there is enough charge for another drive. With `40%` remaining and a drain of `60%`, the car cannot drive. When battery and drain are equal, it can drive once more, so the comparison is `<`, not `<=`.

### Checking whether the car finishes

This method belongs inside `RaceTrack`:

```csharp
public bool TryFinishTrack(RemoteControlCar car)
{
    while ((car.DistanceDriven() < this.distance) && !car.BatteryDrained())
    {
        car.Drive();
    }

    return car.DistanceDriven() >= this.distance;
}
```

The loop continues while the car has not finished AND has enough battery.

The final `>=` checks whether the car reached or passed the finish line. A car can succeed even if its last drive drains the battery. The method drives the supplied car, so the caller sees its updated distance and battery afterward.

### Mistakes and fixes

| Mistake                                                       | Why it fails                                                               | Fix                                                                               |
| ------------------------------------------------------------- | -------------------------------------------------------------------------- | --------------------------------------------------------------------------------- |
| `var car = new RemoteControlCar();` directly inside the class | `var` cannot declare a field, and this constructor requires two arguments. | Remove the unnecessary field; the tests create cars with speed and battery drain. |
| Receiving `batteryDrain` without saving it                    | Other methods need the drain value after the constructor finishes.         | Add a field and assign `this.batteryDrain = batteryDrain;`.                       |
| Checking only `battery == 0`                                  | Some remaining charge may still be insufficient for a drive.               | Check `battery < batteryDrain`.                                                   |

## Roll the Die!

### What I learned

- `Random` is a class in the `System` namespace. A **namespace** groups related types. The normal import is `using System;`, not `using System.Random;`.
- This project enables **implicit usings** with `<ImplicitUsings>enable</ImplicitUsings>`, so `System` is imported automatically and I can write `Random` without adding an import.
- `Next(min, max)` returns a random whole number including `min` but excluding `max`. `Next(1, 19)` therefore gives a die roll from 1 through 18.
- `NextDouble()` returns a `double` from 0.0 up to, but excluding, 1.0.
- A **local variable** declared inside a method is available only within its scope. An **instance field** declared inside the class, outside its methods, can be reused by both methods. Each `Player` gets its own generator.

### Creating the generator once

My solution reuses one generator for both methods:

```csharp
public class Player
{
    private readonly Random random = new Random();

    public int RollDie()
    {
        return random.Next(1, 19);
    }

    public double GenerateSpellStrength()
    {
        double min = 0.0;
        double max = 100.0;
        return random.NextDouble() * (max - min) + min;
    }
}
```

In `Random random = new Random();`, the first `Random` is the type, `random` is the field name, and `new Random()` creates the generator. `private` limits access to code inside `Player`.

`readonly` means I cannot replace the field's generator after initialization or construction. It does not freeze the generator: calling its methods still produces new random values, which can sometimes repeat.

`random.NextDouble() * (max - min) + min` multiplies by the range's width, then shifts the result to start at `min`. Here, `min` is 0 and `max` is 100, so this is equivalent to `random.NextDouble() * 100`.

## Booking up for Beauty

### What I learned

- `DateTime` stores both a date and a time. It is **immutable**: operations such as `AddDays()` return a new value, so I must use or store the result.
- **Parsing** converts text into a value I can work with. `DateTime.Parse(appointmentDateDescription)` converts the appointment text into a `DateTime`.
- `DateTime.Now` gives the current local date and time.
- `appointmentDate.TimeOfDay` returns a `TimeSpan` representing the time elapsed since midnight.
- **Formatting** converts a value into text. `ToString("M/d/yyyy h:mm:ss tt")` controls how the appointment date and time appear in the description.

### Parsing the appointment text

```csharp
public static DateTime Schedule(string appointmentDateDescription)
{
    return DateTime.Parse(appointmentDateDescription);
}
```

For `"7/25/2019 13:45:00"`, this returns a value equivalent to `new DateTime(2019, 7, 25, 13, 45, 0)`.

**Culture** in this context means the language and regional conventions used to interpret or display date and time values. This exercise's tests set the culture to `en-US`, so `Parse` understands the numeric dates, month names, and weekday names without extra configuration. Text that cannot be parsed as a date causes a `FormatException`.

### Understanding the unfinished-method placeholder

The exercise originally contained a line like this:

```csharp
throw new NotImplementedException("Please implement Appointment.Schedule()");
```

| Part                      | Meaning                                                        |
| ------------------------- | -------------------------------------------------------------- |
| `NotImplementedException` | The exception type that signals unfinished code.               |
| `new`                     | Creates an exception object containing the supplied message.   |
| `throw`                   | Raises the exception and stops normal execution of the method. |

An **exception** signals a problem while the program is running. Code can catch and handle it; if it goes unhandled, it can stop the program. In this exercise, the test runner reports the thrown placeholder exception as a failed test. Implementing the method means replacing that placeholder with working code.

### Checking the afternoon boundaries

My solution creates these values inside `IsAfternoonAppointment`:

```csharp
TimeSpan timeOfTheDay = appointmentDate.TimeOfDay;
TimeSpan afternoonStart = new TimeSpan(12, 0, 0);
TimeSpan afternoonEnd = new TimeSpan(18, 0, 0);
```

The three constructor arguments are hours, minutes, and seconds. My condition is:

```csharp
timeOfTheDay >= afternoonStart && timeOfTheDay < afternoonEnd
```

Both comparisons must be true. Noon is included because of `>=`; 6 PM is excluded because of `<`. This builds on the range checks and `&&` used in earlier exercises.

| Appointment time | Is afternoon? |
| ---------------- | ------------- |
| `11:59:59`       | `false`       |
| `12:00:00`       | `true`        |
| `17:59:59`       | `true`        |
| `18:00:00`       | `false`       |

## Tim from Marketing

### What I learned

- `null` means a value is absent. `int?` can hold an integer or `null`; `string?` marks a string reference as possibly null for the compiler's checks. An empty string (`""`) is still a string value, not `null`.
- The **ternary operator**, `condition ? valueWhenTrue : valueWhenFalse`, chooses between two expressions. Only the chosen expression is evaluated.
- `is` checks whether a value matches a **pattern**, such as `null` or a type. `id is null` returns a Boolean; `id is not null` reverses that check.
- The **null-coalescing operator**, `??`, supplies a fallback value without assigning it. The **null-coalescing assignment operator**, `??=`, assigns the fallback only when the variable is null.
- `?.` calls a member only when the value is not null. For example, `department?.ToUpper()` returns uppercase text or `null`; it does not supply an `"OWNER"` fallback by itself.

### My completed solution

```csharp
static class Badge
{
    public static string Print(int? id, string name, string? department)
    {
        string printPrefix = id is null ? "" : $"[{id}] - ";
        department ??= "Owner";

        return $"{printPrefix}{name} - {department.ToUpper()}";
    }
}
```

The prefix includes the brackets and separator so they disappear together when the ID is missing. Both branches of the ternary produce strings. String interpolation inserts that prefix and the name into the badge text, building on the Log Levels exercise.

Assigning `"Owner"` before calling `ToUpper()` ensures the department is no longer null. `ToUpper()` returns uppercase text, so `"Owner"` becomes `"OWNER"` without changing the string in place.

### Reading the ternary as if/else

```csharp
string printPrefix;

if (id is null)
{
    printPrefix = "";
}
else
{
    printPrefix = $"[{id}] - ";
}
```

`is null` performs the check; `? :` chooses which string to use. The `?` in `int?` has a different role: it makes the integer type nullable.

### is versus ==

For my `int? id`, `id is null` and `id == null` give the same result. `==` checks equality, while `is` matches a pattern. Custom types can redefine `==`, which is called **operator overloading**, but they cannot redefine the behavior of `is null`.

| Expression        | What it checks                 |
| ----------------- | ------------------------------ |
| `id is null`      | Whether the ID is absent.      |
| `id is not null`  | Whether the ID has a value.    |
| `id == 734`       | Whether the ID equals 734.     |
| `value is string` | Whether the value is a string. |

### Mistakes and fixes

| Mistake                                                     | Why it fails                                                                               | Fix                                                                     |
| ----------------------------------------------------------- | ------------------------------------------------------------------------------------------ | ----------------------------------------------------------------------- |
| `id ?? ""`                                                  | An `int?` cannot use a string as its fallback this way.                                    | Use `id is null ? "" : $"[{id}] - "` to choose between two strings.     |
| `department ?? "Owner";`                                    | It does not assign the result, and this expression is not a valid standalone C# statement. | Use `department ??= "Owner";` or `department = department ?? "Owner";`. |
| Calling `department.ToUpper()` while it might still be null | Calling an instance method on null throws a `NullReferenceException`.                      | Assign the fallback first, then uppercase the resulting string.         |

`department ??= "Owner";` is equivalent here to:

```csharp
if (department is null)
{
    department = "Owner";
}
```

An existing department such as `"Marketing"` stays unchanged by this assignment. As with reassigning the parameter in Squeaky Clean, this changes the local parameter, not the caller's variable.

### Verification

I confirmed that all tests pass after the fix. The exercise tests cover an employee with an ID, an employee without an ID, an owner with an ID, and an owner without an ID. This records my reported test result; the tests were not rerun for this notes update.

## International Calling Connoisseur

### What I learned

- `Dictionary<int, string>` stores **key/value pairs**: each integer dialing code is a key associated with a string country name. Keys are unique.
- `dictionary[countryCode]` looks up a value by its key, not by its position. Even though this dictionary has integer keys, they are not list indexes.
- `ContainsKey(countryCode)` checks whether a key exists. Reading a missing key with `[]` throws a `KeyNotFoundException`; my lookup method checks first and returns `string.Empty` when the code is absent.
- Assigning `dictionary[countryCode] = countryName` replaces an existing value or adds a new entry if the key is absent. Task 7 requires updating only existing entries, so I check `ContainsKey()` before assigning.
- Like the lists in Tracks on Tracks on Tracks, a dictionary can change without being returned by the method that changes it. Changing the collection and returning a result are separate actions.

### Changing the dictionary and returning it

| Operation                       | What it does                                                | What it returns                     |
| ------------------------------- | ----------------------------------------------------------- | ----------------------------------- |
| `Add(countryCode, countryName)` | Adds a pair; throws an exception if the key already exists. | `void`: no value.                   |
| `Remove(countryCode)`           | Removes the pair if the key exists.                         | `bool`: whether a pair was removed. |
| `ContainsKey(countryCode)`      | Checks for the key without changing anything.               | `bool`: whether the key exists.     |

My exercise methods return `Dictionary<int, string>`, so I change the dictionary first and then return it:

```csharp
public static Dictionary<int, string> AddCountryToExistingDictionary(
    Dictionary<int, string> existingDictionary, int countryCode, string countryName)
{
    existingDictionary.Add(countryCode, countryName);
    return existingDictionary;
}
```

The caller and the parameter refer to the same dictionary, so the caller sees the added entry. Returning it does not create a copy. A bare `return;` cannot satisfy a method that promises to return a dictionary.

My removal method checks the key before calling `Remove()`. That works, but the check is optional here: removing a missing key simply returns `false` and leaves the dictionary unchanged.

### What .Values returns

For this dictionary, `.Values` returns a `Dictionary<int, string>.ValueCollection` containing the country names without their keys. It is a **live view**: changes to the dictionary are reflected in the collection. It is not a list and does not support positional access with `[i]`.

| Operation                  | `existingDictionary.Values` | `List<string>` |
| -------------------------- | --------------------------- | -------------- |
| Read `.Count`              | Yes                         | Yes            |
| Loop with `foreach`        | Yes                         | Yes            |
| Access an item using `[i]` | No                          | Yes            |

To use my preferred regular `for` loop, I copy the current values into a list:

```csharp
var countryNames = new List<string>(existingDictionary.Values);
```

The list is a separate collection. Later dictionary changes do not update it. This enables indexing but uses extra storage; a `foreach` loop over `.Values` would not need that copy.

### Finding the longest name with a for loop

My completed method is:

```csharp
public static string FindLongestCountryName(Dictionary<int, string> existingDictionary)
{
    string longestCountryName = string.Empty;
    var countryNames = new List<string>(existingDictionary.Values);

    for (int i = 0; i < countryNames.Count; i++) {
        if (countryNames[i].Length > longestCountryName.Length) {
            longestCountryName = countryNames[i];
        }
    }

    return longestCountryName;
}
```

`longestCountryName` remembers the longest name found so far. I compare the current name's `.Length` with the saved name's `.Length`, then save the name itself when it is longer. `.Count` counts names in the list; `.Length` measures each string.

Starting with `string.Empty` gives the comparison an initial length of zero. If the dictionary is empty, the loop never runs and the method returns `string.Empty`. Using `>` keeps the first encountered name when two names share the greatest length.

### Mistakes and fixes

| Mistake                                                    | Why it fails                                        | Fix                                                        |
| ---------------------------------------------------------- | --------------------------------------------------- | ---------------------------------------------------------- |
| `return existingDictionary.Add(countryCode, countryName);` | `Add()` returns no value.                           | Call `Add()`, then return the dictionary.                  |
| Using `i` before declaring it in the loop                  | The variable is not available outside its scope.    | Access list entries inside the loop where `i` is declared. |
| `existingDictionary.Values[i]`                             | The value collection does not support indexing.     | Copy the values into a list before using `[i]`.            |
| Comparing a name's `.Length` with a string variable        | One side is an integer and the other is a string.   | Compare both names' `.Length` values.                      |
| Assigning through `[]` without checking the key in task 7  | A missing key would be added, contrary to the task. | Guard the assignment with `ContainsKey()`.                 |

## Wizards and Warriors

### What I learned

- **Inheritance** lets child classes share behavior from a parent class. `Warrior : Character` means a warrior is a kind of character.
- An **abstract class** provides a shared foundation but cannot be created directly with `new Character(...)`. An abstract method has no body; a concrete child class must implement it.
- A **virtual method** supplies behavior that a child can replace using `override`. `Character.Vulnerable()` returns `false`; `Wizard` overrides it, while `Warrior` inherits it unchanged.
- `base("Wizard")` passes an argument to the parent constructor, which runs before the child constructor's body. A `protected` constructor is available to child classes; a `private` field is accessible only inside its declaring class.
- **Polymorphism** means the same method call can run different implementations depending on the actual object. A `Character target` can refer to a warrior or wizard, and `target.Vulnerable()` uses that object's implementation.

### Storing the character description

These members belong inside `Character`:

```csharp
private readonly string characterType;

protected Character(string characterType)
{
    this.characterType = characterType;
}

public override string ToString()
{
    return $"Character is a {characterType}";
}
```

`this.characterType` identifies the field, while the constructor parameter supplies its starting value. `readonly` allows assignment during initialization or construction and prevents later reassignment.

The child constructors call `base("Warrior")` and `base("Wizard")`. Both classes inherit this `ToString()` implementation, which replaces the method inherited from `object`. String interpolation inserts the stored type into the description.

### Same method name, different damage rules

`Character` declares the shared requirement:

```csharp
public abstract int DamagePoints(Character target);
```

Each child supplies its own implementation. Inside `Wizard`:

```csharp
public override int DamagePoints(Character target)
{
    if (spellPrepared)
    {
        return 12;
    }

    return 3;
}
```

The wizard checks its own spell state. The `target` parameter stays in the required method signature even though this implementation does not use it. `return` ends the method immediately, so the final `return 3;` runs only when the condition is false.

Inside `Warrior`:

```csharp
public override int DamagePoints(Character target)
{
    if (target.Vulnerable())
    {
        return 10;
    }

    return 6;
}
```

The warrior asks the character being attacked whether it is vulnerable. It does not need to check the target's class itself.

### Example to remember

```csharp
var warrior = new Warrior();
var wizard = new Wizard();

warrior.ToString();            // "Character is a Warrior"
wizard.Vulnerable();           // true
wizard.DamagePoints(warrior);  // 3
warrior.DamagePoints(wizard);  // 10

wizard.PrepareSpell();

wizard.Vulnerable();           // false
wizard.DamagePoints(warrior);  // 12
warrior.DamagePoints(wizard);  // 6
```

These are the expected results from the completed implementation. Attacking does not reset `spellPrepared`; this exercise does not require consuming the prepared spell.

## Log Analysis

### What I learned

- An **extension method** lets me call a helper as though it belongs to an existing type.
- In `log.SubstringAfter(": ")`, `log` becomes the `str` parameter and `": "` becomes the delimiter argument. A **delimiter** is text marking a boundary.
- `IndexOf(delimiter)` returns the delimiter's starting position. Adding `delimiter.Length` moves past the whole delimiter, including delimiters longer than one character.
- `IndexOf(delimiter, startIndex)` begins searching at `startIndex`. Its result is still a position in the original string, not a count of characters searched.
- Range syntax, `str[startIndex..endIndex]`, includes the start and excludes the end. It is syntax rather than a string method, and it produces the same text as `str.Substring(startIndex, endIndex - startIndex)`.

Unlike the instance methods from earlier exercises, these helpers do not require creating a `LogAnalysis` object. The `this` modifier keyword that comes before the first parameter enables the string-call syntax:

```csharp
string log = "[INFO]: File Deleted.";

log.SubstringAfter(": ");              // "File Deleted."
LogAnalysis.SubstringAfter(log, ": "); // Same call using static method syntax
```

### Understanding the search start and the range

For `"[INFO]: File Deleted."`:

```text
Character:  [ I N F O ] :
Index:      0 1 2 3 4 5 6
```

The opening delimiter `"["` starts at `0` and has length `1`, so `subStartIndex` is `1`.

```csharp
int endIndex = str.IndexOf("]", 1);
```

This means “find `"]"`, starting the search at position `1`.” It returns `5`, the closing bracket's position in the original string. Searching after the opening delimiter selects a closing delimiter that follows it.

### General helpers versus log-specific methods

Tasks 1 and 2 let the caller choose the delimiters. Tasks 3 and 4 know the log format and supply the delimiters themselves, reusing the helpers. These methods belong inside the same `LogAnalysis` class:

```csharp
public static string Message(this string str)
{
    return str.SubstringAfter(": ");
}

public static string LogLevel(this string str)
{
    return str.SubstringBetween("[", "]");
}
```

| General helper call              | Log-specific call | Result for `"[INFO]: File Deleted."` |
| -------------------------------- | ----------------- | ------------------------------------ |
| `log.SubstringAfter(": ")`       | `log.Message()`   | `"File Deleted."`                    |
| `log.SubstringBetween("[", "]")` | `log.LogLevel()`  | `"INFO"`                             |

This builds on calling one method from another in earlier exercises. The caller can ask for a message or level without needing to know the delimiters.

## Phone Number Analysis

### What I learned

- A **tuple** groups several values into one value.
- Names in a tuple return type describe the returned fields; they do not declare local variables inside the method. Local variables need their own declarations.
- `var` lets the compiler infer a local variable's type from its starting value. A comparison using `==` produces a `bool`; taking a slice of a string produces a `string`.
- Values in `return (IsNewYork, IsFake, LocalNumber);` fill the returned tuple by position. Local variable names do not have to match the tuple field names.
- Dot syntax reads a named tuple field: `phoneNumberInfo.IsFake` retrieves the Boolean already calculated by `Analyze`.

### Why local variables still need declarations

The return type `(bool IsNewYork, bool IsFake, string LocalNumber)` tells the caller what data it will receive. It does not create variables for the method's calculations.

Inside the method, either of these declarations creates a Boolean local variable (use one, not both):

```csharp
bool isNewYork = phoneNumber[0..3] == "212";
// Or let C# infer the same bool type:
var isNewYork = phoneNumber[0..3] == "212";
```

This is **type inference**: C# figures out the type from the expression on the right. The variable still has a fixed type. In contrast, `isNewYork = ...;` without `bool` or `var` assigns to an existing variable; it does not declare one.

My solution uses matching names for local variables and tuple fields, but they are separate declarations. Using `isNewYork`, `isFake`, and `localNumber` as local names and returning them in that order would still give callers the fields `IsNewYork`, `IsFake`, and `LocalNumber`.

### String ranges and counting from the end

This builds on ranges: indexes start at `0`, and a range includes its starting index but excludes its ending index.

For `"212-555-1234"`:

| Expression          | Selected positions   | Result   |
| ------------------- | -------------------- | -------- |
| `phoneNumber[0..3]` | Indexes 0, 1, and 2  | `"212"`  |
| `phoneNumber[4..7]` | Indexes 4, 5, and 6  | `"555"`  |
| `phoneNumber[^4..]` | Last four characters | `"1234"` |

`^4` means four positions from the end. Leaving the end of the range blank means continue to the end of the string.

## Football Match Reports

### What I learned

- A `switch` chooses a branch based on a value or its type.
- Several empty case labels can share one body.
- `break` exits the switch so execution continues after it. `return` exits the entire method. An assignment alone does not end a case.
- `default` handles inputs that match no case. Assigning a result in every branch ensures my local variable has a value before I return it.
- **Type pattern matching** checks an object's type and gives me a variable of that type. A `when` condition, called a **guard**, narrows when a case matches.

### Getting a type versus matching a type

`GetType()` returns an object's runtime type: the type of the value it actually contains.

```csharp
object report = 5000;
Console.WriteLine(report.GetType()); // System.Int32
```

### Where Incident comes from

Exercism supplies `Incident`, `Foul`, `Injury`, and `Manager` in [OffFieldActivitiesAndCharacters.cs](./Switches/football-match-reports/OffFieldActivitiesAndCharacters.cs). This project automatically includes its `.cs` files when compiling. Both files use the global namespace, so I can refer to those classes directly without importing the file.

A normal `using SomeNamespace;` directive lets me use types in that namespace by their short names. It does not import a source file.

### Specific types before general types

This builds on inheritance. `Injury : Incident` and `Foul : Incident` mean both types are kinds of incident.

```csharp
case Injury injury:
    description = $"Oh no! {injury.GetDescription()} Medics are on the field.";
    break;
case Incident incident:
    description = incident.GetDescription();
    break;
```

An injury matches both types, so I put `Injury` first to give it the special message. Putting `Incident` first would make the `Injury` case unreachable, causing a compiler error.

A foul uses the `Incident` case. Because `GetDescription()` is `virtual` and `Foul` overrides it, the call returns `"The referee deemed a foul."` automatically. I do not need a separate foul case.

### Using a guard instead of an if inside a case

```csharp
case Manager manager when manager.Club is null:
    description = manager.Name;
    break;
case Manager manager:
    description = $"{manager.Name} ({manager.Club})";
    break;
```

The first case requires both a `Manager` object and a missing club. The second handles the remaining managers. The guarded case must come first because the general case matches every manager.

For `new Manager("José Mourinho", null)`, the expected output is `"José Mourinho"`. For `new Manager("Jürgen Klopp", "Liverpool")`, it is `"Jürgen Klopp (Liverpool)"`.

## Logs, Logs, Logs!

### What I learned

- An **enum** defines named constants for a related set of choices.
- Without explicit assignments, enum values start at `0` and increase by one.
- `Substring(1, 3)` starts at index `1` and takes three characters. For `"[INF]: File deleted"`, it extracts `"INF"`.
- A `switch` maps each text code to an enum value. Each `return` exits the method, so these cases do not need `break`.
- Casting with `(int)logLevel` retrieves the enum's underlying integer for the short log format.

### Names and numbers

My enum assigns the required numbers explicitly:

```csharp
enum LogLevel
{
    Trace = 1,
    Debug = 2,
    Info = 4,
    Warning = 5,
    Error = 6,
    Fatal = 42,
    Unknown = 0,
}
```

The name makes the code readable; the number supplies the encoded level. `Unknown` has value `0` even though it appears last, because I assigned it explicitly.

### Understanding global::

Autocomplete suggested `global::LogLevel.Trace`. A **namespace** groups names in code; `global::` tells C# to begin looking in the outermost, global namespace.

My enum is declared outside any named namespace. In this exercise, `LogLevel.Trace` and `global::LogLevel.Trace` refer to the same value. The longer spelling can avoid confusion when another name would otherwise hide the enum.

### Mistake and fix

I originally used:

```csharp
return $"{logLevel}:{message}";
```

For `LogLevel.Error`, interpolation inserts the name `"Error"`, producing `"Error:Stack overflow"`. Assigning `Error = 6` does not make interpolation automatically use that number.

The corrected method casts before inserting the value:

```csharp
public static string OutputForShortLog(LogLevel logLevel, string message)
{
    return $"{(int)logLevel}:{message}";
}
```

`LogLine.OutputForShortLog(LogLevel.Error, "Stack overflow")` now produces `"6:Stack overflow"`.

## Calculator Conundrum

### What I learned

- An **exception** signals an error. `throw` stops the normal execution path and lets an exception handler deal with the error; without a matching handler, it remains unhandled.
- `nameof(operation)` produces the string `"operation"`, regardless of the parameter's current value.
- A `when` condition adds a **guard** to a switch case. `operand2 is 0` matches the constant zero; here, `operand2 == 0` also works.
- `break` exits the switch, `return` exits the method with a value, and `throw` transfers control through exception handling. A `break` immediately after `return` or `throw` is unreachable.

### Where SimpleOperation comes from

Exercism supplies [SimpleOperation.cs](./Exceptions/calculator-conundrum/SimpleOperation.cs) in the same project. Its `Addition`, `Multiplication`, and `Division` methods are static, so I call them through the class without creating an object.

These alternatives calculate the same answer:

```csharp
int throughHelper = SimpleOperation.Addition(16, 51); // 67
int throughOperator = 16 + 51;                       // 67
```

The helper uses `+` internally. Reusing the supplied methods follows the exercise setup and lets me focus on error handling. As with the supplied classes in Football Match Reports, I do not need to import the source file.

### Understanding nameof and exception arguments

```csharp
string operation = "+";

Console.WriteLine(operation);         // +
Console.WriteLine(nameof(operation)); // operation

throw new ArgumentOutOfRangeException(nameof(operation));
```

The exception above records `"operation"` as the invalid parameter's name. `nameof` lets the compiler check that the name exists and lets editor rename tools update the reference.

Constructor arguments depend on the exception type. In my solution, `new ArgumentException(nameof(operation))` uses `"operation"` as the error **message**, not the parameter name. To provide both, I could write:

```csharp
throw new ArgumentException("Operation cannot be empty.", nameof(operation));
```

`new ArgumentNullException()` is valid; `new ArgumentNullException(nameof(operation))` would also identify the parameter.

| Input                                | Required behavior                            |
| ------------------------------------ | -------------------------------------------- |
| `""`                                 | Throw `ArgumentException`.                   |
| `null`                               | Throw `ArgumentNullException`.               |
| An unsupported symbol, such as `"-"` | Throw `ArgumentOutOfRangeException`.         |
| `"/"` with a zero divisor            | Return `"Division by zero is not allowed."`. |

### Using a guard instead of a nested if

This builds on the guarded `Manager` case in Football Match Reports:

```csharp
case "/" when operand2 is 0:
    return "Division by zero is not allowed.";
case "/":
    result = SimpleOperation.Division(operand1, operand2);
    break;
```

The specific case comes first. It returns the message immediately, so neither division nor the final formatted return runs for a zero divisor. The general case handles the remaining divisions.

My solution prevents division by zero with a guard; it does not catch a `DivideByZeroException`. Throwing an exception and catching one with `try`/`catch` are separate operations.

### Mistakes and fixes

| Mistake                                 | Cause                                    | Fix                               |
| --------------------------------------- | ---------------------------------------- | --------------------------------- |
| Assigning the error message to `result` | An `int` cannot store a string.          | Return the message directly.      |
| Using a bare `return;`                  | `Calculate` promises to return a string. | Supply the string after `return`. |
| Adding `break` after `throw`            | Execution cannot reach that statement.   | Remove the unnecessary `break`.   |

Successful calculations reach the final interpolation:

```csharp
return $"{operand1} {operation} {operand2} = {result}";
// Calculate(16, 51, "+") returns "16 + 51 = 67".
```

## Secure Munchester United

### What I learned

- **Type pattern matching** checks whether an object can be treated as a type and gives me a variable of that type: `support is Staff member`.
- In `Staff member`, `Staff` is the type and `member` is a variable name. `Staff staff` also works: C# distinguishes uppercase and lowercase names. Neither form creates a new object.
- `is Staff` includes classes that inherit from `Staff`, directly or indirectly. I check specific types before general types when they need special behavior.
- `GetType()` returns an object's actual runtime type. Comparing it with `typeof(Security)` checks for exactly `Security`, excluding its subclasses.
- `string.Empty` represents the same empty string as `""`. It adds no characters during interpolation, but cannot remove spaces already written outside the expression.

`TeamSupport` is an **interface**: it requires implementing types to provide a readable `Title` property. `Staff` implements that interface and is abstract, so I cannot create `new Staff()`. Concrete child classes supply their titles. `Manager` and `Chairman` implement `TeamSupport` directly; they do not inherit from `Staff`.

This builds on inheritance.

### Broad checks versus exact types

`Security : Staff` and `SecurityJunior : Security` mean a security junior is both a security member and a staff member.

| Object                 | `is Staff` | `is Security` | `GetType() == typeof(Security)` |
| ---------------------- | ---------- | ------------- | ------------------------------- |
| `new Physio()`         | `true`     | `false`       | `false`                         |
| `new Security()`       | `true`     | `true`        | `true`                          |
| `new SecurityJunior()` | `true`     | `true`        | `false`                         |
| `new Manager()`        | `false`    | `false`       | `false`                         |

Task 1 returns staff titles. Task 2 adds the priority suffix to `Security` and its subclasses. Task 3 changes that rule: only an object whose exact type is `Security` receives the suffix.

Checking `Staff` first would return a security member's title immediately and end the method before the security branch could run.

The exercise guarantees non-null input, so no null check is needed before `GetType()`.

## Weighing Machine

### What I learned

- A **field** stores data inside an object. A **property** provides access to data and can run code when it is read or changed. `weight` and `Weight` are different names because C# is case-sensitive.
- `get` runs when I read a property. `set` runs when I assign to it. These blocks are called **accessors**; C# calls the appropriate one automatically.
- Inside a setter, `value` is the incoming value. In `wm.Weight = 60.5;`, the setter receives `60.5` as `value`.
- An **auto-implemented property**, such as `{ get; set; }`, lets C# create hidden storage. A custom getter must explicitly return the field or calculation I want to read.
- A property can be get-only. `Precision` keeps its initial value; `DisplayWeight` calculates a result each time I read it.

### Reading and writing a property

```csharp
var wm = new WeighingMachine(precision: 3);
wm.Weight = 60.5;                 // Runs Weight's set accessor.
double currentWeight = wm.Weight; // Runs Weight's get accessor.
```

My `Weight` property uses a **backing field**: a field that holds the property's data.

```csharp
private double weight;

public double Weight
{
    get
    {
        return weight;
    }
    set
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        weight = value;
    }
}
```

The setter checks the incoming number before storing it. The getter returns the stored number. If the weight is `70` and an assignment of `-5` throws, the assignment never reaches `weight = value;`, so the stored weight remains `70`.

### Replacing an if with ThrowIfNegative

I replaced this explicit check:

```csharp
if (value < 0)
{
    throw new ArgumentOutOfRangeException(nameof(Weight));
}
```

with:

```csharp
ArgumentOutOfRangeException.ThrowIfNegative(value);
```

The helper throws for a negative incoming value and returns normally otherwise. Zero is allowed. This builds on exceptions: throwing stops the normal execution path, so the later assignment does not run.

The exception details differ slightly. The helper call above automatically records `"value"` as the parameter name; the original check records `"Weight"`. To explicitly use the property name, I can write:

```csharp
ArgumentOutOfRangeException.ThrowIfNegative(value, nameof(Weight));
```

### Initial values and later assignments

My class uses a **primary constructor**: its parameter list appears directly after the class name. This shortened example shows how it initializes the get-only precision property:

```csharp
class WeighingMachine(int precision)
{
    public int Precision { get; } = precision;
    public double TareAdjustment { get; set; } = 5.0;
}
```

`new WeighingMachine(precision: 3)` initializes `Precision` to `3`. Callers can read it but cannot assign a new value to it. With a conventional constructor, I could instead assign `Precision = precision;` inside the constructor body.

`TareAdjustment` starts at `5.0`, then accepts later assignments such as `wm.TareAdjustment = 10;`. The initializer establishes the default; the setter accepts each new value. It also allows negative adjustments. I use `double`, matching the exercise's decimal literals and the `Weight` property.

### Calculating the display in get

```csharp
public string DisplayWeight
{
    get
    {
        double adjustedWeight = Weight - TareAdjustment;
        string formattedWeight = adjustedWeight.ToString($"F{Precision}");
        return $"{formattedWeight} kg";
    }
}
```

Reading `wm.DisplayWeight` runs this calculation using the current weight and tare adjustment. No separate display field or setter is needed.

With precision `3`, `$"F{Precision}"` produces `"F3"`. This format displays exactly three decimal places, rounding as needed and keeping trailing zeros. It returns a string without changing the stored weight. For the exercise's formatting culture:

| Weight    | Tare adjustment | Precision | DisplayWeight  |
| --------- | --------------- | --------- | -------------- |
| `100.770` | `10`            | `3`       | `"90.770 kg"`  |
| `100.770` | `10`            | `1`       | `"90.8 kg"`    |
| `100`     | `110.567`       | `3`       | `"-10.567 kg"` |

A negative input weight is rejected, but a negative display weight is allowed when the tare adjustment is larger than the input weight.

### Mistakes and fixes

| Mistake                                                                    | Cause                                                                                                    | Fix                                                                                         |
| -------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------- |
| Declaring `Precision` without initializing it from a constructor parameter | The property does not receive the requested precision.                                                   | Initialize it from `precision`.                                                             |
| Setting `tareAdjustment = 5.0;` inside the setter                          | Each assignment ignores the incoming `value`; this also does not establish a default at object creation. | Use `public double TareAdjustment { get; set; } = 5.0;`.                                    |
| Using a bare `get;` beside a setter that writes a separately named field   | The getter does not automatically read that field.                                                       | Use an auto-property for simple storage, or explicitly return the field in a custom getter. |
| Calculating `DisplayWeight` inside `set`                                   | Reading the property runs `get`, so the calculation does not run.                                        | Calculate and return the formatted result inside `get`.                                     |
| Ending a property block with `};`                                          | A property block without an initializer does not take a trailing semicolon.                              | End it with `}`; an initializer such as `= 5.0;` does need its semicolon.                   |

## The Weather in Deather

### What I learned

- **Refactoring** changes how code is written while preserving its behavior. Conditions, cutoffs and exceptions must still follow the original rules.
- An **expression** produces a value. An expression-bodied property or method uses `=>` instead of a block that simply returns an expression.
- A comparison already produces `true` or `false`. `HasHistory => recordDates.Count > 1` needs no extra `if` or ternary.
- A **ternary expression** chooses between two results: `condition ? resultIfTrue : resultIfFalse`.
- A **switch expression** checks its arms in order and produces the result of the first match. A `when` guard adds a condition to an arm.

This builds on the getters in [Weighing Machine](#weighing-machine) and switch guards in [Calculator Conundrum](#calculator-conundrum).

### Expression-bodied properties and methods

These two properties have the same behavior; I use only one version in my class:

```csharp
// A getter block.
public decimal LatestTemperature
{
    get
    {
        return reading.Temperature;
    }
}

// The shorter expression-bodied version.
public decimal LatestTemperature => reading.Temperature;
```

I read the shorter version as “when LatestTemperature is read, return reading.Temperature.” It evaluates the expression each time I read the property, so it uses the current reading. There is no setter.

Methods keep parentheses; properties do not:

```csharp
public bool HasHistory => recordDates.Count > 1;

public State RunSelfTest() =>
    reading.Equals(new Reading()) ? State.Bad : State.Good;
```

I access these as `station.HasHistory` and `station.RunSelfTest()`. The self-test returns `Bad` when the reading equals a default `Reading`, and `Good` otherwise. A default `Reading` has zero numeric values and the `Unknown` wind direction.

`AcceptReading` and `ClearAll` keep their blocks because each performs several actions. Shorter syntax is useful when it keeps the code easy to follow.

### Switch expressions for outlooks

A switch statement uses `case` labels and statements such as `return`. A switch expression uses arms such as `pattern => result` to produce a value. I chose switch expressions instead of nested ternaries for the outlook properties.

```csharp
public Outlook ShortTermOutlook => reading switch
{
    _ when reading.Equals(new Reading()) => throw new ArgumentException(),
    _ when reading.Pressure < 10 && reading.Temperature < 30 => Outlook.Cool,
    _ when reading.Temperature > 50 => Outlook.Good,
    _ => Outlook.Warm
};
```

The first `=>` introduces the property's expression body. Each `=>` inside the braces connects a switch arm to its result. Arms are separated by commas, and the property ends with a semicolon.

`_` matches any value. With `when`, the condition must also be true. The final `_` has no guard, so it handles anything left over. A `throw` expression raises an exception instead of producing an outlook.

```csharp
public Outlook LongTermOutlook => reading.WindDirection switch
{
    WindDirection.Southerly => Outlook.Good,
    WindDirection.Easterly when reading.Temperature > 20m => Outlook.Good,
    WindDirection.Easterly => Outlook.Warm,
    WindDirection.Northerly => Outlook.Cool,
    WindDirection.Westerly => Outlook.Rainy,
    _ => throw new ArgumentException()
};
```

The guarded easterly arm comes before the general easterly arm. If the wind is easterly and the temperature is above `20`, the first one returns `Good`. The second catches all remaining easterly readings, including exactly `20`, and returns `Warm`. Southerly wind returns `Good` at every temperature.

### The m suffix on numbers

`m` identifies a `decimal` literal; it is not a measurement unit:

```csharp
50     // int
50.0   // double
50m    // decimal
50.5m  // decimal with a fractional part
```

`Temperature` is a `decimal`. Comparing it with `50` works because C# converts the integer to a decimal. Writing `50m` makes the type explicit. Comparing it with `50.5` does not compile because C# does not implicitly mix `decimal` and `double`; I use `50.5m` instead.

### readonly fields and changing list contents

```csharp
private readonly List<DateTime> recordDates = [];
private readonly List<decimal> temperatures = [];
```

A `readonly` instance field can be assigned at its declaration or in an instance constructor. For these lists, it prevents replacing the list later; it does not freeze its contents.

Inside a regular method:

```csharp
recordDates.Add(DateTime.Now); // Allowed: changes the contents.
recordDates.Clear();           // Allowed: empties the same list.
// recordDates = [];           // Not allowed: replaces the list reference.
```

The `reading` field stays writable because `AcceptReading` and `ClearAll` assign it new values. A readonly field and a get-only property are different features, even though both restrict certain assignments.

### Understanding editor suggestions

A **namespace** groups type names and helps prevent naming conflicts. For example, `namespace WeatherApp;` would put the following types in that namespace, giving the class the full name `WeatherApp.WeatherStation`.

This exercise's solution and tests use the global namespace. I leave that arrangement unchanged; adding a namespace only to the solution would stop the supplied unqualified test references from finding its types.

A **primary constructor** puts parameters after the type name and lets member initializers use them. As with the earlier Weighing Machine example, a shortened illustration is:

```csharp
public struct TemperatureReading(decimal temperature)
{
    public decimal Temperature { get; } = temperature;
}
```

This is an illustration, not a replacement for the supplied `Reading`. The exercise explicitly says not to modify that struct or its enums. Editor recommendations are optional and must fit the exercise instructions.

## Wizards and Warriors 2.0

### What I learned

- **Method overloading** lets methods share a name when their parameter types or number of parameters differ. Changing only the return type is not enough.
- The compiler selects the overload using the arguments I supply. `Describe(character)` and `Describe(destination)` call different methods.
- I can reuse methods inside another method instead of repeating their logic. Each description then has one place to maintain.
- An enum value and a string are different types. I compare `travelMethod` with `TravelMethod.Walking`, then convert it to text when formatting the output.
- A non-nullable `string` property should have a non-null value when construction finishes. An initializer such as `= string.Empty;` provides one.

This builds on [enums](#logs-logs-logs), [ternary expressions](#the-weather-in-deather), and [property initializers](#weighing-machine).

### Choosing the travel wording

```csharp
public static string Describe(TravelMethod travelMethod)
{
    return $"You're traveling to your destination {(travelMethod == TravelMethod.Walking ? "by" : "on")} {travelMethod.ToString().ToLowerInvariant()}.";
}
```

The ternary chooses `"by"` when the value is `TravelMethod.Walking`, and `"on"` otherwise. Its parentheses are needed inside the interpolation so the colon belongs to the ternary rather than a format specifier.

`ToString()` converts the enum value to its name, such as `"Walking"`. `ToLowerInvariant()` returns lowercase text using rules independent of the computer's culture settings. Neither call changes the enum value.

| Travel method            | Required phrase | Why lowercasing alone is insufficient                      |
| ------------------------ | --------------- | ---------------------------------------------------------- |
| `TravelMethod.Walking`   | `by walking`    | Lowercasing `on Walking` still leaves the wrong word `on`. |
| `TravelMethod.Horseback` | `on horseback`  | Lowercasing fixes the name; `on` is already correct.       |

My first comparison, `travelMethod == "walking"`, did not compile because it compared an enum with a string. The correct comparison is `travelMethod == TravelMethod.Walking`.

### Reusing descriptions without repetition

These overloads belong inside `GameMaster`:

```csharp
public static string Describe(Character character, Destination destination, TravelMethod travelMethod)
{
    return $"{Describe(character)} {Describe(travelMethod)} {Describe(destination)}";
}

public static string Describe(Character character, Destination destination)
{
    return Describe(character, destination, TravelMethod.Walking);
}
```

The three-parameter overload calls the individual description methods in **character, travel, destination** order. The literal spaces between the interpolated results separate the sentences.

The two-parameter overload supplies walking as the default by calling the three-parameter overload. This is not a call back to itself: the extra argument selects a different overload. I do not need to repeat the sentence-building code.

### Initializing non-nullable properties

```csharp
// Inside Destination:
public string Name { get; set; } = string.Empty;

// Inside Character:
public string Class { get; set; } = string.Empty;
```

Without these initializers, the properties start as `null` when the objects are created. Assigning a value on a later line does not remove the warning about their state at the end of construction.

`string.Empty` is `""`, an existing string with zero characters; it is different from `null`, which means no string reference. The initializer supplies a starting value, and `set` still allows later assignments. It does not validate that a name is meaningful or nonempty.

## Beauty Salon Goes Global

### What I learned

- **UTC** (Coordinated Universal Time) is a shared reference for time. A salon's local clock time must be interpreted using that salon's time zone before converting it to UTC.
- `DateTime.ToLocalTime()` uses the computer's time zone. `TimeZoneInfo.ConvertTimeToUtc()` lets me supply a particular salon's time zone.
- `System.Runtime.InteropServices` contains tools for interacting with the runtime environment and code outside .NET. Here, I use `RuntimeInformation` to detect the operating system.
- `DateTime` values are immutable: methods such as `AddDays()` and `AddMinutes()` return new values without changing the original. Negative arguments move backward in time.
- A **culture** defines conventions such as date order. `CultureInfo` controls how date text is interpreted; `TimeZoneInfo` controls time zone conversions.

This builds on [date parsing](#booking-up-for-beauty), [enums](#logs-logs-logs), and [switch and ternary expressions](#the-weather-in-deather).

### 1. Converting UTC to the computer's local time

```csharp
public static DateTime ShowLocalTime(DateTime dtUtc)
{
    return dtUtc.ToLocalTime();
}
```

“Local” means the time zone configured on the computer running the code. It does not automatically mean New York or the salon's location. The conversion applies the local time zone's daylight saving rules for the date.

`DateTime.Kind` labels a value as `Utc`, `Local`, or `Unspecified`. The test constructs a date without a kind, so its kind is `Unspecified`; `ToLocalTime()` treats that kind as UTC when converting. The parameter name `dtUtc` describes the intended input but does not set its kind.

### 2. Scheduling a salon appointment in UTC

My `Schedule()` method parses the string, selects the salon's time zone, then converts the time to UTC:

```csharp
DateTime appointment = DateTime.Parse(
    appointmentDateDescription, CultureInfo.InvariantCulture);

// After selecting timeZoneId from the location:
TimeZoneInfo salonTimeZone =
    TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

return TimeZoneInfo.ConvertTimeToUtc(appointment, salonTimeZone);
```

`InvariantCulture` supplies consistent parsing rules regardless of the computer's region. It reads this task's numeric dates in month/day/year order. Parsing the supplied text, which has no time zone, leaves the kind `Unspecified`; the conversion then interprets it in `salonTimeZone`.

For example, Paris at **14:45 on July 25, 2019** becomes **12:45 UTC**. I let `TimeZoneInfo` apply the offset for that date rather than subtracting a fixed number of hours myself.

The operating system check needs this import:

```csharp
using System.Runtime.InteropServices;

// Inside the method:
bool isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
```

A **namespace** groups related types. The `using` directive lets me use the short name `RuntimeInformation` instead of its full name. `IsOSPlatform()` checks the operating system running the program; `OSPlatform.Windows` identifies the platform to check.

On my Mac, `isWindows` is `false`. The exercise uses these IDs:

| Salon    | Mac and Linux      | Windows                   |
| -------- | ------------------ | ------------------------- |
| New York | `America/New_York` | `Eastern Standard Time`   |
| London   | `Europe/London`    | `GMT Standard Time`       |
| Paris    | `Europe/Paris`     | `W. Europe Standard Time` |

```csharp
string londonId = isWindows ? "GMT Standard Time" : "Europe/London";
```

The ternary chooses the first value when the condition is true and the second otherwise. My Mac selects `"Europe/London"`. I keep both branches because the exercise requires the solution to work on all three operating systems. `OSPlatform.OSX` is the value used to check specifically for macOS.

### 3. Moving backward to an alert time

```csharp
return alertLevel switch
{
    AlertLevel.Early => appointment.AddDays(-1),
    AlertLevel.Standard => appointment.AddMinutes(-105),
    AlertLevel.Late => appointment.AddMinutes(-30),
    _ => throw new ArgumentOutOfRangeException(nameof(alertLevel))
};
```

One hour and 45 minutes equals `105` minutes. Negative arguments subtract time, and C# handles crossing day, month, and year boundaries. I must return or store the result because `appointment` itself does not change.

The final `_` matches any remaining value. Enum variables can contain unnamed numeric values, so this branch rejects an unexpected alert level. `nameof(alertLevel)` supplies the parameter name as text for the exception.

### 4. Comparing daylight saving status

After finding the salon's time zone, I compare two Boolean values:

```csharp
bool isDayLightSaving = salonTimeZone.IsDaylightSavingTime(dt);
bool wasDayLightSaving =
    salonTimeZone.IsDaylightSavingTime(dt.AddDays(-7));

return isDayLightSaving != wasDayLightSaving;
```

`!=` means “not equal.” A change from `false` to `true` means daylight saving started; a change from `true` to `false` means it ended. Matching values mean the status is the same at both dates. This comparison handles the exercise's seasonal changes without hard-coding transition dates.

For the London test on **April 1, 2019**, the earlier date is **March 25, 2019**. Daylight saving changed from inactive to active, so the result is `true`.

### 5. Parsing the salon's regional date format

My location switch selects `"en-US"` for New York, `"en-GB"` for London, and `"fr-FR"` for Paris. These cultures use month/day/year, day/month/year, and day/month/year respectively for the numeric dates in this exercise.

```csharp
CultureInfo culture = CultureInfo.GetCultureInfo(cultureName);

bool isValid = DateTime.TryParse(
    dtStr, culture, DateTimeStyles.None, out DateTime parsedDate);

return isValid ? parsedDate : DateTime.MinValue;
```

`CultureInfo` and `DateTimeStyles` are available through `using System.Globalization;`.

`TryParse()` returns a Boolean indicating success. The `out DateTime parsedDate` argument also declares a variable where the method stores the parsed value. On failure, that variable receives `DateTime.MinValue`; my ternary explicitly returns the same fallback.

`DateTimeStyles.None` requests no special parsing options. For this task's strings without time zones, the method reads the written date and time without converting them to UTC. `DateTime.MinValue` is **January 1, year 1, at midnight**.

| Input                   | Location | Result                                 |
| ----------------------- | -------- | -------------------------------------- |
| `"25/11/2019 13:45:00"` | London   | November 25, 2019 at 13:45             |
| `"25/11/2019 13:45:00"` | New York | `DateTime.MinValue`: 25 is not a month |
| `"11/25/2019 13:45:00"` | New York | November 25, 2019 at 13:45             |

I use `Parse()` in `Schedule()` because its date strings are guaranteed valid. I use `TryParse()` here because invalid date text is an expected case and needs a fallback instead of a parsing exception.

## High School Sweethearts

### What I learned

- Interpolation inserts values into text. Inside `{value,alignment:format}`, the comma controls spacing and the colon controls how the value is displayed.
- Positive alignment pads on the left; negative alignment pads on the right. The width is a minimum, so a longer value is not cut off.
- Unicode includes ASCII and many more characters. The outline heart `♡` can be written as `\u2661` in an ordinary C# string.
- `$@"..."` combines interpolation with a verbatim string. It preserves the spaces and line breaks used to draw the heart.
- `FormattableString` keeps the format and values available so I can apply a specific culture when producing the final string.

This builds on [string trimming and interpolation](#log-levels), [Unicode](#squeaky-clean), and [cultures](#beauty-salon-goes-global).

### 1. Choosing alignment or a format specifier

```csharp
$"{value,alignment:format}"
```

This shows the placeholder structure; `alignment` and `format` stand for the actual width and format I choose. Both parts are optional.

| Syntax           | Purpose                                     | Example                                        |
| ---------------- | ------------------------------------------- | ---------------------------------------------- |
| `{studentA,29}`  | Right-align within at least 29 characters   | Spaces before the name                         |
| `{studentB,-29}` | Left-align within at least 29 characters    | Spaces after the name                          |
| `{loadsOf:E}`    | Scientific notation                         | `55.5` becomes `5.550000E+001` with US culture |
| `{start:d}`      | Short date                                  | `22.01.2019` with German culture               |
| `{hours:N2}`     | Thousands separators and two decimal places | `1.535,22` with German culture                 |

`E+001` means multiply by 10 to the power of 1. Format letters are case-sensitive: for dates, `d` selects the short date and `D` selects the long date. Formatting changes the displayed text, not the original value.

### 2. Centering the heart between names

```csharp
return $"{studentA,29} \u2661 {studentB,-29}";
```

The first name takes a 29-character field and ends next to the heart. The second name starts next to the heart in another 29-character field. The space, heart, and space between them add 3 characters: **29 + 3 + 29 = 61**. The heart is character 31, the center. The exercise guarantees that the names fit.

ASCII represents 128 characters, including English letters, digits, basic punctuation, and control characters such as a newline. It has no heart character. Unicode includes those same characters with the same numbers, plus characters from many writing systems, symbols, and emoji.

```csharp
"Hello ♡"
"Hello \u2661"
```

These produce the same text. `\u2661` is a Unicode escape: the four digits are hexadecimal (base 16). Unicode writes this character's number as `U+2661`. This escape works in an ordinary string; a verbatim string preserves backslashes literally.

### 3. Drawing a fixed multiline banner

```csharp
public static string DisplayBanner(string studentA, string studentB)
{
    return $@"
     ******       ******
   **      **   **      **
 **         ** **         **
**            *            **
**                         **
**{studentA.Trim(),10}  +  {studentB.Trim(),-10}**
 **                       **
   **                   **
     **               **
       **           **
         **       **
           **   **
             ***
              *
";
}
```

`$` inserts the initials, while `@` preserves the artwork's line breaks and spaces. `Trim()` removes whitespace around each supplied set of initials before alignment. The test supplies `"L. G. "` and `"P. R. "`, each with a trailing space.

Each trimmed value has 5 characters. A width of 10 adds 5 spaces before the first set and after the second, producing:

```text
**     L. G.  +  P. R.     **
```

I asked whether the heart could be generated instead of typed line by line. `new string('*', 6)` produces `"******"`, and loops can generate patterns, but they still need rules for the number of stars and spaces on each line. A literal multiline string makes this fixed shape easy to inspect. Generation becomes more useful when the shape must support different sizes.

### 4. Formatting for German exchange students

```csharp
FormattableString statement =
    $"{studentA} and {studentB} have been dating since {start:d} - that's {hours:N2} hours";

return statement.ToString(
    System.Globalization.CultureInfo.GetCultureInfo("de-DE"));
```

`de-DE` selects German conventions for Germany. With `d`, the date becomes `22.01.2019`. With `N2`, the hours become `1.535,22`: the period separates thousands and the comma separates the fractional part. The `2` requests exactly two decimal places, including trailing zeros when needed.

The explicit `FormattableString` type keeps the values and formatting instructions until `ToString(culture)` creates the final string. Using `var` with this interpolated string would create an ordinary `string` immediately using the current culture. Applying German culture afterward would be too late to format the original values this way.

For the test's inputs, the result is:

```text
Norbert and Heidi have been dating since 22.01.2019 - that's 1.535,22 hours
```

### Mistakes and fixes

| Mistake                                                          | Cause                                                               | Fix                                                  |
| ---------------------------------------------------------------- | ------------------------------------------------------------------- | ---------------------------------------------------- |
| Leaving `{start:}` and `{hours:}` empty                          | The placeholders have no format after the colon.                    | Supply `d` and `N2`, then apply German culture.      |
| Splitting the initials across two source lines                   | A verbatim string preserves that line break in the output.          | Keep both initials and the plus sign on one line.    |
| Adding one extra space on each of the bottom seven artwork lines | The heart's right edge and tip no longer match the expected string. | Remove the extra spaces to match the test's artwork. |

The banner test calls `Trim()` on both complete strings. This removes whitespace only at their outer ends; it does not fix extra spaces or line breaks inside the heart.

## Developer Privileges

### What I learned

- An **object initializer** assigns properties as part of creating an object: `new Identity { Email = "admin@ex.ism", ... }`. The constructor still runs first; the initializer then assigns the listed properties.
- A property's name and its type are different: in `public Identity Admin { get; }`, `Admin` is the name and `Identity` is the type I create with `new`.
- A property can contain another object or a collection. Each assigned value must match that property's declared type.
- A dictionary entry needs both a key and a value. In `Dictionary<string, Identity>`, the key is a string and the value is a complete `Identity` object.
- `0.9m` is a `decimal` literal; `0.9` is a `double`. The `m` matches the type of `PhiltrumWidth`.

This builds on [classes and objects](#jedliks-toys), [lists](#tracks-on-tracks-on-tracks), [dictionaries](#international-calling-connoisseur), and [properties](#weighing-machine).

### 1. Initializing the Admin property

This declaration belongs inside `Authenticator`:

```csharp
public Identity Admin { get; } = new Identity
{
    Email = "admin@ex.ism",
    FacialFeatures = new FacialFeatures
    {
        EyeColor = "green",
        PhiltrumWidth = 0.9m
    },
    NameAndAddress = new List<string>
    {
        "Chanakya",
        "Mumbai",
        "India"
    }
};
```

The `= new Identity { ... };` initializes `Admin` when an `Authenticator` is created. A separate variable named `admin` would not automatically assign this property.

Inside the outer braces, I assign the three properties declared on `Identity`: `Email`, `FacialFeatures`, and `NameAndAddress`. Inside `new FacialFeatures`, I assign the properties declared on that class: `EyeColor` and `PhiltrumWidth`.

`NameAndAddress` is an `IList<string>`, which describes a list of strings. `new List<string>` creates a concrete list that supports it. The name and the two address parts are separate elements at indexes `0`, `1`, and `2`.

The supplied classes mark their properties `required`. For these classes, I must supply all of those properties when creating each object. This compiler check does not validate whether an email or address is meaningful.

`{ get; }` lets callers read `Admin` without replacing it through a setter. It does not freeze the returned object's writable properties or its list contents.

### 2. Putting objects into a dictionary

Each entry follows this pattern:

```text
{ key, value }
{ "Bertrand", an Identity object }
```

A dictionary initializer with one complete entry looks like this; my solution includes a second entry for Anders:

```csharp
public IDictionary<string, Identity> Developers { get; } =
    new Dictionary<string, Identity>
    {
        {
            "Bertrand",
            new Identity
            {
                Email = "bert@ex.ism",
                FacialFeatures = new FacialFeatures
                {
                    EyeColor = "blue",
                    PhiltrumWidth = 0.8m
                },
                NameAndAddress = new List<string>
                {
                    "Bertrand",
                    "Paris",
                    "France"
                }
            }
        }
    };
```

The outer braces contain dictionary entries. Each entry's braces group a key and its value; the braces after `new Identity` initialize the object used as that value. A comma separates entries.

I use the key to retrieve an object, then access its properties:

```csharp
var authenticator = new Authenticator();
Identity developer = authenticator.Developers["Bertrand"];
string email = developer.Email; // "bert@ex.ism"
string city = developer.NameAndAddress[1]; // "Paris"
```

### Mistakes and fixes

| Mistake                                                                   | Cause                                                                                                                             | Fix                                                                       |
| ------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------- |
| Writing `new Admin` and declaring a separate `var admin` inside the class | `Admin` is a property, not a class. `var` cannot declare a class field, and the separate declaration does not initialize `Admin`. | Initialize the property directly with `= new Identity { ... };`.          |
| Using a dictionary for facial features                                    | `Identity.FacialFeatures` expects a `FacialFeatures` object.                                                                      | Assign `new FacialFeatures { EyeColor = "green", PhiltrumWidth = 0.9m }`. |
| Assigning `Name`, `Address1`, and `Address2`                              | Those properties do not exist on `Identity`.                                                                                      | Put the three strings in the `NameAndAddress` list.                       |
| Using `0.9` for `PhiltrumWidth`                                           | A `double` is not implicitly converted to the required `decimal`.                                                                 | Use `0.9m`.                                                               |
| Leaving entries as `{ "Bertrand", }` and `{ "Anders", }`                  | Each dictionary entry is missing its value.                                                                                       | Add a complete `new Identity { ... }` after each key.                     |

## Remote Control Competition

### What I learned

- An **interface** describes capabilities a class must provide. Both car classes explicitly declare `: IRemoteControlCar`, even though they already have matching properties and methods.
- A property declared as `{ get; }` in an interface requires public reading. The implementing class can still use `{ get; private set; }` so its own methods can update the value.
- A class can implement multiple interfaces, separated by commas. The production car implements both `IRemoteControlCar` and `IComparable<ProductionRemoteControlCar>`.
- `IComparable<T>` requires a `CompareTo()` method. Here, `T` is `ProductionRemoteControlCar`: the type of object I compare this car with.
- `List<T>.Sort()` uses the cars' comparison method to order the existing list. It returns `void`, so I sort the list first and return the list separately.

This builds on [properties and accessors](#weighing-machine), [lists](#tracks-on-tracks-on-tracks), [nullability](#tim-from-marketing), and [polymorphism](#wizards-and-warriors).

### 1. Driving different cars through one interface

```csharp
public interface IRemoteControlCar
{
    int DistanceTravelled { get; }
    void Drive();
}
```

These declarations expose what callers can use without supplying the driving logic. Each car class implements the members and explicitly lists the interface in its declaration:

```csharp
public class ExperimentalRemoteControlCar : IRemoteControlCar
{
    public int DistanceTravelled { get; private set; }

    public void Drive()
    {
        DistanceTravelled += 20;
    }
}
```

The production car's `Drive()` adds 10 instead. The track accepts either car through the shared interface:

```csharp
public static void Race(IRemoteControlCar car)
{
    car.Drive();
}
```

`Race()` belongs inside `TestTrack`. Calling `TestTrack.Race(new ExperimentalRemoteControlCar())` runs the experimental car's implementation. Calling it with a production car runs that car's implementation. This is **polymorphism**: the same call uses different behavior depending on the object supplied.

A getter-only interface does not freeze the distance. `Drive()` can still update it through the class's private setter; callers using the interface can only read it.

### 2. Comparing one production car with another

```csharp
public class ProductionRemoteControlCar
    : IRemoteControlCar, IComparable<ProductionRemoteControlCar>
{
    public int DistanceTravelled { get; private set; }
    public int NumberOfVictories { get; set; }

    public void Drive()
    {
        DistanceTravelled += 10;
    }

    public int CompareTo(ProductionRemoteControlCar? other)
    {
        if (other is null)
        {
            return 1;
        }

        return NumberOfVictories.CompareTo(other.NumberOfVictories);
    }
}
```

`Drive()` and `CompareTo()` are separate methods inside the same class. Declaring the interface promises that `CompareTo()` exists; adding the method fulfills that promise.

Inside `CompareTo()`, `NumberOfVictories` belongs to the current car, while `other.NumberOfVictories` belongs to the car passed in. The integer's own `CompareTo()` performs the comparison.

| Result            | Meaning                            | Sorting position          |
| ----------------- | ---------------------------------- | ------------------------- |
| Less than zero    | This car has fewer victories       | Before the other car      |
| Zero              | The cars have equal victory counts | Equal for this comparison |
| Greater than zero | This car has more victories        | After the other car       |

The sign matters; callers should not require exactly `-1` or `1`. A zero result does not mean the two cars are the same object.

The `?` permits `other` to be `null`. By convention, an existing object compares greater than `null`, so that branch returns `1`. Otherwise, every path returns the comparison of the victory counts.

### 3. Returning the cars in ascending order

This method belongs inside `TestTrack`:

```csharp
public static List<ProductionRemoteControlCar> GetRankedCars(
    ProductionRemoteControlCar prc1,
    ProductionRemoteControlCar prc2)
{
    var cars = new List<ProductionRemoteControlCar> { prc1, prc2 };
    cars.Sort();
    return cars;
}
```

The list contains the two supplied car objects. `Sort()` uses `CompareTo()` to place the car with fewer victories first. If `prc1` has 3 victories and `prc2` has 2, the returned list contains `prc2` at index `0` and `prc1` at index `1`.

`CompareTo()` returns an **integer describing order**. `GetRankedCars()` returns a **list in that order**. Each method must return the type declared before its name.

## Face ID 2.0

### What I learned

- **Value equality** checks whether objects have matching data. **Reference equality** checks whether two variables refer to the exact same object.
- Overriding `Equals(object? obj)` defines value equality for my class. The override must match the inherited method's parameter type; `Equals(Identity auth)` cannot override it.
- Equal objects must return the same hash code. Matching hash codes alone do not prove equal values or a shared object: different values can produce a **collision**, meaning the same hash code.
- `HashSet<Identity>` stores unique identities using `GetHashCode()` and `Equals()`. `Add()` reports whether an identity was added; `Contains()` reports whether an equal identity is present.
- A collection stored in an instance field survives between method calls on that object. Creating it inside `Register()` would create a fresh, empty set on every call.

This builds on [overrides](#wizards-and-warriors), [type patterns](#secure-munchester-united), [instance fields](#jedliks-toys), and [expression bodies and readonly](#the-weather-in-deather).

### 1. Defining equality for facial features and identities

These methods belong inside `FacialFeatures`:

```csharp
public override bool Equals(object? obj)
{
    return obj is FacialFeatures other
        && EyeColor == other.EyeColor
        && PhiltrumWidth == other.PhiltrumWidth;
}

public override int GetHashCode()
{
    return HashCode.Combine(EyeColor, PhiltrumWidth);
}
```

`obj is FacialFeatures other` checks the type and gives the matching object the name `other`. It returns `false` for `null`. The `&&` operator stops when a condition is false, so the property comparisons run only after a successful type check. Both facial properties must match.

Inside `Identity`, I compare the email and reuse facial equality:

```csharp
public override bool Equals(object? obj)
{
    return obj is Identity other
        && Email == other.Email
        && FacialFeatures.Equals(other.FacialFeatures);
}

public override int GetHashCode()
{
    return HashCode.Combine(Email, FacialFeatures);
}
```

`HashCode.Combine(Email, FacialFeatures)` uses the facial object's hash code too. Both classes use the same properties for equality and hashing. Those properties are assigned in constructors and have no setters, keeping their values stable while the objects are stored in a set.

Equality compares any two identities. The special administrator values belong in `IsAdmin()`:

```csharp
public bool IsAdmin(Identity identity)
{
    var admin = new Identity(
        "admin@exerc.ism", new FacialFeatures("green", 0.9m));
    return admin.Equals(identity);
}
```

Checking only the admin email would accept an identity with the wrong face. `AreSameFace()` also reuses the equality code with `return faceA.Equals(faceB);`.

### 2. Using return or an arrow expression

These are alternative implementations of the same method, with the same behavior. I use only one inside `Identity`:

```csharp
public override int GetHashCode()
{
    return HashCode.Combine(Email, FacialFeatures);
}
```

```csharp
public override int GetHashCode()
    => HashCode.Combine(Email, FacialFeatures);
```

The arrow form is an **expression-bodied method**. For this value-returning method, it evaluates the expression and returns its result. A block with braces allows multiple statements, such as assigning a local variable before returning it.

### 3. Remembering registered identities

These members belong inside `Authenticator`:

```csharp
private readonly HashSet<Identity> registeredIds = new();

public bool Register(Identity identity)
{
    return registeredIds.Add(identity);
}

public bool IsRegistered(Identity identity)
{
    return registeredIds.Contains(identity);
}
```

Each `Authenticator` gets its own set. `new()` uses the field's declared type, `HashSet<Identity>`. `readonly` prevents replacing the field after initialization or construction; it does not prevent adding items to the set.

`Add()` returns `true` for a new identity and `false` for a duplicate. `Contains()` returns `false` for a missing identity, including when the set is empty. Neither method needs an extra `if` statement to produce its Boolean result.

```csharp
var authenticator = new Authenticator();
var first = new Identity("alice@example.com", new FacialFeatures("blue", 0.9m));
var sameValues = new Identity("alice@example.com", new FacialFeatures("blue", 0.9m));

authenticator.IsRegistered(first);      // false: the set is empty
authenticator.Register(first);          // true: added
authenticator.Register(sameValues);     // false: equal identity already stored
authenticator.IsRegistered(sameValues); // true: value equality recognizes it
```

### 4. Checking for the exact same object

```csharp
public static bool AreSameObject(Identity identityA, Identity identityB)
{
    return ReferenceEquals(identityA, identityB);
}
```

Assigning an object variable copies its reference; it does not create a second object. Calling `new Identity(...)` creates a separate object even if its values match:

```csharp
var a = new Identity("alice@example.com", new FacialFeatures("blue", 0.9m));
var b = a;
var c = new Identity("alice@example.com", new FacialFeatures("blue", 0.9m));
```

| Comparison                           | Result  | Reason                                                                          |
| ------------------------------------ | ------- | ------------------------------------------------------------------------------- |
| `ReferenceEquals(a, b)`              | `true`  | Both variables refer to one object.                                             |
| `ReferenceEquals(a, c)`              | `false` | The objects were created separately.                                            |
| `a.Equals(c)`                        | `true`  | My override compares their matching values.                                     |
| `a.GetHashCode() == c.GetHashCode()` | `true`  | Equal values must have matching hashes; this does not prove reference equality. |

### Mistakes and fixes

| Mistake                                                                    | Cause                                                                                                                        | Fix                                                                                                             |
| -------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------- |
| Writing `override Equals(Identity auth)` and checking only the admin email | The parameter type does not match the inherited method, and the comparison ignores the current identity and facial features. | Override `Equals(object? obj)`, compare both identities' values, and keep admin-specific values in `IsAdmin()`. |
| Creating a `HashSet` inside `Register()`                                   | Every call starts with an empty set, losing previous registrations.                                                          | Store the set in an instance field.                                                                             |
| Calling `add()`                                                            | C# method names are case-sensitive.                                                                                          | Use `Add()`.                                                                                                    |
| Comparing hash codes in `AreSameObject()`                                  | Separate objects can have the same hash code.                                                                                | Use `ReferenceEquals()`.                                                                                        |
| Leaving `AreSameFace()` throwing `NotImplementedException`                 | The placeholder throws whenever the tests call it, even though facial equality is implemented.                               | Return `faceA.Equals(faceB)`.                                                                                   |

## Hyperia Forex

### What I learned

- **Operator overloading** defines how operators such as `==`, `+`, and `*` work with my own type. These operators are declared as `public static` members inside `CurrencyAmount`.
- An **operand** is a value an operator acts on. In `amountA + amountB`, the two operands become the operator's `left` and `right` parameters.
- The return type must match the result. Comparisons return `bool`; arithmetic returns a new `CurrencyAmount` containing both the calculated amount and its currency.
- Parameter types and their order determine which overload is used. Supporting multiplication in both orders needs two declarations when one operand is `CurrencyAmount` and the other is `decimal`.
- Conversion operators define how a `CurrencyAmount` becomes another type. `explicit` requires a cast; `implicit` allows conversion without a written cast.

This builds on [method overloads](#wizards-and-warriors-20), [return types and exceptions](#calculator-conundrum), [casting](#secure-munchester-united), and [equality and hash codes](#face-id-20).

### 1. Checking currencies before comparing amounts

These operators belong inside the `CurrencyAmount` struct:

```csharp
public static bool operator ==(CurrencyAmount left, CurrencyAmount right)
{
    if (left.currency != right.currency)
    {
        throw new ArgumentException("Currencies must match.");
    }

    return left.amount == right.amount;
}

public static bool operator !=(CurrencyAmount left, CurrencyAmount right)
{
    return !(left == right);
}
```

For `amountA == amountB`, `left` receives `amountA` and `right` receives `amountB`. The currency check runs first. The exercise requires an exception for different currencies, even when the numeric amounts match.

C# requires `==` and `!=` to be declared together. Reusing `==` inside `!=` shares the currency check; `!` reverses the Boolean result. If `==` throws, `!=` also throws.

The `<` and `>` operators form another required pair. Each checks the currencies and then compares `left.amount` with `right.amount` using its corresponding operator.

### 2. Returning a complete currency amount

```csharp
public static CurrencyAmount operator +(CurrencyAmount left, CurrencyAmount right)
{
    if (left.currency != right.currency)
    {
        throw new ArgumentException("Currencies must match.");
    }

    return new CurrencyAmount(left.amount + right.amount, left.currency);
}
```

Adding `55 HD` and `100 HD` produces a new value representing `155 HD`. The result needs both fields, so the declared return type is `CurrencyAmount`. The constructor receives the sum and the shared currency. Subtraction follows the same pattern using `left.amount - right.amount`.

Changing the return expression alone is insufficient: the return type before `operator` must also describe the value being returned.

### 3. Why multiplication needs two declarations

```csharp
public static CurrencyAmount operator *(CurrencyAmount value, decimal factor)
{
    return new CurrencyAmount(value.amount * factor, value.currency);
}

public static CurrencyAmount operator *(decimal factor, CurrencyAmount value)
{
    return value * factor;
}

public static CurrencyAmount operator /(CurrencyAmount value, decimal divisor)
{
    return new CurrencyAmount(value.amount / divisor, value.currency);
}
```

`2m` is a `decimal` literal. Only one operand has a currency, so these operators do not need a currency-matching check.

| Expression          | Operand types, in order            | Declaration used               |
| ------------------- | ---------------------------------- | ------------------------------ |
| `amount * 2m`       | `CurrencyAmount`, `decimal`        | First multiplication overload  |
| `2m * amount`       | `decimal`, `CurrencyAmount`        | Second multiplication overload |
| `amountA + amountB` | `CurrencyAmount`, `CurrencyAmount` | Addition overload              |
| `amountB + amountA` | `CurrencyAmount`, `CurrencyAmount` | Same addition overload         |
| `amount / 2m`       | `CurrencyAmount`, `decimal`        | Division overload              |

C# does not automatically reverse the operands for a custom operator. Both multiplication orders are required by this exercise's tests. The second overload calls the first by placing `value` before `factor`; it does not call itself.

Addition, subtraction, equality, and comparisons each take two `CurrencyAmount` inputs. Reversing their values leaves the parameter types in the same order, so each operator needs only one declaration. This does not mean reversing values gives the same result: `amountA - amountB` can differ from `amountB - amountA`.

The exercise only requires `CurrencyAmount / decimal`, so there is no second division overload for the reversed order.

### 4. Converting to double and decimal

```csharp
public static explicit operator double(CurrencyAmount currAmount)
{
    return (double)currAmount.amount;
}

public static implicit operator decimal(CurrencyAmount currAmount)
{
    return currAmount.amount;
}
```

The parameter identifies the source type, and the type after `operator` identifies the destination type. Neither `explicit` nor `implicit` goes inside parentheses.

```csharp
var money = new CurrencyAmount(55.5m, "HD");
double approximateAmount = (double)money;
decimal exactAmount = money;
```

The `double` conversion requires a written cast and can lose precision for some decimal values. The `decimal` conversion returns the existing decimal field directly. Both conversions return only the number; the currency label is not part of the result.

### Mistakes and fixes

| Mistake                                                      | Cause                                                                                        | Fix                                                                                                         |
| ------------------------------------------------------------ | -------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------- |
| Declaring arithmetic operators with an `int` return type     | The declarations promise integers while the corrected bodies return `CurrencyAmount` values. | Change all five arithmetic declarations: `+`, `-`, both `*` overloads, and `/`, to return `CurrencyAmount`. |
| Making `*` and `/` take two currency amounts                 | The exercise scales an amount by a decimal factor or divisor.                                | Use `CurrencyAmount` and `decimal` parameters; add multiplication in the reversed order too.                |
| Writing `(explicit)` and using an `int` conversion parameter | The declaration has invalid syntax, and `int` has no `.amount` field.                        | Use `public static explicit operator double(CurrencyAmount currAmount)`.                                    |

## Building Telemetry

### What I learned

- `params string[] sponsors` lets callers provide several sponsor names as separate arguments. Inside the method, `sponsors` is an array.
- `ref` lets a method read and change the caller's variable. The caller must assign a value before passing it.
- `out` lets a method supply a value through a parameter. The caller does not need to initialize the variable, but the method must assign it on every path that returns normally.
- A method can return a `bool` to report success while supplying readings through `out` parameters. A `false` result does not remove the requirement to assign those outputs.
- `this.batteryPercentage` identifies the car's field when a parameter has the same name. The field stores the car's state between calls; the parameter supplies a reading to the caller.

This builds on [arrays and fields](#bird-watcher), [instance methods](#jedliks-toys), and [Boolean conditions](#annalyns-infiltration).

### 1. Storing and selecting sponsors with params

These methods belong inside `RemoteControlCar`:

```csharp
public void SetSponsors(params string[] sponsors)
{
    this.sponsors = sponsors;
}

public string DisplaySponsor(int sponsorNum)
{
    return sponsors[sponsorNum];
}
```

In `this.sponsors = sponsors`, the left side is the car's field and the right side is the incoming parameter. This stores a reference to the supplied array, not a copy of its elements.

```csharp
var car = RemoteControlCar.Buy();
car.SetSponsors("Exercism", "Walker Industries", "Acme Co.");
string selected = car.DisplaySponsor(1); // "Walker Industries"
```

Indexes start at `0`, so index `1` selects the second sponsor. `params` also allows an existing string array to be passed directly. The keyword itself permits zero arguments, although this task asks for one or more names.

### 2. Choosing ref or out

| Rule                                         | `ref` | `out`                            |
| -------------------------------------------- | ----- | -------------------------------- |
| Caller must assign an initial value          | Yes   | No                               |
| Method can read the incoming value           | Yes   | No; it must assign a value first |
| Method must assign before returning normally | No    | Yes, on every returning path     |
| Keyword appears in declaration and call      | Yes   | Yes                              |

An ordinary `int` parameter receives a copy of the caller's value. Assigning to that parameter does not change the caller's variable. With `ref` or `out`, assigning to the parameter changes the caller's variable.

`ref` is useful when a method needs to work with an existing value and possibly update it. `out` is useful when a method supplies an extra result alongside its return value, as `int.TryParse` does with a success flag and a parsed number. For a simple calculation with one result, returning the result is often clearer.

### 3. Reporting telemetry and remembering the latest serial number

```csharp
public bool GetTelemetryData(ref int serialNum,
    out int batteryPercentage, out int distanceDrivenInMeters)
{
    if (serialNum < latestSerialNum)
    {
        serialNum = latestSerialNum;
        batteryPercentage = -1;
        distanceDrivenInMeters = -1;
        return false;
    }

    latestSerialNum = serialNum;
    batteryPercentage = this.batteryPercentage;
    distanceDrivenInMeters = this.distanceDrivenInMeters;
    return true;
}
```

The assignment direction depends on the outcome:

| Outcome                     | Assignment                     | Purpose                                                                  |
| --------------------------- | ------------------------------ | ------------------------------------------------------------------------ |
| Incoming number is too old  | `serialNum = latestSerialNum;` | Correct the caller's variable to the highest previously accepted number. |
| Incoming number is accepted | `latestSerialNum = serialNum;` | Remember the number on the car without changing the caller's variable.   |

Equal serial numbers are accepted because the condition uses `<`, not `<=`.

Both branches assign the two `out` parameters before returning. Assigning `batteryPercentage = -1` changes the output variable, not the car's stored battery level. On success, `batteryPercentage = this.batteryPercentage` copies the actual reading into the output.

After two drives, a call with serial number `4` returns `true` and supplies `80` battery and `4` meters. A later call with serial number `1` returns `false`, changes that caller's serial number to `4`, and supplies `-1` for both readings.

### 4. Using the readings to calculate battery usage

This method belongs inside `TelemetryClient`:

```csharp
public string GetBatteryUsagePerMeter(int serialNum)
{
    bool success = car.GetTelemetryData(
        ref serialNum,
        out int batteryPercentage,
        out int distanceDrivenInMeters);

    if (!success || distanceDrivenInMeters == 0)
    {
        return "no data";
    }

    int batteryUsed = 100 - batteryPercentage;
    int usagePerMeter = batteryUsed / distanceDrivenInMeters;

    return $"usage-per-meter={usagePerMeter}";
}
```

`out int batteryPercentage` declares the output variable directly in the call. `!success` means the call failed, and `||` means either condition is enough to return `"no data"`. Checking distance before dividing prevents division by zero.

After two drives, the calculation is `(100 - 80) / 4 = 5`, so the result is `"usage-per-meter=5"`. Both operands are integers; integer division discards any fractional part, although this exercise's driving increments produce an exact result.

`GetBatteryUsagePerMeter` receives its own copy of the serial number because its parameter has no `ref` modifier. Passing that local parameter onward with `ref` lets `GetTelemetryData` change the local copy; it does not change the original caller's variable.

### Mistakes and fixes

| Mistake                                        | Cause                                                                                             | Fix                                                                     |
| ---------------------------------------------- | ------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------- |
| Returning `false` before assigning the outputs | `return` immediately exits, leaving the `out` parameters unassigned and causing a compiler error. | Assign both outputs to `-1` inside the failure branch before returning. |
| Placing failure assignments after the `if`     | Those statements run for accepted serial numbers instead of rejected ones.                        | Keep the correction and `-1` outputs inside the failure branch.         |
| Never updating `latestSerialNum`               | Later calls cannot detect a number older than the highest accepted one.                           | Store `latestSerialNum = serialNum` on success.                         |
| Reaching the end without a return value        | The method promises a `bool` but the success path supplies none, causing a compiler error.        | Supply the actual readings and return `true`.                           |
