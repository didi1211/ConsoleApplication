using project.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace project;

public class Application
{
    private readonly ApplicationDbContext _dbContext;

    public Application(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Run()
    {

        var builder = new ConfigurationBuilder()
            .AddJsonFile($"appsettings.json", true, true);
        var config = builder.Build();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>();
        var connectionString = config.GetConnectionString("DefaultConnection");
        options.UseSqlServer(connectionString);

        using (var dbContext = new ApplicationDbContext(options.Options))
        {
            dbContext.Database.Migrate();
        }

        bool runApp = true;
        while (runApp)
        {
            DisplayMainMenu();
            string? userInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(userInput))
            {
                Console.WriteLine("Invalid input. Please enter a valid option.");
                continue;
            }

            switch (userInput)
            {
                case "1":
                    ShapesMenu();
                    break;
                case "2":
                    CalculatorMenu();
                    break;
                case "3":
                    GameMenu();
                    break;
                case "4":
                    runApp = false;
                    break;
                default:
                    Console.WriteLine("Invalid input. Please enter a valid option.");
                    break;
            }
        }
    }

    static void DisplayMainMenu()
    {
        Console.WriteLine("\nMain Menu");
        Console.WriteLine("1. Shapes");
        Console.WriteLine("2. Calculator");
        Console.WriteLine("3. Rock, Paper, Scissors");
        Console.WriteLine("4. Exit");
        Console.Write("Enter your choice: ");
    }








