using project.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using Azure;
using System.Reflection.Metadata;



namespace project
{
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
                Console.WriteLine("1. Lägg till");
                Console.WriteLine("2. Visa form lista");
                Console.WriteLine("3. Uppdatera form");
                Console.WriteLine("4. Radera form");
                Console.WriteLine("5. Tillbaka till Main Menu");
                Console.WriteLine("6. Lämna applikation");
                Console.Write("Ange ditt val");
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
            Console.WriteLine("Välj en form att lägga till:");
            Console.WriteLine("1. Rektangel");
            Console.WriteLine("2. Parallellogram");
            Console.WriteLine("3. Triangel");
            Console.WriteLine("4. Romb");

            Console.Write("Ange numret som motsvarar formen du vill lägga till: ");
            if (!int.TryParse(Console.ReadLine(), out int shapeChoice) || shapeChoice < 1 || shapeChoice > 4)
            {
                Console.WriteLine("Ogiltig inmatning. Ange ett giltigt nummer mellan 1 och 4.");
                return;
            }

            string type = "";
            double baseLength = 0, height = 0, sideLengthA = 0, sideLengthB = 0, sideLengthC = 0;
            switch (shapeChoice)
            {
                case 1: // Rektangel

                    type = "Rektangel";
                    baseLength = ReadInput("Ange baslängden");
                    height = ReadInput("Ange höjden");
                    break;
                case 2: // Parallellogram
                    type = "Parallellogram";
                    baseLength = ReadInput("Ange baslängden");
                    height = ReadInput("Ange höjden");
                    sideLengthB = ReadInput("Ange sidlängden");
                    break;
                case 3: // Triangel
                    type = "Triangel";
                    height = ReadInput("Ange höjden");
                    baseLength = ReadInput("Ange baslängden");
                    sideLengthA = ReadInput("Ange längden på den första sidan");
                    sideLengthB = ReadInput("Ange längden på den andra sidan");
                    sideLengthC = ReadInput("Ange längden på den tredje sidan");
                    break;
                case 4: // Romb
                    type = "Romb";
                    height = ReadInput("Ange höjden");
                    baseLength = ReadInput("Ange baslängden");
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

            // Skapa och spara formen i databasen
            var shape = new Shape
            {
                Type = type,
                Area = area,
                Perimeter = perimeter,
                CalculationDate = DateTime.Now
            };

            _dbContext.Shapes.Add(shape);
            _dbContext.SaveChanges();

            // Visa beräknade egenskaper
            CalculateShapeProperties(type, area, perimeter);
        }
        private double ReadInput(string inputType)
        {
            double input = 0;
            Console.Write($"Ange {inputType} i cm: ");
            while (!double.TryParse(Console.ReadLine(), out input))
            {
                Console.WriteLine($"Ogiltig inmatning. Ange ett giltigt tal för {inputType}.");
                Console.Write($"Ange {inputType} i cm: ");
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

                    Console.WriteLine($"För Rektangel: Area = {area:0.##} cm², Omkrets = {perimeter:0.##} cm.");
                    break;
                case "Parallellogram":
                    Console.WriteLine($"För Parallellogram: Area = {area:0.##} cm², Omkrets = {perimeter:0.##} cm.");
                    break;
                case "Triangel":
                    Console.WriteLine($"För Triangel: Area = {area:0.##} cm², Omkrets = {perimeter:0.##} cm.");
                    break;
                case "Romb":
                    Console.WriteLine($"För Romb: Area = {area:0.##} cm², Omkrets = {perimeter:0.##} cm.");
                    break;

                default:
                    Console.WriteLine("Ogiltigt val av form.");
                    break;
            }
        }

