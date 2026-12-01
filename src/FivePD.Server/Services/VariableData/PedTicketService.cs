using System.Collections.Generic;
using System.Linq;
using FivePD.Server.Interfaces;
using FivePD.Server.Interfaces.VariableData;
using FivePD.Server.Models.VariableData;
using FivePD.Server.Models.VariableData.Sets;

namespace FivePD.Server.Services.VariableData;

/// <inheritdoc />
public class PedTicketService : VariableDataBaseService<PedTicketSet>
{
    private readonly IConfigService _configService;

    /// <summary>
    /// Initializes a new instance of the <see cref="PedTicketService"/> class.
    /// </summary>
    /// <param name="variableDataService">The <see cref="IVariableDataService"/> to use.</param>
    /// <param name="configService">The server configuration service.</param>
    public PedTicketService(IVariableDataService variableDataService, IConfigService configService)
        : base(variableDataService)
    {
        this._configService = configService;
    }

    /// <inheritdoc />
    protected override List<VariableDataAttribute> RegisterSetAttributes()
    {
        return new List<VariableDataAttribute>
        {
            new CoreAttributes.UserId(new CoreAttributes.Options { Hidden = true }),
            new CoreAttributes.SubmitDate(new CoreAttributes.Options { Hidden = true }),
            new CoreAttributes.PedHistoryId(new CoreAttributes.Options { Required = true }),
            new()
            {
                Name = "ViolationDate",
                Label = "Date of violation",
                DataType = VariableDataType.Date,
                Required = true,
                ShowInGrid = true,
            },
            new()
            {
                Name = "ViolationTime",
                Label = "Time of violation",
                DataType = VariableDataType.ShortString,
                Required = false,
                ShowInGrid = true,
            },
            new()
            {
                Name = "CitationIds",
                Label = "Citations",
                DataType = VariableDataType.IntegerList,
                Required = true,
                ShowInGrid = true,
                Options = new VariableDataAttribute.AttributeOptions
                {
                    Items = this._configService.Citations.Where(x => x.Enabled).ToDictionary(
                        x => x.Id,
                        x => $"{x.Code} - {x.Name} (${x.Fine}; {x.SurchargePercent}%; ${x.CourtCost} court cost)"),
                },
            },
            new()
            {
                Name = "Offense",
                Label = "Offense",
                DataType = VariableDataType.LongString,
                Required = true,
            },
            new()
            {
                Name = "Location",
                Label = "Violation location",
                DataType = VariableDataType.LongString,
                Required = true,
            },
            new()
            {
                Name = "VehicleDescription",
                Label = "Vehicle description",
                DataType = VariableDataType.ShortString,
                Required = false,
            },
            new()
            {
                Name = "LicensePlate",
                Label = "License plate",
                DataType = VariableDataType.ShortString,
                Required = false,
                ShowInGrid = true,
            },
            new()
            {
                Name = "OfficerNotes",
                Label = "Officer notes / observed violation",
                DataType = VariableDataType.LongString,
                Required = false,
            },
            new()
            {
                Name = "Fine",
                Label = "Base scheduled fine ($)",
                DataType = VariableDataType.Integer,
                Required = true,
                Readonly = true,
                ShowInGrid = true,
            },
            new()
            {
                Name = "Surcharge",
                Label = "15% crime services surcharge",
                DataType = VariableDataType.ShortString,
                Required = false,
                Readonly = true,
                ShowInGrid = true,
            },
            new()
            {
                Name = "CourtCosts",
                Label = "Scheduled-violation court cost",
                DataType = VariableDataType.ShortString,
                Required = false,
                Readonly = true,
                ShowInGrid = true,
            },
            new()
            {
                Name = "TotalFine",
                Label = "Total amount due",
                DataType = VariableDataType.ShortString,
                Required = false,
                Readonly = true,
                ShowInGrid = true,
            },
        };
    }
}
