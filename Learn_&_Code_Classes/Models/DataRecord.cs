using System;

namespace CleanCodeAssignments.Comprehensive.Models;

public class DataRecord
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public double Value { get; set; }
    public DateTime? Date { get; set; }
    public double DoubledValue { get; set; }
    public double SquaredValue { get; set; }
}
