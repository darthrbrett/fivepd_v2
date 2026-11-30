using System.Collections.Generic;
using System.Linq;
using FivePD.Server.Interfaces;
using FivePD.Server.Interfaces.VariableData;
using FivePD.Server.Models.VariableData;
using FivePD.Server.Models.VariableData.Sets;

namespace FivePD.Server.Services.VariableData;

/// <inheritdoc />
public class ArrestReportService : VariableDataBaseService<ArrestReportSet>
{
    private readonly IConfigService _configService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ArrestReportService"/> class.
    /// </summary>
    /// <param name="variableDataService">The <see cref="IVariableDataService"/> to use.</param>
    /// <param name="configService">The server configuration service.</param>
    public ArrestReportService(IVariableDataService variableDataService, IConfigService configService)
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
            new CoreAttributes.PedHistoryIds(new CoreAttributes.Options { Required = true }),
            new()
            {
                Name = "ChargeIds",
                Label = "Charges",
                DataType = VariableDataType.IntegerList,
                Required = true,
                ShowInGrid = true,
                Options = new VariableDataAttribute.AttributeOptions
                {
                    Items = this._configService.Charges.Where(x => x.Enabled).ToDictionary(
                        x => x.Id,
                        x => $"{x.Code} - {x.Name} (${x.Fine}, {x.JailTimeMinutes} min)"),
                },
            },
            new()
            {
                Name = "ArrestDate",
                Label = "Date of arrest",
                DataType = VariableDataType.Date,
                Required = true,
                ShowInGrid = true,
            },
            new()
            {
                Name = "TotalFine",
                Label = "Total fine ($)",
                DataType = VariableDataType.Integer,
                Required = false,
                Readonly = true,
                ShowInGrid = true,
            },
            new()
            {
                Name = "JailTimeMinutes",
                Label = "Total jail time (minutes)",
                DataType = VariableDataType.Integer,
                Required = false,
                Readonly = true,
                ShowInGrid = true,
            },
            new()
            {
                Name = "Narrative",
                Label = "Narrative",
                DataType = VariableDataType.LongString,
                Required = true,
            },
        };
    }
}
