using System;
using System.Collections.Generic;

namespace DungeonCrawler
{
    class Skill
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Attribute { get; set; }
        public int RequiredAttributePoints { get; set; }

        public override string ToString()
        {
            return $"{Name} - {Description} - {Attribute} - Point Requirement:{RequiredAttributePoints}";
        }
    }

    class Character
    {
        public string Name { get; set; }
        public string Class { get; set; }
        public int Level { get; set; }
        public int HitPoints { get; set; }
        public int AvailableAttributePoints { get; set; }
        public List<Skill> Skills { get; } = new List<Skill>();

        // Factory method to create a character 
        public static Character Create(string name, string characterClass, int totalAttributePoints)
        {
            Character c = new Character();
            c.Name = name;
            c.Class = characterClass;
            c.Level = 1;
            c.AvailableAttributePoints = totalAttributePoints;
            c.HitPoints = 10 + (totalAttributePoints / 2);   
            return c;
        }

        public override string ToString()
        {
            string details =
                $"Name: {Name}, Class: {Class}, Level: {Level}, HitPoints: {HitPoints}, Available Attribute Points: {AvailableAttributePoints}";

            if (Skills.Count == 0)
            {
                return $"{details}\n\nSkills:\nThere are no skills assigned yet...!";
            }

            string skillsText = "";
            for (int i = 0; i < Skills.Count; i++)
            {
                skillsText += Skills[i].ToString();
                if (i < Skills.Count - 1)
                {
                    skillsText += "\n";
                }
            }

            return $"{details}\n\nSkills:\n{skillsText}";
        }
    }

    class Program
    {
        static void Main()
        {
            // List of characters 
            List<Character> characters = new List<Character>();

            // List of skills 
            List<Skill> skills = new List<Skill>
            {
                new Skill { Name = "Strike", Description = "A powerful strike.", Attribute = "Strength", RequiredAttributePoints = 10 },
                new Skill { Name = "Dodge", Description = "Avoid an attack.", Attribute = "Dexterity", RequiredAttributePoints = 15 },
                new Skill { Name = "Spellcast", Description = "Cast a spell.", Attribute = "Intelligence", RequiredAttributePoints = 20 }
            };

            bool running = true;

            while (running)
            {
                Console.WriteLine("Main Menu:");
                Console.WriteLine("1. Create a character");
                Console.WriteLine("2. Assign skills");
                Console.WriteLine("3. Level up a character");
                Console.WriteLine("4. Display all character sheets");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();
                if (choice == null) choice = "";

                switch (choice)
                {
                    case "1":
                        CreateCharacter(characters);
                        break;

                    case "2":
                        AssignSkill(characters, skills);
                        break;

                    case "3":
                        LevelUp(characters);
                        break;

                    case "4":
                        DisplayAll(characters);
                        break;

                    case "5":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid selection. Please enter a number in range (1..5):");
                        break;
                }
            }
        }

        static void CreateCharacter(List<Character> characters)
        {
            Console.Write("Enter name: ");
            string name = Console.ReadLine();
            if (name == null) name = "";
            name = name.Trim();

            Console.Write("Enter class: ");
            string characterClass = Console.ReadLine();
            if (characterClass == null) characterClass = "";
            characterClass = characterClass.Trim();

            int points;
            while (true)
            {
                Console.Write("Enter Total Attribute Points: ");
                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out points) && points >= 0)
                    break;

                Console.WriteLine("Please enter a valid non-negative integer.");
            }

            // Create & store the character
            Character c = Character.Create(name, characterClass, points);
            characters.Add(c);
        }

        static void AssignSkill(List<Character> characters, List<Skill> skills)
        {
            if (characters.Count == 0)
            {
                Console.WriteLine("There are no characters yet. Please create a character first.");
                return;
            }

            // Ask user which character to modify
            Character ch = FindCharacterByName(characters);
            if (ch == null)
            {
                return;
            }

            Console.WriteLine($"Total Attribute Points Available for this character: {ch.AvailableAttributePoints}");
            Console.WriteLine("Available skills:");

            // Show skill menu 
            for (int i = 0; i < skills.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {skills[i]}");
            }

            Console.Write("Select a skill to assign: ");
            string input = Console.ReadLine();
            if (input == null) input = "";

            int index;
            if (!int.TryParse(input, out index) || index < 1 || index > skills.Count)
            {
                Console.WriteLine($"Invalid selection. Please enter a number in range (1..{skills.Count}):");
                input = Console.ReadLine();
                if (!int.TryParse(input, out index) || index < 1 || index > skills.Count)
                {
                    return;
                }
            }
            Skill chosenSkill = skills[index - 1];

            // Check if character already has this skill
            bool alreadyHas = false;
            for (int i = 0; i < ch.Skills.Count; i++)
            {
                if (string.Equals(ch.Skills[i].Name, chosenSkill.Name, StringComparison.OrdinalIgnoreCase))
                {
                    alreadyHas = true;
                    break;
                }
            }

            if (alreadyHas)
            {
                Console.WriteLine($"{ch.Name} already has {chosenSkill.Name} skills!");
                return;
            }

            // Check attribute points
            if (ch.AvailableAttributePoints < chosenSkill.RequiredAttributePoints)
            {
                Console.WriteLine("Not enough attribute points are available!");
                return;
            }

            // Add skill and deduct points
            ch.Skills.Add(chosenSkill);
            ch.AvailableAttributePoints -= chosenSkill.RequiredAttributePoints;

            Console.WriteLine($"Skill: {chosenSkill.Name} added to {ch.Name}");
        }

        static void LevelUp(List<Character> characters)
        {
            if (characters.Count == 0)
            {
                Console.WriteLine("There are no characters yet. Please create a character first.");
                return;
            }

            Character ch = FindCharacterByName(characters);
            if (ch == null)
            {
                return;
            }

            // Level up logic
            ch.Level += 1;
            ch.HitPoints += 5;
            ch.AvailableAttributePoints += 10;

            Console.WriteLine($"{ch.Name} is now a Level:{ch.Level} Character.");
        }

        static void DisplayAll(List<Character> characters)
        {
            Console.WriteLine("All Characters in the character sheet.......................");

            if (characters.Count == 0)
            {
                Console.WriteLine("No characters yet.");
                Console.WriteLine("End.........................................................");
                return;
            }

            // Print each character's ToString()
            for (int i = 0; i < characters.Count; i++)
            {
                Console.WriteLine(characters[i].ToString());
            }

            Console.WriteLine("End.........................................................");
            Console.WriteLine();
        }

        static Character FindCharacterByName(List<Character> characters)
        {
            Console.Write("Enter character name: ");
            string name = Console.ReadLine();
            if (name == null) name = "";
            name = name.Trim();

            Character found = null;

            // Simple loop to find character by name
            for (int i = 0; i < characters.Count; i++)
            {
                if (string.Equals(characters[i].Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    found = characters[i];
                    break;
                }
            }

            if (found == null)
            {
                Console.WriteLine("Character not found.");
            }

            return found;
        }
                   
    }
}
