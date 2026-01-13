// Character Validator 
// By Robin Campbell 13/01/2026

// Variables
int strength = 0;

int intelligence = 0;

int strengthBonus = 0;

int intelligenceBonus = 0;

// Set stat name
strength = GetStatValue("Strength");

intelligence = GetStatValue("Intelligence");

// Print bonus
strengthBonus = CalculateStatBonus(strength);
Console.WriteLine("Strength Bonus: " + strengthBonus);

intelligenceBonus = CalculateStatBonus(intelligence);
Console.WriteLine("Intelligence Bonus: " + intelligenceBonus);

// Character qualification
if (strengthBonus >= 1)
{
    Console.WriteLine("Your character qualifies to be a Warrior!");
}

if (intelligenceBonus >= 1)
{
    Console.WriteLine("Your character qualifies to be a Mage!");
}

// Function definitions

// Calculate Bonus
int CalculateStatBonus(int statValue)
{
    int statBonus = 0;

    statBonus = (statValue - 10) / 2;

    return statBonus;
}

// Validate Stats
bool IsStatValid(int statValue)
{
    bool valid = true;

    if ((statValue < 1) || (statValue > 20))
    {  
        valid = false; 
    }

    return valid;
}

// Requesting user to enter stats
// Character qualification
// Printing Stats
int GetStatValue(string statName)
{
    int statValue = 0;

    Console.WriteLine("What is your character's " + statName);

    statValue = Convert.ToInt32(Console.ReadLine());

    // Start of loop
    while (IsStatValid(statValue) == false)
    {
        Console.WriteLine(statName + " must be between 1 and 20. Try again.");

        statValue = Convert.ToInt32(Console.ReadLine());
    }

    return statValue;
}


