using System.Collections.Generic;
using FivePD.Server.Interfaces.VariableData;
using FivePD.Server.Models.VariableData;
using FivePD.Server.Models.VariableData.Sets;

namespace FivePD.Server.Services.VariableData;

/// <inheritdoc />
public class IncidentReportService : VariableDataBaseService<IncidentReportSet>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IncidentReportService"/> class.
    /// </summary>
    /// <param name="variableDataService">The <see cref="IVariableDataService"/> to use.</param>
    public IncidentReportService(IVariableDataService variableDataService)
        : base(variableDataService)
    {
    }

    /// <inheritdoc />
    protected override List<VariableDataAttribute> RegisterSetAttributes()
    {
        return new List<VariableDataAttribute>
        {
            new CoreAttributes.UserId(new CoreAttributes.Options { Hidden = true }),
            new CoreAttributes.SubmitDate(new CoreAttributes.Options { Hidden = true }),
            new CoreAttributes.IncidentHistoryId(new CoreAttributes.Options { Required = true }),
            new()
            {
                Name = "IncidentDate",
                Label = "Date of incident",
                DataType = VariableDataType.Date,
                Required = true,
                ShowInGrid = true,
            },
            new()
            {
                Name = "IncidentTime",
                Label = "Time of incident",
                DataType = VariableDataType.ShortString,
                Required = false,
                ShowInGrid = true,
            },
            new()
            {
                Name = "IncidentType",
                Label = "Incident type",
                DataType = VariableDataType.ShortString,
                Required = true,
                ShowInGrid = true,
            },
            new()
            {
                Name = "VehiclePlate",
                Label = "Vehicle license plate",
                DataType = VariableDataType.ShortString,
                Required = false,
                ShowInGrid = true,
            },
            new()
            {
                Name = "VehicleDescription",
                Label = "Vehicle description",
                DataType = VariableDataType.ShortString,
                Required = false,
                ShowInGrid = true,
            },
            new()
            {
                Name = "Location",
                Label = "Incident location",
                DataType = VariableDataType.LongString,
                Required = true,
            },
            new()
            {
                Name = "Disposition",
                Label = "Incident disposition",
                DataType = VariableDataType.ShortString,
                Required = false,
                ShowInGrid = true,
            },
            new()
            {
                Name = "Description",
                Label = "Incident narrative / actions taken",
                DataType = VariableDataType.LongString,
                Required = true,
            },
            new()
            {
                Name = "EvidenceSummary",
                Label = "Evidence / property",
                DataType = VariableDataType.LongString,
                Required = false,
            },
            new()
            {
                Name = "WitnessSummary",
                Label = "Witnesses / involved parties",
                DataType = VariableDataType.LongString,
                Required = false,
            },
        };
    }
}
