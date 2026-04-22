using System.Collections.Generic;

namespace CleanCodeAssignments.Comprehensive.Models;

public class ProcessingResult
{
    public int RecordsProcessed { get; set; }
    public int ErrorCount { get; set; }
    public List<string> ErrorMessages { get; set; } = new List<string>();
    public double TotalValue { get; set; }
    public double AverageValue { get; set; }
    public List<DataRecord> FinalRecords { get; set; } = new List<DataRecord>();
}
