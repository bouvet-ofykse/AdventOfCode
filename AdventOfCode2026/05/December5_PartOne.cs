namespace AdventOfCode2026._05;

public class December5_PartOne
{
    static string displayValue = "0";
    
    public static long CalculateSumOfInstructions()
    {
        string[] buttons = File.ReadAllText("../../../05/PuzzleInput.txt")
            .Split(" ", StringSplitOptions.RemoveEmptyEntries);

        HashSet<long> results = new HashSet<long>();

        var possibleOrders = GenerateOrders(buttons, 3);

        foreach (var instructions in possibleOrders)
        {
            displayValue = "0";

            foreach (var instruction in instructions)
            {
                ExecuteInstruction(instruction);
            }

            results.Add(long.Parse(displayValue));
        }

        return results.Sum();
    }
    
    static IEnumerable<List<string>> GenerateOrders(IEnumerable<string> buttons, int maxPresses)
    {
        yield return new List<string>();

        if (maxPresses == 0)
            yield break;

        foreach (var button in buttons)
        {
            foreach (var order in GenerateOrders(buttons, maxPresses - 1))
            {
                var newOrder = new List<string> { button };
                newOrder.AddRange(order);

                yield return newOrder;
            }
        }
    }
    
    
    static void ExecuteInstruction(string instruction)
    {
        string value = instruction.Trim('[', ']');

        if (value == "oct")
        {
            ReplaceWithOctalRepresentation();
        }
        else if (value == "bksp")
        {
            Backspace();
        }
        else if (value.StartsWith("*"))
        {
            Multiply(value.Substring(1));
        }
        else if (value.StartsWith("/"))
        {
            Divide(value.Substring(1));
        }
        else if (value.Contains("->"))
        {
            string[] parts = value.Split("->");
            Replace(parts[0], parts[1]);
        }
        else
        {
            Append(value);
        }
    }
    
    
    
    static void Append(string value)
    {
        if (displayValue == "0")
        {
            displayValue = value;
        }
        else
        {
            displayValue += value;
        }
    }
    
    static void Multiply(string value)
    {
        displayValue = (long.Parse(displayValue) * long.Parse(value)).ToString();
    }    
    
    static void Divide(string value)
    {
        displayValue = (long.Parse(displayValue) / long.Parse(value)).ToString();
    }    
    
    static void Replace(string valueA, string valueB)
    {
        displayValue = displayValue.Replace(valueA, valueB);
    }    
    
    static void ReplaceWithOctalRepresentation()
    {
        displayValue = Convert.ToString(Convert.ToInt64(displayValue), 8);
    }
    
    static void Backspace()
    {
        if (displayValue.Length == 1)
            displayValue = "0";
        else
            displayValue = displayValue.Substring(0, displayValue.Length - 1);
    }
}



