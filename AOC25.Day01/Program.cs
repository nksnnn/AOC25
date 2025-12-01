var input = File.ReadLines("input.txt");
var exampleInput = File.ReadLines("exampleInput.txt");

const int maxPosition = 99;
const int minPosition = 0;
const int goal = 0;

var position = 50;
var numberOfGoals = 0;
var numberOfEndOnGoals = 0;


/*
 * Verify if the number of steps will go below or over the max
 * If it is, then also verify if the remaining go over 99
 *
 * if yes, remove 99 until you're left with something that is under or equal to 99
 *
 * then remove or add the remaining steps to the position to finalize it
 */

foreach (var line in input)
{
    var steps = int.Parse(line[1..]);
    
    switch (line[0])
    {
        case 'L':

            if (position - steps < minPosition)
            {
                steps -= position + 1;
                position = maxPosition;

                while (position - steps < minPosition)
                {
                    steps -= position + 1;
                }
            }

            position -= steps;

            break;
        
        case 'R':

            if (position + steps > maxPosition)
            {
                steps -= maxPosition - position + 1;
                position = minPosition;

                while (position + steps > maxPosition)
                {
                    steps -= maxPosition + 1;
                }
            }

            position += steps;

            break;
            
        default:
            break;
    }

    if (position == goal) numberOfEndOnGoals++;
    
}

Console.WriteLine($"The amount of time the dial ended on {goal} after a rotation was done is {numberOfEndOnGoals}.");

/*
 * Check the amount of step, then go through them one by one
 * If they get to 0, add 1 to the amount of time they passed through 0
 *
 * Not the prettiest or most efficient, but it will work
 *
 * I couldn't for the life of me implement it properly in the first foreach :(
 */

position = 50;

foreach (var line in input)
{
    var steps = int.Parse(line[1..]);
    
    switch (line[0])
    {
        case 'L':

            while (steps > 0)
            {

                if (position == minPosition)
                {
                    position = maxPosition;
                } 
                else
                {
                    position--;
                }
                
                steps--;

                if (position == goal) numberOfGoals++;
            }

            break;
        
        case 'R':

            while (steps > 0)
            {
                if (position == maxPosition)
                {
                    position = minPosition;
                }
                else
                {
                    position++;
                }

                steps--;
                
                if (position == goal) numberOfGoals++;

            }

            break;
            
        default:
            break;
    }
}


Console.WriteLine($"The amount of time the dial passed through {goal} is {numberOfGoals}.");