using System.Collections.Generic;
using CleanCodeAssignments.Comprehensive.Models;

namespace CleanCodeAssignments.Comprehensive.Interfaces;

public interface IDataValidator
{
    IEnumerable<DataRecord> Validate(IEnumerable<DataRecord> records, ProcessingResult result);
}