        public void UpdateShape()
        {
            Console.WriteLine("\nForm lista");
            var shapes = _dbContext.Shapes.ToList();
            foreach (var shape in shapes)
            {
                Console.WriteLine($"ID: {shape.ShapeId}, Typ: {shape.Type}, Area: {shape.Area} cm²,omkrets : {shape.Perimeter} cm, Date: {shape.CalculationDate.ToShortDateString()}");
            }

            Console.Write("Ange ID för att uppdatera");
            if (!int.TryParse(Console.ReadLine(), out int shapeId))
            {
                Console.WriteLine("Ogiltig inmatning. Vänligen ange ett giligt ID nummer");
                return;
            }

            var shapeToUpdate = _dbContext.Shapes.FirstOrDefault(s => s.ShapeId == shapeId);
            if (shapeToUpdate == null)
            {
                Console.WriteLine("Formen hittades inte");
                return;
            }

            Console.WriteLine($"Du uppdaterar en {shapeToUpdate.Type}. vänligen ange nya värden");

            // Antag att vi har funktioner för att läsa in nya dimensioner och beräkna area och omkrets
            UpdateDimensionsAndCalculate(shapeToUpdate);

            _dbContext.SaveChanges();
            Console.WriteLine($"{shapeToUpdate.Type} uppdaterades!");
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
                double baseLength = ReadInput("Ange basenlängden");
                double height = ReadInput("Ange höjden");
                shape.Area = baseLength * height;
                shape.Perimeter = 2 * (baseLength + height);
                Console.WriteLine($"Uppdaterad area: {shape.Area} cm², omkrets: {shape.Perimeter} cm.");

            }
            void UpdateRhombus(Shape shape)
            {

                double baseLength = ReadInput("Ange basenlängden");
                double height = ReadInput("Ange höjden");
                shape.Area = (baseLength * height);
                shape.Perimeter = 4 * baseLength;
                Console.WriteLine($"Uppdaterad area: {shape.Area} cm², omkrets: {shape.Perimeter} cm.");
            }


            void UpdateParallelogram(Shape shape)
            {
                double baseLength = ReadInput("Ange baslängden");
                double height = ReadInput("Ange höjden");
                double sideLength = ReadInput("Ange sidolängden");
                shape.Area = baseLength * height;
                shape.Perimeter = 2 * (baseLength + sideLength);
                Console.WriteLine($"Uppdaterad area: {shape.Area} cm², omkrets: {shape.Perimeter} cm.");
            }

