using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CitizenFX.Core;
using FivePD.Common;
using FivePD.Common.Enums;
using FivePD.Server.API;
using FivePD.Server.Attributes;
using FivePD.Server.Interfaces;
using FivePD.Server.Models;
using FivePD.Server.Models.DTO;
using FivePD.Server.Models.Requests;
using FivePD.Server.Models.VariableData;
using FivePD.Server.Models.VariableData.Sets;
using FivePD.Server.Interfaces.VariableData;
using FivePD.Server.Repositories;
using Newtonsoft.Json;

namespace FivePD.Server.Services;

/// <inheritdoc cref="FivePD.Server.Interfaces.IIncidentHistoryService" />
[Obfuscate]
public class IncidentHistoryService : IIncidentHistoryService, IInternalIncidentHistoryService
{
    private readonly IncidentHistoryRepository _incidentHistoryRepository;
    private readonly INetworkEventService _networkEventService;
    private readonly IVariableDataService _variableDataService;
    private readonly VehicleDataRepository _vehicleDataRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="IncidentHistoryService"/> class.
    /// </summary>
    /// <param name="incidentHistoryRepository">The <see cref="IncidentHistoryRepository"/> to use.</param>
    /// <param name="networkEventService">The <see cref="INetworkEventService"/> to use.</param>
    /// <param name="variableDataService">The variable data service.</param>
    /// <param name="vehicleDataRepository">The vehicle data repository.</param>
    public IncidentHistoryService(
        IncidentHistoryRepository incidentHistoryRepository,
        INetworkEventService networkEventService,
        IVariableDataService variableDataService,
        VehicleDataRepository vehicleDataRepository)
    {
        this._incidentHistoryRepository = incidentHistoryRepository;
        this._networkEventService = networkEventService;
        this._variableDataService = variableDataService;
        this._vehicleDataRepository = vehicleDataRepository;
    }

    /// <inheritdoc/>
    public void AddUnitToIncidentHistory(IIncident incident, FIncidentType incidentType, Unit unit)
    {
        var incidentHistory = this._incidentHistoryRepository.FindById(incident.Id.ToString());
        if (incidentHistory is null)
        {
            var newHistory = this._incidentHistoryRepository.Add(new IncidentHistory
            {
                IncidentId = incident.Id.ToString(),
                Priority = incident.Priority,
                Type = incidentType,
                Title = incident.Title,
                Description = incident.Description,
                Location = incident.Location.ToString(),
                GeneratedAt = incident.GeneratedAt,
                Users = unit.Players.Select(x => new IncidentHistoryUser
                {
                    User = x.User,
                }).ToList(),
            });

            if (incidentType == FIncidentType.TrafficStop && incident is TrafficStop trafficStop)
            {
                this.CreateTrafficStopReport(trafficStop, newHistory, unit);
            }

            return;
        }

        foreach (var player in unit.Players)
        {
            this._incidentHistoryRepository.AttachUser(incidentHistory, player.User);
        }
    }

    private void CreateTrafficStopReport(TrafficStop trafficStop, IncidentHistory history, Unit unit)
    {
        if (!int.TryParse(history.Id, NumberStyles.Integer, CultureInfo.InvariantCulture, out var historyId))
        {
            return;
        }

        var vehicleData = trafficStop.Vehicle.VehicleDataId > 0
            ? this._vehicleDataRepository.FindByIdWithDynamicRelated(
                trafficStop.Vehicle.VehicleDataId,
                new VehicleDataRepository.VehicleDataLoadOptions())
            : null;
        var plate = vehicleData?.LicensePlate;
        var vehicleDescription = string.Join(" ", new[]
        {
            vehicleData?.Color,
            vehicleData?.Brand,
        }.Where(value => !string.IsNullOrWhiteSpace(value)));
        var officer = unit.Players.FirstOrDefault()?.User?.Name ?? unit.Callsign;
        var now = DateTime.Now;

        this._variableDataService.AddEntity<IncidentReportSet>(new VariableDataEntity
        {
            MappedValues = new Dictionary<string, object>
            {
                ["UserId"] = unit.Players.FirstOrDefault()?.User?.Id ?? 0,
                ["IncidentHistoryId"] = historyId,
                ["IncidentDate"] = now.Date,
                ["IncidentTime"] = now.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
                ["IncidentType"] = "Traffic Stop",
                ["Location"] = trafficStop.Location.ToString(),
                ["Disposition"] = "Traffic stop initiated",
                ["Description"] = $"Automatically generated when {officer} initiated a traffic stop. Add the reason for the stop, driver information, observations, and outcome before completing the report.",
                ["VehiclePlate"] = string.IsNullOrWhiteSpace(plate) ? "Unavailable" : plate,
                ["VehicleDescription"] = string.IsNullOrWhiteSpace(vehicleDescription) ? "Unavailable" : vehicleDescription,
            },
        });
    }

    [UIEvent(Events.IncidentHistory.GetAllPageable)]
    private void GetAllPageableUI([FromSource] Player player, string guid, string serializedRequest)
    {
        var request = JsonConvert.DeserializeObject<IncidentHistoryGetAllRequest>(serializedRequest);
        var page = this._incidentHistoryRepository.Paginate(
            request.Page,
            b => b
                .If(!string.IsNullOrEmpty(request.Filters.Id), x => x.WhereContains("Id", request.Filters.Id))
                .If(!string.IsNullOrEmpty(request.Filters.Title), x => x.WhereContains("Title", request.Filters.Title))
                .If(request.Filters.Type != -1, x => x.WhereEquals("Type", request.Filters.Type)));
        this._networkEventService.TriggerEventSerialized(player, guid, page);
    }

    [UIEvent(Events.IncidentHistory.GetAllOfUser)]
    private void GetIncidentsOfUser([FromSource] Player player, string guid, string serializedRequest)
    {
        var request = JsonConvert.DeserializeObject<IdRequest>(serializedRequest);
        var incidentHistories = this._incidentHistoryRepository
            .GetAllOfUser(request.Id)
            .Select(x => new SimpleIncidentHistoryDTO
            {
                Id = x.Id,
                Title = x.Title,
                GeneratedAt = x.GeneratedAt,
            });
        this._networkEventService.TriggerEventSerialized(player, guid, incidentHistories);
    }
}