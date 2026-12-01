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
                Name = "ArrestDate",
                Label = "Date of arrest",
                DataType = VariableDataType.Date,
                Required = true,
                ShowInGrid = true,
            },
            new()
            {
                Name = "ArrestTime",
                Label = "Time of arrest",
                DataType = VariableDataType.ShortString,
                Required = false,
                ShowInGrid = true,
            },
            new()
            {
                Name = "ArrestLocation",
                Label = "Location of arrest",
                DataType = VariableDataType.LongString,
                Required = true,
            },
            new()
            {
                Name = "ChargeIds",
                Label = "Criminal charges",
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
                Name = "ProbableCause",
                Label = "Probable cause for arrest",
                DataType = VariableDataType.LongString,
                Required = true,
            },
            new()
            {
                Name = "ArrestCircumstances",
                Label = "Circumstances of arrest",
                DataType = VariableDataType.LongString,
                Required = false,
            },
            new()
            {
                Name = "EvidenceSummary",
                Label = "Evidence and property collected",
                DataType = VariableDataType.LongString,
                Required = false,
            },
            new()
            {
                Name = "WitnessSummary",
                Label = "Witnesses and statements",
                DataType = VariableDataType.LongString,
                Required = false,
            },
            new()
            {
                Name = "ArrestDisposition",
                Label = "Arrest disposition / custody transfer",
                DataType = VariableDataType.ShortString,
                Required = false,
            },
            new()
            {
                Name = "Narrative",
                Label = "Officer narrative",
                DataType = VariableDataType.LongString,
                Required = true,
            },
        };
    }
}