            void UpdateTriangle(Shape shape)
            {
                double baseLength = ReadInput("Ange baslängden");
                double height = ReadInput("Ange höjden");
                double sideLengthA = ReadInput("Ange längden på sida A");
                double sideLengthB = ReadInput("Ange längden på sida B");
                double sideLengthC = ReadInput("Ange längden på sida C");
                shape.Area = (baseLength * height) / 2;
                shape.Perimeter = sideLengthA + sideLengthB + sideLengthC;
                Console.WriteLine($"Uppdaterad area: {shape.Area} cm², omkrets: {shape.Perimeter} cm.");
            }


        }
        void DisplayShapes()

        {

            var shapes = _dbContext.Shapes.ToList();
            foreach (var shape in shapes)
            {
                double roundedArea = Math.Round(shape.Area, 2);
                double roundedPerimeter = Math.Round(shape.Perimeter, 2);
                Console.WriteLine($"ID: {shape.ShapeId}, Typ: {shape.Type}, Area: {shape.Area}, Omkrets: {shape.Perimeter}, Datum: {shape.CalculationDate}");
            }
        }

        public void DeleteShape()
        {
            Console.WriteLine("Shapes List:");
            var shapes = _dbContext.Shapes.ToList();
            foreach (var shape in shapes)
            {
                Console.WriteLine($"ID: {shape.ShapeId}, Typ: {shape.Type}, Area: {shape.Area}, Omkrets: {shape.Perimeter}, Datum: {shape.CalculationDate}");
            }

            Console.WriteLine("Ange Shape ID som du vill radera eller skriv 'exit' för att återvända till shapes menyn:");
            string? input = Console.ReadLine();
            if (input != null && input.ToLower() == "exit")
            {
                Console.WriteLine("Återvänder till shapes menyn...");
                return; // Återvänd direkt till huvudmenyn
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
                Console.WriteLine("1. Starta Spelet");
                Console.WriteLine("2. Visa Spelresultat");
                Console.WriteLine("3. Tillbaka till Main Menu");
                Console.WriteLine("4. Lämna Applikation");
                Console.Write("Ange ditt val: ");
                string userInput = Console.ReadLine() ?? string.Empty; // Använder ?? operatören för att hantera null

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
            Console.WriteLine("Välkommen till spelet!!!");
            Console.Write("Ange ditt val: (Sten, Sax, Påse): ");

            string playerChoice = Console.ReadLine()?.ToLower() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(playerChoice))
            {
                Console.WriteLine("Ogiltig inmatning. Spelaren val kan inte lämnas obesvarad.");
                return;
            }


            var validChoices = new string[] { "sten", "sax", "påse" };
            if (!validChoices.Contains(playerChoice))
            {
                Console.WriteLine("Ogiltig inmatning. Vänligen ange 'Sten', 'Sax' eller 'Påse'.");
                return;
            }

            var random = new Random();
            var computerChoice = validChoices[random.Next(0, validChoices.Length)];
            Console.WriteLine($"Datorns val: {computerChoice}");
            var outcome = DetermineOutcome(playerChoice, computerChoice);
            Console.WriteLine($"Resultat: {outcome}");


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

            var winCount = allOutcomes.Count(o => o == "Vinst");
            var totalGames = allOutcomes.Count();
            return (double)winCount / totalGames;
        }

        private string DetermineOutcome(string playerChoice, string computerChoice)
        {
            if (playerChoice == computerChoice)
                return "Oavgjort";
            else if ((playerChoice == "sten" && computerChoice == "sax") ||
                     (playerChoice == "sax" && computerChoice == "påse") ||
                     (playerChoice == "påse" && computerChoice == "sten"))
                return "Vinst";
            else
                return "Förlust";
        }

        public void DisplayGameResults()
        {
            var results = _dbContext.GameResults.ToList();
            if (!results.Any())
            {
                Console.WriteLine("Inga spelresultat hittades.");
                return;
            }

            foreach (var result in results)
            {
                Console.WriteLine($"Spelarens val: {result.PlayerChoice}, Datorns val: {result.ComputerChoice}, Resultat: {result.Outcome}, Datum: {result.GameDate}");
            }
        }


























        void CalculatorMenu()
        {
            bool runCalculator = true;
            while (runCalculator)
            {
                Console.WriteLine("\nCalculator Menu");
                Console.WriteLine("1. Lägg till");
                Console.WriteLine("2. Visa Historik");
                Console.WriteLine("3. Uppdatera");
                Console.WriteLine("4. Radera");
                Console.WriteLine("5. Tillbaka till Main Menu");
                Console.WriteLine("6. Lämna applikationen");
                Console.Write("Ange ditt val: ");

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
                        Console.WriteLine("Tillbaka till huvudmenyn...");
                        runCalculator = false;
                        break;
                    case "6":
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Ogiltig inmatning");
                        break;
                }
            }
        }

        public void PerformCalculation()
        {
            double operand1;
            double operand2 = 0;
            string operatorInput;

            Console.Write("Ange första talet: ");
            while (!double.TryParse(Console.ReadLine(), out operand1))
            {
                Console.WriteLine("Ogiltig inmatning. Vänligen ange ett giltigt tal.");
            }

            Console.WriteLine("Operator Meny");
            Console.WriteLine("1. + ");
            Console.WriteLine("2. - ");
            Console.WriteLine("3. * ");
            Console.WriteLine("4. / ");
            Console.WriteLine("5. √ ");
            Console.WriteLine("6. % (Modulus)");
            Console.Write("Ange en operator: ");
            operatorInput = Console.ReadLine() ?? string.Empty;

            if (operatorInput == null)
            {
                Console.WriteLine("Ogiltig inmatning operator behövs.");
                return;
            }

            if (operatorInput != "5")
            {
                Console.Write("Ange andra operandan: ");
                while (!double.TryParse(Console.ReadLine(), out operand2))
                {
                    Console.WriteLine("Ogiltig inmatning");
                }
            }

            double result = CalculateResult(operand1, operand2, operatorInput);

            double roundedResult = Math.Round(result, 2, MidpointRounding.AwayFromZero);

            Console.WriteLine($"Resultat: {roundedResult}");



            SaveCalculation(operand1, operand2, operatorInput, roundedResult);
        }

        private double CalculateResult(double operand1, double operand2, string operatorInput)
        {
            switch (operatorInput)
            {
                case "1": // Addition
                    return operand1 + operand2;
                case "2": // Subtraktion
                    return operand1 - operand2;
                case "3": // Multiplikation
                    return operand1 * operand2;
                case "4": // Division
                    if (operand2 == 0)
                    {
                        Console.WriteLine("Går ej att dividera med 0.");
                        return 0;
                    }
                    return operand1 / operand2;
                case "5": // Rotenur
                    return Math.Sqrt(operand1);
                case "6": // Modulus
                    return operand1 % operand2;
                default:
                    Console.WriteLine("Ogiltig operator.");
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
            Console.WriteLine("\nBeräknings Lista:");
            var calculations = _dbContext.CalculatorOperations.ToList();
            foreach (var calc in calculations)
            {
                Console.WriteLine($"ID: {calc.CalculatorId}, Operand1: {calc.Operand1}, Operand2: {calc.Operand2}, Operator: {calc.Operator}, Resultat: {calc.Result}, Datum: {calc.CalculationDate}");
            }

            Console.Write("Ange beräknings ID att uppdatera: ");
            if (!int.TryParse(Console.ReadLine(), out int calculationId))
            {
                Console.WriteLine("Ogiltig inmatning. Vänligen ange giltigt ID.");
                return;
            }

            var calculationToUpdate = _dbContext.CalculatorOperations.FirstOrDefault(c => c.CalculatorId == calculationId);
            if (calculationToUpdate == null)
            {
                Console.WriteLine("Beräkningen hittades inte.");
                return;
            }


            Console.Write("Ange första talet: ");
            calculationToUpdate.Operand1 = ReadValidDouble("Första talet");

            if (calculationToUpdate.Operator != "√")
            {
                Console.Write("Ange andra talet: ");
                calculationToUpdate.Operand2 = ReadValidDouble("Andra talet");
            }


            calculationToUpdate.Operator = ChooseNewOperator();

            calculationToUpdate.Result = CalculateNewResult(calculationToUpdate.Operand1, calculationToUpdate.Operand2, calculationToUpdate.Operator);

            _dbContext.SaveChanges();
            Console.WriteLine("Beräkningen uppdaterades!");






        }

        private double ReadValidDouble(string operandName)
        {
            Console.Write($"Ange {operandName}: ");
            double value;
            while (!double.TryParse(Console.ReadLine(), out value))
            {
                Console.WriteLine($"Ogiltig inmatning. Vänligen ange en giltig siffea för {operandName}.");
            }
            return value;
        }

        private string ChooseNewOperator()
        {
            Console.WriteLine("Ange ny operator:");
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
                        Console.WriteLine("Ogiltigt val. Vänligen ange en siffra mellan 1 & 6.");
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
                        Console.WriteLine("Kan ej divideras med 0.");
                        return 0;
                    }
                    return operand1 / operand2;
                case "√":

                    if (operand1 < 0)
                    {
                        Console.WriteLine("Kan ej beräkna roten ur ett negativt tal/siffra.");
                        return 0;
                    }
                    return Math.Sqrt(operand1);
                case "%":
                    return operand1 % operand2;
                default:
                    Console.WriteLine("Okänd operator.");
                    return 0;
            }
        }















        void DisplayCalculationHistory()
        {
            var calculations = _dbContext.CalculatorOperations.ToList();


            Console.WriteLine("Lista över alla beräkningar:");
            foreach (var calculation in calculations)
            {
                Console.WriteLine($"ID: {calculation.CalculatorId }, Operand1: {calculation.Operand1}, Operand2: {calculation.Operand2}, Operator: {calculation.Operator}, Resultat: {calculation.Result}, Datum: {calculation.CalculationDate}");
            }
        }

        public void DeleteCalculator()
        {
            Console.WriteLine("Lista över beräkningar:");
            var calculations = _dbContext.CalculatorOperations.ToList(); // Korrekt variabelnamn här
            foreach (var calculation in calculations)
            {
                Console.WriteLine($"ID: {calculation.CalculatorId}, Operand1: {calculation.Operand1}, Operand2: {calculation.Operand2}, Operator: {calculation.Operator}, Resultat: {calculation.Result}, Datum: {calculation.CalculationDate}");
            }

            Console.WriteLine("Ange beräknings ID eller skriv exit för att gå tillbaka till Calculator menyn");
            string? input = Console.ReadLine();
            if (input != null && input.ToLower() == "exit")
            {
                Console.WriteLine("Återvänder till calculator menu...");
                return;
            }

            if (int.TryParse(input, out int calculationId))
            {
                var calculationToDelete = _dbContext.CalculatorOperations.FirstOrDefault(c => c.CalculatorId == calculationId);
                if (calculationToDelete != null)
                {
                    _dbContext.CalculatorOperations.Remove(calculationToDelete);
                    _dbContext.SaveChanges();
                    Console.WriteLine("Beräkningen raderades!");
                }
                else
                {
                    Console.WriteLine("Beräkningen hittades ej.");
                }
            }
            else
            {
                Console.WriteLine("Ange beräknings giltigt ID eller skriv exit för att gå tillbaka till Calculator menyn");
            }
        }







    }















}







































































