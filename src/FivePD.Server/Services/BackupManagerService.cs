using System.Collections.Generic;
using System.Linq;
using FivePD.Common.ConfigModels.GeneralConfigs;
using FivePD.Common.Enums;
using FivePD.Common.Extensions;
using FivePD.Common.Models;
using FivePD.Server.API;
using FivePD.Server.Attributes;
using FivePD.Server.Interfaces;
using FivePD.Server.Interfaces.Lifecycle;
using FivePD.Server.EntityWrappers;
using FivePD.Server.Models;

namespace FivePD.Server.Services;

#pragma warning disable

[Obfuscate]
public class BackupManagerService : IBackupManagerService, IOnInit
{
    private readonly IConfirmationService _confirmationService;
    private readonly IUnitService _unitService;
    private readonly IUnitManagerService _unitManagerService;
    private readonly IIncidentService _incidentService;
    private readonly IConfigService _configService;
    private readonly ICommandService _commandService;

    public BackupManagerService(
        IConfirmationService confirmationService,
        IUnitService unitService,
        IUnitManagerService unitManagerService,
        IIncidentService incidentService,
        IConfigService configService,
        ICommandService commandService)
    {
        this._confirmationService = confirmationService;
        this._unitService = unitService;
        this._unitManagerService = unitManagerService;
        this._incidentService = incidentService;
        this._configService = configService;
        this._commandService = commandService;
    }

    /// <inheritdoc/>
    void IOnInit.OnInit()
    {
        this._commandService.RegisterCommand("backup", this.RequestBackupFromCommand);

        this._unitManagerService.OnPanicModeEnabled += (_, unit) =>
        {
            this.TriggerBackupRequest(unit, FPriority.Code99);
        };
    }

    private void RequestBackupFromCommand(int source, List<object> args)
    {
        if (source <= 0)
        {
            return;
        }

        var player = FPlayer.FromNetId(source);
        var unit = this._unitManagerService.GetPlayerUnit(player);
        var underlyingPlayer = player.GetUnderlyingPlayer();

        if (unit is null)
        {
            underlyingPlayer.TriggerEvent("chat:addMessage", new
            {
                args = new[] { "FivePD", "You must be on duty and assigned to a unit to request backup." },
            });
            return;
        }

        if (unit.Callout is null && unit.TrafficStop is null)
        {
            underlyingPlayer.TriggerEvent("chat:addMessage", new
            {
                args = new[] { "FivePD", "Backup can only be requested during an active callout or traffic stop." },
            });
            return;
        }

        if (!this._configService.GeneralConfig.Features.Backups)
        {
            underlyingPlayer.TriggerEvent("chat:addMessage", new
            {
                args = new[] { "FivePD", "Backup requests are disabled by the server." },
            });
            return;
        }

        this.TriggerBackupRequest(unit);
        underlyingPlayer.TriggerEvent("chat:addMessage", new
        {
            args = new[] { "FivePD", "Backup request sent to available player units." },
        });
    }

    public void TriggerBackupRequest(Unit requestingUnit, FPriority priority = FPriority.Code1)
    {
        if (!this._configService.GeneralConfig.Features.Backups)
        {
            return;
        }

        if (requestingUnit is null)
        {
            return;
        }

        IIncident incident = null;
        if (requestingUnit.Callout is not null)
        {
            incident = requestingUnit.InternalCallout;
        }
        else if (requestingUnit.TrafficStop is not null)
        {
            incident = requestingUnit.TrafficStop;
        }

        if (incident is null)
        {
            return;
        }

        var filteredUnits = this._unitService.Units()
            .Where(unit => unit.Callsign != requestingUnit.Callsign)
            .ToList();
        foreach (var unit in filteredUnits)
        {
            this._confirmationService.TriggerConfirmation(unit, new ConfirmationProperties
            {
                Title = "LABEL.DISPATCH.TITLE",
                Message = "LABEL.BACKUP.CONTENT",
                MessageParams = new Dictionary<string, string>
                {
                    ["unitCallsign"] = unit.Callsign,
                    ["priority"] = priority.GetLabelKey()
                },
                Keys = new Dictionary<string, string>
                {
                    { "F1", "ACTION.ACCEPT.TITLE" },
                },
                PlayAudio = this._configService.GeneralConfig.Audio.Files.BackupRequested,
            }, res =>
            {
                if (!res)
                {
                    return;
                }

                this._incidentService.AssignUnitToIncident(unit, incident);
            });
        }
    }
}