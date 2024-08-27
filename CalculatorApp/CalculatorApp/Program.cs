using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Spectre.Console;
using CalculatorApp.Services;
using CalculatorApp.Services.DelimiterFormatters;
using CalculatorApp.Services.Enums;

namespace CalculatorApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Display introduction text
            AnsiConsole.Write(new Markup("[bold green]Welcome to the Calculator Application![/]"));
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Markup("[bold green]This is a challenge task for All Systems Go (https://allsystemsgo.net/), developed by Pavlo Stoyanovskyy for the .NET Software Developer position.[/]"));
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule().RuleStyle("green"));
            AnsiConsole.WriteLine();

            // Setup Configuration
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddCommandLine(args) // Support command-line arguments
                .Build();

            // Bind settings to the CalculationSettings class
            var calculationSettings = new CalculationSettings();
            configuration.GetSection("CalculationSettings").Bind(calculationSettings);

            // Manually parse the Operation enum
            if (Enum.TryParse(configuration["CalculationSettings:Operation"], out Operation operation))
            {
                calculationSettings.Operation = operation;
            }
            else
            {
                throw new InvalidOperationException($"Invalid operation value: {configuration["CalculationSettings:Operation"]}");
            }

            // Setup Dependency Injection
            var serviceProvider = new ServiceCollection()
                .AddSingleton(calculationSettings)
                .AddSingleton<IDelimiterFormatter, MultipleDelimitersFormatter>()
                .AddSingleton<IDelimiterFormatter, AnyLengthDelimiterFormatter>()
                .AddSingleton<IDelimiterFormatter, SingleCharacterDelimiterFormatter>()
                .AddSingleton<IInputParser, InputParser>(provider => {
                    var alternativeDelimiter = 
                        string.IsNullOrWhiteSpace(calculationSettings.AlternativeDelimiter) 
                        ? calculationSettings.AlternativeDelimiter 
                        : null;
                    var formatters =
                        provider.GetServices<IDelimiterFormatter>();
                    return new InputParser(alternativeDelimiter, formatters);
                })
                .AddSingleton<IInputValidator, InputValidator>(provider => {
                    return new InputValidator(calculationSettings.NegativeNumbersNotAllowed);
                })
                .AddSingleton<IInputSelector, InputSelector>(privider => {
                    return new InputSelector(calculationSettings.ApplyMaxValueFilter);
                })
                .AddSingleton<IOperationService, OperationService>()
                .AddSingleton<IFormulaBuilder, FormulaBuilder>()
                .AddSingleton<ICalculationProcessor, CalculationProcessor>(provider => {
                    var parser = provider.GetRequiredService<IInputParser>();
                    var validator = provider.GetRequiredService<IInputValidator>();
                    var selector = provider.GetRequiredService<IInputSelector>();
                    var operationService = provider.GetRequiredService<IOperationService>();
                    var formulaBuilder = provider.GetRequiredService<IFormulaBuilder>();
                    var calculationSettings = provider.GetRequiredService<CalculationSettings>();

                    return new CalculationProcessor(
                        parser,
                        validator,
                        selector,
                        operationService,
                        formulaBuilder,
                        calculationSettings.Operation
                    );
                })
                .BuildServiceProvider();

            var calculationProcessor = serviceProvider.GetService<ICalculationProcessor>();

            if (calculationProcessor == null)
            {
                throw new ArgumentNullException(nameof(calculationProcessor), "Calculation Processor cannot be null.");
            }

            // Loop until Ctrl+C is used
            int calculationNumber = 0;
            while (true)
            {
                calculationNumber++;

                AnsiConsole.Write(new Rule($"Calculation #{calculationNumber}") { Justification = Justify.Center });
                AnsiConsole.WriteLine();

                try
                {
                    // Input a single formatted string
                    var inputString =
                        AnsiConsole.Ask<string>("Enter a formatted string (or press Ctrl+C to exit):").Trim();

                    var result = calculationProcessor.Calculate(inputString);

                    AnsiConsole.WriteLine($"The result is: {result.Result}, The formula is: {result.Formula}");
                }
                catch (Exception ex)
                {
                    AnsiConsole.WriteException(ex);
                }
            }
        }
    }
}