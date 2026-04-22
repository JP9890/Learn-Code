using System.Collections.Generic;
using CleanCodeAssignments.Comprehensive.Interfaces;
using CleanCodeAssignments.Comprehensive.Models;

namespace CleanCodeAssignments.Comprehensive.Services;

public class RecordTransformer : IDataTransformer
{
    private readonly ILoggerService _logger;

    public RecordTransformer(ILoggerService logger)
    {
        _logger = logger;
    }

    public IEnumerable<DataRecord> Transform(IEnumerable<DataRecord> records, string dateFormat)
    {
        _logger.LogInfo("Transforming data...");

        foreach (var record in records)
        {
            if (!string.IsNullOrEmpty(record.Name))
            {
                record.Name = record.Name.ToUpper();
            }

            record.DoubledValue = record.Value * 2;
            record.SquaredValue = record.Value * record.Value;
        }

        _logger.LogInfo("Transformation complete");
        return records;
    }
}
