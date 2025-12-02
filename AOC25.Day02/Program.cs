using System.Text.RegularExpressions;

var input = File.ReadAllText("input.txt").Split(',');
var exampleInput = File.ReadAllText("exampleInput.txt").Split(',');

var invalidIdsPartOne = new List<ulong>();
var invalidIdsPartTwo = new List<ulong>();

var regexPartOne = @"^(\d+)\1$";
var regexPartTwo = @"^(\d+)\1+$";

foreach (var range in input)
{
    var rangeStart = ulong.Parse(range.Split('-')[0]);
    var rangeEnd = ulong.Parse(range.Split('-')[1]);

    while (rangeStart <= rangeEnd)
    {
        if (Regex.IsMatch(rangeStart.ToString(), regexPartOne)) invalidIdsPartOne.Add(rangeStart);
        if (Regex.IsMatch(rangeStart.ToString(), regexPartTwo)) invalidIdsPartTwo.Add(rangeStart);
        
        rangeStart++;
    }

}

var sum = invalidIdsPartOne.Aggregate<ulong, ulong>(0, (current, id) => current + id);
var sum2 = invalidIdsPartTwo.Aggregate<ulong, ulong>(0, (current, id) => current + id);

Console.WriteLine($"Part 1 sum: {sum} \nPart 2 sum: {sum2}");