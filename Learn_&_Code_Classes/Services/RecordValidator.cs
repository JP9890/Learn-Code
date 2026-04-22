using System.Collections.Generic;
using CleanCodeAssignments.Comprehensive.Interfaces;
using CleanCodeAssignments.Comprehensive.Models;

namespace CleanCodeAssignments.Comprehensive.Services;

public class RecordValidator : IDataValidator
{
    private readonly ILoggerService _logger;

    public RecordValidator(ILoggerService logger)
    {
        _logger = logger;
    }

    public IEnumerable<DataRecord> Validate(IEnumerable<DataRecord> records, ProcessingResult result)
    {
        _logger.LogInfo("Validating data...");
        var validRecords = new List<DataRecord>();

        foreach (var record in records)
        {
            bool isValid = true;

            if (string.IsNullOrEmpty(record.Id))
            {
                isValid = false;
                result.ErrorMessages.Add("Record missing ID");
            }

            if (string.IsNullOrEmpty(record.Name))
            {
                isValid = false;
                result.ErrorMessages.Add($"Record {record.Id} missing name");
            }

            if (isValid)
            {
                validRecords.Add(record);
            }
            else
            {
                result.ErrorCount++;
            }
        }

        _logger.LogInfo($"Validation complete. {validRecords.Count} valid records");
        return validRecords;
    }
}
