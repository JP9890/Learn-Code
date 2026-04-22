using System;
using System.Collections.Generic;
using System.IO;
using CleanCodeAssignments.Comprehensive.Interfaces;
using CleanCodeAssignments.Comprehensive.Models;

namespace CleanCodeAssignments.Comprehensive.Services;

public class CsvDataReader : IDataReader
{
    private readonly ILoggerService _logger;

    public CsvDataReader(ILoggerService logger)
    {
        _logger = logger;
    }

    public IEnumerable<string> ReadRawData(string filePath)
    {
        _logger.LogInfo($"Reading input file: {filePath}");
        
        if (!File.Exists(filePath))
        {
            File.Create(filePath).Close();
        }
        
        return File.ReadAllLines(filePath);
    }

    public IEnumerable<DataRecord> ParseData(IEnumerable<string> rawData, ProcessingResult result)
    {
        _logger.LogInfo("Parsing data...");
        var parsedRecords = new List<DataRecord>();
        
        foreach (var line in rawData)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(',');
            if (parts.Length >= 3)
            {
                var record = new DataRecord
                {
                    Id = parts[0].Trim(),
                    Name = parts[1].Trim()
                };

                if (double.TryParse(parts[2].Trim(), out var value))
                {
                    record.Value = value;
                }

                if (parts.Length >= 4 && DateTime.TryParse(parts[3].Trim(), out var date))
                {
                    record.Date = date;
                }
                
                parsedRecords.Add(record);
            }
            else
            {
                result.ErrorCount++;
                result.ErrorMessages.Add($"Invalid line format: {line}");
                _logger.LogError($"Invalid line format: {line}");
            }
        }
        
        _logger.LogInfo($"Parsed {parsedRecords.Count} records");
        return parsedRecords;
    }
}
