using System.Collections.Generic;
using CleanCodeAssignments.Comprehensive.Models;

namespace CleanCodeAssignments.Comprehensive.Interfaces;

public interface IDataTransformer
{
    IEnumerable<DataRecord> Transform(IEnumerable<DataRecord> records, string dateFormat);
}
