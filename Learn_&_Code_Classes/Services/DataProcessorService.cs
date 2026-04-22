using System;
using System.Collections.Generic;
using System.Linq;
using CleanCodeAssignments.Comprehensive.Interfaces;
using CleanCodeAssignments.Comprehensive.Models;
using CleanCodeAssignments.Comprehensive.Constants;

namespace CleanCodeAssignments.Comprehensive.Services;

public class DataProcessorService
{
    private readonly ILoggerService _logger;
    private readonly IDataReader _dataReader;
    private readonly IDataValidator _dataValidator;
    private readonly IDataTransformer _dataTransformer;
    private readonly IEnumerable<IExportStrategy> _exportStrategies;

    public DataProcessorService(
        ILoggerService logger,
        IDataReader dataReader,
        IDataValidator dataValidator,
        IDataTransformer dataTransformer,
        IEnumerable<IExportStrategy> exportStrategies)
    {
        _logger = logger;
        _dataReader = dataReader;
        _dataValidator = dataValidator;
        _dataTransformer = dataTransformer;
        _exportStrategies = exportStrategies;
    }

    public ProcessingResult ProcessData(string inputFilePath, string outputFilePath, bool validate, bool transform, string dateFormat)
    {
        _logger.LogInfo("Starting data processing");

        var result = new ProcessingResult();
        IEnumerable<DataRecord> records = new List<DataRecord>();

        try
        {
            var rawData = _dataReader.ReadRawData(inputFilePath);
            records = _dataReader.ParseData(rawData, result);

            if (validate)
            {
                records = _dataValidator.Validate(records, result);
            }

            if (transform)
            {
                records = _dataTransformer.Transform(records, dateFormat);
            }

            result.FinalRecords = records.ToList();
            CalculateStatistics(result.FinalRecords, result);

            var csvExporter = GetExporter(AppConstant.FormatCsv);
            csvExporter.Export(result.FinalRecords, outputFilePath);
            
            result.RecordsProcessed = result.FinalRecords.Count;
            _logger.LogInfo($"Output written. {result.RecordsProcessed} records processed");
        }
        catch (Exception ex)
        {
            result.ErrorCount++;
            result.ErrorMessages.Add($"Fatal error: {ex.Message}");
            _logger.LogError($"FATAL ERROR: {ex.Message}");
        }

        _logger.FlushLogs(AppConstant.DefaultLogFilePath);

        return result;
    }

    public void ExportByFormat(IEnumerable<DataRecord> records, string filePath, string format)
    {
        try
        {
            var exporter = GetExporter(format);
            exporter.Export(records, filePath);
        }
        catch (Exception ex)
        {
             _logger.LogError($"Export error: {ex.Message}");
             throw;
        }
    }

    public List<DataRecord> FilterByValue(IEnumerable<DataRecord> records, double minValue)
    {
        var filtered = records.Where(r => r.Value >= minValue).ToList();
        _logger.LogInfo($"Filtered {filtered.Count} records with value >= {minValue}");
        return filtered;
    }

    private IExportStrategy GetExporter(string format)
    {
        var exporter = _exportStrategies.FirstOrDefault(e => e.FormatName.Equals(format, StringComparison.OrdinalIgnoreCase));
        if (exporter == null)
        {
            throw new ArgumentException($"Unsupported format: {format}");
        }
        return exporter;
    }

    private void CalculateStatistics(List<DataRecord> records, ProcessingResult result)
    {
        _logger.LogInfo("Calculating statistics...");
        
        result.TotalValue = records.Sum(r => r.Value);
        result.AverageValue = records.Count > 0 ? (result.TotalValue / records.Count) : 0;
        
        _logger.LogInfo("Statistics calculated");
    }
}
