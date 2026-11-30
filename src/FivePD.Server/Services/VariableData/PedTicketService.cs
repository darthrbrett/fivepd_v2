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
                Name = "CitationId",
                Label = "Citation catalog",
                DataType = VariableDataType.Integer,
                Required = false,
                ShowInGrid = true,
                Options = new VariableDataAttribute.AttributeOptions
                {
                    Items = this._configService.Citations.Where(x => x.Enabled).ToDictionary(
                        x => x.Id,
                        x => $"{x.Code} - {x.Name} (${x.Fine})"),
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
                Label = "Location",
                DataType = VariableDataType.LongString,
                Required = true,
            },
            new()
            {
                Name = "Fine",
                Label = "Fine",
                DataType = VariableDataType.Integer,
                Required = true,
            },
        };
    }
}