    void ShapesMenu()
    {
        bool continueInMenu = true;

        while (continueInMenu)
        {
            Console.WriteLine("\nShapes Menu");
            Console.WriteLine("1. Add Shape");
            Console.WriteLine("2. Show shape list");
            Console.WriteLine("3. Update shape");
            Console.WriteLine("4. Delete shape");
            Console.WriteLine("5. Back to Main Menu");
            Console.WriteLine("6. Exit application");
            Console.Write("Enter your choice: ");
            string? userInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(userInput))
            {
                Console.WriteLine("Invalid input. Please enter a valid option.");
                continue;
            }

            switch (userInput)
            {
                case "1":
                    AddShape();
                    break;
                case "2":
                    DisplayShapes();
                    break;
                case "3":
                    UpdateShape();
                    break;
                case "4":
                    DeleteShape();
                    break;
                case "5":
                    continueInMenu = false;
                    break;
                case "6":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid input. Please enter a valid option.");
                    break;
            }
        }
    }
    public void AddShape()
    {
        Console.WriteLine("Choose a shape to add:");
        Console.WriteLine("1. Rektangel");
        Console.WriteLine("2. Parallellogram");
        Console.WriteLine("3. Triangel");
        Console.WriteLine("4. Romb");

        Console.Write("Enter the number corresponding to the shape you want to add: ");
        if (!int.TryParse(Console.ReadLine(), out int shapeChoice) || shapeChoice < 1 || shapeChoice > 4)
        {
            Console.WriteLine("Invalid input. Please enter a valid number between 1 and 4.");
            return;
        }

        string type = "";
        double baseLength = 0, height = 0, sideLengthA = 0, sideLengthB = 0, sideLengthC = 0;
        switch (shapeChoice)
        {
            case 1: // Rektangel

                type = "Rektangel";
                baseLength = ReadInput("Enter base length");
                height = ReadInput("Enter height");
                break;
            case 2: // Parallellogram
                type = "Parallellogram";
                baseLength = ReadInput("Enter base length");
                height = ReadInput("Enter height");
                sideLengthB = ReadInput("Enter side length");
                break;
            case 3: // Triangel
                type = "Triangel";
                height = ReadInput("Enter height");
                baseLength = ReadInput("Enter base length");
                sideLengthA = ReadInput("length of the first side");
                sideLengthB = ReadInput("length of the second side");
                sideLengthC = ReadInput("length of the third side");
                break;
            case 4: // Romb
                type = "Romb";
                height = ReadInput("Enter height");
                baseLength = ReadInput("Enter base length");
                break;


        }

        baseLength /= 100.0;
        height /= 100.0;
        sideLengthA /= 100.0;
        sideLengthB /= 100.0;
        sideLengthC /= 100.0;

        double area = 0, perimeter = 0;
        switch (type)
        {
            case "Rektangel":

                area = baseLength * height;
                perimeter = 2 * (baseLength + height);
                break;

            case "Parallellogram":
                area = baseLength * height;
                perimeter = 2 * (baseLength + sideLengthB);
                break;
            case "Triangel":
                area = (baseLength * height) / 2;
                perimeter = sideLengthA + sideLengthB + sideLengthC;
                break;
            case "Romb":
                area = baseLength * height;
                perimeter = baseLength * 4;
                break;
        }

        area *= 10000.0;
        perimeter *= 100.0;

        var shape = new Shape
        {
            Type = type,
            Area = area,
            Perimeter = perimeter,
            CalculationDate = DateTime.Now
        };

        _dbContext.Shapes.Add(shape);
        _dbContext.SaveChanges();

       
        CalculateShapeProperties(type, area, perimeter);
    }
    private double ReadInput(string inputType)
    {
        double input = 0;
        Console.Write($"Enter {inputType} in cm: ");
        while (!double.TryParse(Console.ReadLine(), out input))
        {
            Console.WriteLine($"Invalid input. Please enter a valid number for {inputType}.");
            Console.Write($"Enter {inputType} in cm: ");
        }
        return input;
    }
    private void CalculateShapeProperties(string shapeType, double area, double perimeter)
    {

        double roundedArea = Math.Round(area, 2);
        double roundedPerimeter = Math.Round(perimeter, 2);

        switch (shapeType)
        {
            case "Rektangel":

                Console.WriteLine($"Rektangel: Area = {area:0.##} cm², Perimeter  = {perimeter:0.##} cm.");
                break;
            case "Parallellogram":
                Console.WriteLine($"Parallellogram: Area = {area:0.##} cm², Perimeter  = {perimeter:0.##} cm.");
                break;
            case "Triangel":
                Console.WriteLine($"Triangel: Area = {area:0.##} cm², Perimeter  = {perimeter:0.##} cm.");
                break;
            case "Romb":
                Console.WriteLine($"Romb: Area = {area:0.##} cm², Perimeter  = {perimeter:0.##} cm.");
                break;

            default:
                Console.WriteLine("Invalid shape type.");
                break;
        }
    }

    public void UpdateShape()
    {
        Console.WriteLine("\nShape list");
        var shapes = _dbContext.Shapes.ToList();
        foreach (var shape in shapes)
        {
            Console.WriteLine($"ID: {shape.ShapeId}, Type: {shape.Type}, Area: {shape.Area} cm²,Perimeter : {shape.Perimeter} cm, Date: {shape.CalculationDate.ToShortDateString()}");
        }

        Console.Write("Enter ID to update");
        if (!int.TryParse(Console.ReadLine(), out int shapeId))
        {
            Console.WriteLine("Invalid input. Please enter a valid ID number");
            return;
        }

        var shapeToUpdate = _dbContext.Shapes.FirstOrDefault(s => s.ShapeId == shapeId);
        if (shapeToUpdate == null)
        {
            Console.WriteLine("Shape not found");
            return;
        }

        Console.WriteLine($"You are updating a {shapeToUpdate.Type}. Please enter new values.");


        UpdateDimensionsAndCalculate(shapeToUpdate);

        _dbContext.SaveChanges();
        Console.WriteLine($"{shapeToUpdate.Type} updated successfully!");
    }

    private void UpdateDimensionsAndCalculate(Shape shape)
    {
        switch (shape.Type)
        {
            case "Rektangel":
                UpdateRectangle(shape);
                break;
            case "Romb":
                UpdateRhombus(shape);
                break;
            case "Parallellogram":
                UpdateParallelogram(shape);
                break;
            case "Triangel":
                UpdateTriangle(shape);
                break;
            default:
                Console.WriteLine("Unsupported shape type.");
                break;
        }

        void UpdateRectangle(Shape shape)
        {
            double baseLength = ReadInput("Enter base length");
            double height = ReadInput("Entwe height");
            shape.Area = baseLength * height;
            shape.Perimeter = 2 * (baseLength + height);
            Console.WriteLine($"Updated area: {shape.Area} cm², perimeter: {shape.Perimeter} cm.");

        }
        void UpdateRhombus(Shape shape)
        {

            double baseLength = ReadInput("Enter base length");
            double height = ReadInput("Enter height");
            shape.Area = (baseLength * height);
            shape.Perimeter = 4 * baseLength;
            Console.WriteLine($"Updated area: {shape.Area} cm², perimeter: {shape.Perimeter} cm.");
        }


        void UpdateParallelogram(Shape shape)
        {
            double baseLength = ReadInput("Enter base length");
            double height = ReadInput("Enter height");
            double sideLength = ReadInput("Enter side length");
            shape.Area = baseLength * height;
            shape.Perimeter = 2 * (baseLength + sideLength);
            Console.WriteLine($"Updated area: {shape.Area} cm², perimeter: {shape.Perimeter} cm.");
        }

        void UpdateTriangle(Shape shape)
        {
            double baseLength = ReadInput("Enter base length");
            double height = ReadInput("Enter height");
            double sideLengthA = ReadInput("length of side A");
            double sideLengthB = ReadInput("length of side B");
            double sideLengthC = ReadInput("length of side C");
            shape.Area = (baseLength * height) / 2;
            shape.Perimeter = sideLengthA + sideLengthB + sideLengthC;
            Console.WriteLine($"Updated area: {shape.Area} cm², perimeter: {shape.Perimeter} cm.");
        }


    }
    void DisplayShapes()

    {

        var shapes = _dbContext.Shapes.ToList();
        foreach (var shape in shapes)
        {
            double roundedArea = Math.Round(shape.Area, 2);
            double roundedPerimeter = Math.Round(shape.Perimeter, 2);
            Console.WriteLine($"ID: {shape.ShapeId}, Type: {shape.Type}, Area: {shape.Area}, Perimeter: {shape.Perimeter}, Date: {shape.CalculationDate}");
        }
    }

    public void DeleteShape()
    {
        Console.WriteLine("Shapes List:");
        var shapes = _dbContext.Shapes.ToList();
        foreach (var shape in shapes)
        {
            Console.WriteLine($"ID: {shape.ShapeId}, Type: {shape.Type}, Area: {shape.Area}, Perimeter: {shape.Perimeter}, Date: {shape.CalculationDate}");
        }

        Console.WriteLine("Enter Shape ID to delete or type 'exit' to return to the shapes menu:");
        string? input = Console.ReadLine();
        if (input != null && input.ToLower() == "exit")
        {
            Console.WriteLine("Returning to shapes menyn...");
            return; 
        }

        if (int.TryParse(input, out int shapeId))
        {
            var shapeToDelete = _dbContext.Shapes.FirstOrDefault(s => s.ShapeId == shapeId);
            if (shapeToDelete != null)
            {
                _dbContext.Shapes.Remove(shapeToDelete);
                _dbContext.SaveChanges();
                Console.WriteLine("Shape deleted successfully.");
            }
            else
            {
                Console.WriteLine("Shape not found.");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid number for the shape ID or type 'exit' to return to shapes menu.");
        }
    }





    void GameMenu()
    {
        bool runGame = true;
        while (runGame)
        {
            Console.WriteLine("\nGame Menu");
            Console.WriteLine("1. Start Game");
            Console.WriteLine("2. Show Game Results");
            Console.WriteLine("3. Back to Main Menu");
            Console.WriteLine("4. Leave Application");
            Console.Write("Enter your choice: ");
            string userInput = Console.ReadLine() ?? string.Empty; 

            switch (userInput)
            {
                case "1":
                    PlayGame();
                    break;
                case "2":
                    DisplayGameResults();
                    break;
                case "3":
                    runGame = false;
                    break;
                case "4":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid input. Please enter a valid option.");
                    break;
            }
        }
    }

    void PlayGame()
    {
        Console.WriteLine("Welcome to the game!!!!");
        Console.Write("\"Enter your choice (Rock, Paper, Scissors): ");

        string playerChoice = Console.ReadLine()?.ToLower() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(playerChoice))
        {
            Console.WriteLine("Invalid input. Player choice cannot be left unanswered.");
            return;
        }


        var validChoices = new string[] { "rock", "paper", "scissors" };
        if (!validChoices.Contains(playerChoice))
        {
            Console.WriteLine("Invalid input. Please enter 'Rock', 'Paper' or 'Scissors'.");
            return;
        }

        var random = new Random();
        var computerChoice = validChoices[random.Next(0, validChoices.Length)];
        Console.WriteLine($"Computers choice: {computerChoice}");
        var outcome = DetermineOutcome(playerChoice, computerChoice);
        Console.WriteLine($"Result: {outcome}");


        SaveGameResult(playerChoice, computerChoice, outcome);
    }

    private void SaveGameResult(string playerChoice, string computerChoice, string outcome)
    {
        var gameResult = new Game
        {
            PlayerChoice = playerChoice,
            ComputerChoice = computerChoice,
            Outcome = outcome,
            GameDate = DateTime.Now
        };

        _dbContext.GameResults.Add(gameResult);
        _dbContext.SaveChanges();

        double averageWinRatio = CalculateAverageWinRatio();
        var gameSummary = new GameSummary
        {
            Result = outcome,
            GameDate = DateTime.Now,
            AverageWinRatio = averageWinRatio
        };

        _dbContext.GameSummaries.Add(gameSummary);
        _dbContext.SaveChanges();
    }

    private double CalculateAverageWinRatio()
    {
        var allOutcomes = _dbContext.GameResults.Select(r => r.Outcome);
        if (!allOutcomes.Any()) return 0;

        var winCount = allOutcomes.Count(o => o == "Win");
        var totalGames = allOutcomes.Count();
        return (double)winCount / totalGames;
    }

    private string DetermineOutcome(string playerChoice, string computerChoice)
    {
        if (playerChoice == computerChoice)
            return "Draw";
        else if ((playerChoice == "rock" && computerChoice == "scissors") ||
                 (playerChoice == "scissors" && computerChoice == "paper") ||
                 (playerChoice == "paper" && computerChoice == "rock"))
            return "Win";
        else
            return "Loss";
    }

    public void DisplayGameResults()
    {
        var results = _dbContext.GameResults.ToList();
        if (!results.Any())
        {
            Console.WriteLine("No game results found.");
            return;
        }

        foreach (var result in results)
        {
            Console.WriteLine($"Players choice: {result.PlayerChoice}, Computers choice: {result.ComputerChoice}, Result: {result.Outcome}, Date: {result.GameDate}");
        }
    }




    void CalculatorMenu()
    {
        bool runCalculator = true;
        while (runCalculator)
        {
            Console.WriteLine("\nCalculator Menu");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Show History");
            Console.WriteLine("3. Update");
            Console.WriteLine("4. Delete");
            Console.WriteLine("5. Back to Main Menu");
            Console.WriteLine("6. Exit application");
            Console.Write("Enter your choice: ");

            string? userInput = Console.ReadLine();


            switch (userInput)
            {
                case "1":
                    PerformCalculation();
                    break;
                case "2":
                    DisplayCalculationHistory();
                    break;
                case "3":
                    UpdateCalculator();
                    break;
                case "4":
                    DeleteCalculator();
                    break;
                case "5":
                    Console.WriteLine("Returning to Main Menu...");
                    runCalculator = false;
                    break;
                case "6":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid input");
                    break;
            }
        }
    }

    public void PerformCalculation()
    {
        double operand1;
        double operand2 = 0;
        string operatorInput;

        Console.Write("Enter the first number: ");
        while (!double.TryParse(Console.ReadLine(), out operand1))
        {
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }

        Console.WriteLine("Operator Menu");
        Console.WriteLine("1. + ");
        Console.WriteLine("2. - ");
        Console.WriteLine("3. * ");
        Console.WriteLine("4. / ");
        Console.WriteLine("5. √ ");
        Console.WriteLine("6. % (Modulus)");
        Console.Write("Enter an operator: ");
        operatorInput = Console.ReadLine() ?? string.Empty;

        if (string.IsNullOrEmpty(operatorInput))
        {
            Console.WriteLine("Invalid input. An operator is required.");
            return;
        }

        if (operatorInput != "5")
        {
            Console.Write("Enter the second number: ");
            while (!double.TryParse(Console.ReadLine(), out operand2))
            {
                Console.WriteLine("Invalid input");
            }
        }

        double result = CalculateResult(operand1, operand2, operatorInput);
        double roundedResult = Math.Round(result, 2, MidpointRounding.AwayFromZero);
        Console.WriteLine($"Result: {roundedResult}");

        string operatiorSymbol = operatorInput switch
        {
            "1" => "+",
            "2" => "-",
            "3" => "*",
            "4" => "/",
            "5" => "√",
            "6" => "%",
            _ => operatorInput
        };



        SaveCalculation(operand1, operand2, operatorInput, roundedResult);
    }

    private double CalculateResult(double operand1, double operand2, string operatorInput)
    {
        switch (operatorInput)
        {
            case "1": 
                return operand1 + operand2;
            case "2": 
                return operand1 - operand2;
            case "3": 
                return operand1 * operand2;
            case "4": 
                if (operand2 == 0)
                {
                    Console.WriteLine("Cannot divide by 0.");
                    return 0;
                }
                return operand1 / operand2;
            case "5": 
                return Math.Sqrt(operand1);
            case "6": 
                return operand1 % operand2;
            default:
                Console.WriteLine("Invalid operator.");
                return 0;
        }
    }

    private void SaveCalculation(double operand1, double operand2, string operatorInput, double result)
    {

        var calculation = new Calculator
        {
            Operand1 = operand1,
            Operand2 = operand2,
            Operator = operatorInput,
            Result = result,
            CalculationDate = DateTime.Now
        };

        _dbContext.CalculatorOperations.Add(calculation);
        _dbContext.SaveChanges();
    }


    void UpdateCalculator()
    {
        Console.WriteLine("\nCalculation List:");
        var calculations = _dbContext.CalculatorOperations.ToList();
        foreach (var calc in calculations)
        {
            Console.WriteLine($"ID: {calc.CalculatorId}, Operand1: {calc.Operand1}, Operand2: {calc.Operand2}, Operator: {calc.Operator}, Result: {calc.Result}, Date: {calc.CalculationDate}");
        }

        Console.Write("Enter calculation ID to update: ");
        if (!int.TryParse(Console.ReadLine(), out int calculationId))
        {
            Console.WriteLine("Invalid input. Please enter a valid ID.");
            return;
        }

        var calculationToUpdate = _dbContext.CalculatorOperations.FirstOrDefault(c => c.CalculatorId == calculationId);
        if (calculationToUpdate == null)
        {
            Console.WriteLine("Calculation not found.");
            return;
        }


        Console.Write("Enter the first number: ");
        calculationToUpdate.Operand1 = ReadValidDouble("First number");

        if (calculationToUpdate.Operator != "√")
        {
            Console.Write("Enter the second number: ");
            calculationToUpdate.Operand2 = ReadValidDouble("Second number");
        }


        calculationToUpdate.Operator = ChooseNewOperator();

        calculationToUpdate.Result = CalculateNewResult(calculationToUpdate.Operand1, calculationToUpdate.Operand2, calculationToUpdate.Operator);

        _dbContext.SaveChanges();
        Console.WriteLine("Calculation updated successfully!");






    }

    private double ReadValidDouble(string operandName)
    {
        Console.Write($"Enter {operandName}: ");
        double value;
        while (!double.TryParse(Console.ReadLine(), out value))
        {
            Console.WriteLine($"Invalid input. Please enter a valid number for {operandName}.");
        }
        return value;
    }

    private string ChooseNewOperator()
    {
        Console.WriteLine("Enter new operator:");
        Console.WriteLine("1. + ");
        Console.WriteLine("2. - ");
        Console.WriteLine("3. * ");
        Console.WriteLine("4. / ");
        Console.WriteLine("5. √ ");
        Console.WriteLine("6. % (modulus)");

        while (true)
        {
            string? input = Console.ReadLine();
            switch (input)
            {
                case "1": return "+";
                case "2": return "-";
                case "3": return "*";
                case "4": return "/";
                case "5": return "√";
                case "6": return "%";
                default:
                    Console.WriteLine("Invalid choice. Please enter a number between 1 & 6.");
                    break;
            }
        }
    }

    private double CalculateNewResult(double operand1, double operand2, string operatorInput)
    {
        switch (operatorInput)
        {
            case "+":
                return operand1 + operand2;
            case "-":
                return operand1 - operand2;
            case "*":
                return operand1 * operand2;
            case "/":

                if (operand2 == 0)
                {
                    Console.WriteLine("Cannot divide by 0.");
                    return 0;
                }
                return operand1 / operand2;
            case "√":

                if (operand1 < 0)
                {
                    Console.WriteLine("Cannot calculate the square root of a negativ number.");
                    return 0;
                }
                return Math.Sqrt(operand1);
            case "%":
                return operand1 % operand2;
            default:
                Console.WriteLine("Unknown operator.");
                return 0;
        }
    }




    void DisplayCalculationHistory()
    {
        var calculations = _dbContext.CalculatorOperations.ToList();


        Console.WriteLine("List of all calculations:");
        foreach (var calculation in calculations)
        {
            Console.WriteLine($"ID: {calculation.CalculatorId }, Operand1: {calculation.Operand1}, Operand2: {calculation.Operand2}, Operator: {calculation.Operator}, Result: {calculation.Result}, Date: {calculation.CalculationDate}");
        }
    }

    public void DeleteCalculator()
    {
        Console.WriteLine("List of calculations:");
        var calculations = _dbContext.CalculatorOperations.ToList();
        foreach (var calculation in calculations)
        {
            Console.WriteLine($"ID: {calculation.CalculatorId}, Operand1: {calculation.Operand1}, Operand2: {calculation.Operand2}, Operator: {calculation.Operator}, Result: {calculation.Result}, Date: {calculation.CalculationDate}");
        }

        Console.WriteLine("Enter calculation ID or type 'exit' to return to Calculator menu");
        string? input = Console.ReadLine();
        if (input != null && input.ToLower() == "exit")
        {
            Console.WriteLine("Returning to calculator menu...");
            return;
        }

        if (int.TryParse(input, out int calculationId))
        {
            var calculationToDelete = _dbContext.CalculatorOperations.FirstOrDefault(c => c.CalculatorId == calculationId);
            if (calculationToDelete != null)
            {
                _dbContext.CalculatorOperations.Remove(calculationToDelete);
                _dbContext.SaveChanges();
                Console.WriteLine("Calculation successfully deleted!");
            }
            else
            {
                Console.WriteLine("Calculation was not found.");
            }
        }
        else
        {
            Console.WriteLine("Please enter a valid calculation ID or type 'exit' to go return to Calculator menu");
        }
    }


}

