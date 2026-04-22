using System;
using System.Collections.Generic;
using CleanCodeAssignments.Comprehensive.Constants;
using CleanCodeAssignments.Comprehensive.Interfaces;
using CleanCodeAssignments.Comprehensive.Services;
using CleanCodeAssignments.Comprehensive.Services.Exporters;
using CleanCodeAssignments.Comprehensive.Utilities;

namespace CleanCodeAssignments.Comprehensive;

public class Program
{
    public static void Main(string[] args)
    {
        SampleDataGenerator.GenerateSampleData(AppConstant.DefaultInputFilePath, 50);

        ILoggerService logger = new FileLoggerService();
        IDataReader reader = new CsvDataReader(logger);
        IDataValidator validator = new RecordValidator(logger);
        IDataTransformer transformer = new RecordTransformer(logger);
        
        var exporters = new List<IExportStrategy>
        {
            new JsonExportStrategy(logger),
            new XmlExportStrategy(logger),
            new CsvExportStrategy(logger)
        };

        var processor = new DataProcessorService(logger, reader, validator, transformer, exporters);

        bool validate = true;
        bool transform = true;
        string dateFormat = AppConstant.AlternativeDateFormat;

        var result = processor.ProcessData(
            AppConstant.DefaultInputFilePath,
            AppConstant.DefaultOutputFilePath,
            validate,
            transform,
            dateFormat
        );

        DisplayStatistics(result);

        processor.ExportByFormat(result.FinalRecords, "output.json", AppConstant.FormatJson);
        processor.ExportByFormat(result.FinalRecords, "output.xml", AppConstant.FormatXml);

        try
        {
            processor.ExportByFormat(result.FinalRecords, "output_test.json", AppConstant.FormatJson);
            processor.ExportByFormat(result.FinalRecords, "output_test.xml", AppConstant.FormatXml);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Export error: {ex.Message}");
        }

        var filtered = processor.FilterByValue(result.FinalRecords, 100);
        Console.WriteLine($"\nFiltered records: {filtered.Count}");

        Console.WriteLine($"\nRecords processed: {result.RecordsProcessed}");
        Console.WriteLine($"Errors: {result.ErrorCount}");
        
        result.ErrorMessages.Add("Manually added error");
    }

    private static void DisplayStatistics(Models.ProcessingResult result)
    {
        Console.WriteLine("\n=== Processing Statistics ===");
        Console.WriteLine($"Total Records Processed: {result.RecordsProcessed}");
        Console.WriteLine($"Total Error Count: {result.ErrorCount}");
        Console.WriteLine($"Total Value: {(int)result.TotalValue}");
        Console.WriteLine($"Average Value: {(int)result.AverageValue}");
        
        if (result.ErrorMessages.Count > 0)
        {
            Console.WriteLine("\n=== Errors ===");
            foreach (var error in result.ErrorMessages)
            {
                Console.WriteLine($"- {error}");
            }
        }
    }
}
