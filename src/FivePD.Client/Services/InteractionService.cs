using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CitizenFX.Core;
using FivePD.Client.Extensions;
using FivePD.Client.Interfaces;
using FivePD.Client.Interfaces.Lifecycle;
using FivePD.Common;
using FivePD.Common.DTO;
using FivePD.Common.Enums;
using FivePD.Common.Models;
using Newtonsoft.Json;
using Cfx = CitizenFX.Core.Native;

namespace FivePD.Client.Services;

/// <inheritdoc cref="FivePD.Client.Interfaces.IInteractionService" />
internal class InteractionService : IInteractionService, IOnInit
{
    private const float BaseInteractionDistance = 15f;
    private readonly IPedService _pedService;
    private readonly IVehicleService _vehicleService;
    private readonly EventHandlerDictionary _eventHandlerDictionary;
    private readonly IControlService _controlService;
    private readonly ITickService _tickService;
    private readonly ILocalPlayerService _localPlayerService;
    private readonly IGameNotificationService _gameNotificationService;
    private readonly IVehicleConfigService _vehicleConfigService;
    private readonly ITaskService _taskService;

    private Ped _currentlyFollowingPed;
    private Ped _currentlyEscortingPed;

    /// <summary>
    /// Initializes a new instance of
    /// the <see cref="InteractionService"/> class.
    /// </summary>
    /// <param name="pedService">The <see cref="IPedService"/> to use.</param>
    /// <param name="vehicleService">The <see cref="IVehicleService"/> to use.</param>
    /// <param name="eventHandlerDictionary">The <see cref="EventHandlerDictionary"/> to use.</param>
    /// <param name="controlService">The <see cref="IControlService"/> to use.</param>
    /// <param name="tickService">The <see cref="ITickService"/> to use.</param>
    /// <param name="localPlayerService">The <see cref="ILocalPlayerService"/> to use.</param>
    /// <param name="gameNotificationService">The <see cref="IGameNotificationService"/> to use.</param>
    /// <param name="vehicleConfigService">The <see cref="IVehicleConfigService"/> to use.</param>
    /// <param name="taskService">The <see cref="ITaskService"/> to use.</param>
    public InteractionService(
        IPedService pedService,
        IVehicleService vehicleService,
        EventHandlerDictionary eventHandlerDictionary,
        IControlService controlService,
        ITickService tickService,
        ILocalPlayerService localPlayerService,
        IGameNotificationService gameNotificationService,
        IVehicleConfigService vehicleConfigService,
        ITaskService taskService)
    {
        this._pedService = pedService;
        this._vehicleService = vehicleService;
        this._eventHandlerDictionary = eventHandlerDictionary;
        this._controlService = controlService;
        this._tickService = tickService;
        this._localPlayerService = localPlayerService;
        this._gameNotificationService = gameNotificationService;
        this._vehicleConfigService = vehicleConfigService;
        this._taskService = taskService;
    }

    /// <inheritdoc />
    public void OnInit()
    {
        this._eventHandlerDictionary[Events.Interaction.GetTargetedEntity] += new Action<string, string>(this.GetTargetedEntityServer);
        this._eventHandlerDictionary[Events.Interaction.ToggleFollowPlayer] += new Action<int, bool>(this.ToggleFollowPlayer);
        this._eventHandlerDictionary[Events.Ped.IdentityResult] += new Action<string>(this.ShowPedIdentity);

        this._controlService.RegisterMomentaryKeybind(
            Controls.TryAlertEntity.Id,
            Controls.TryAlertEntity.Key,
            Controls.TryAlertEntity.Title,
            Controls.TryAlertEntity.TimerBarTitle,
            Controls.TryAlertEntity.TimeToHoldInMs,
            this.TryAlertEntity,
            canInvokeOnPress: () => this._localPlayerService.Player.DutyStatus.Value == FDutyStatus.OnDuty && !Game.PlayerPed.IsInVehicle());

        this._controlService.RegisterMomentaryKeybind(
            Controls.TryAlertVehicle.Id,
            Controls.TryAlertVehicle.Key,
            Controls.TryAlertVehicle.Title,
            Controls.TryAlertVehicle.TimerBarTitle,
            Controls.TryAlertVehicle.TimeToHoldInMs,
            this.TryAlertVehicle,
            canInvokeOnPress: () => this._localPlayerService.Player.DutyStatus.Value == FDutyStatus.OnDuty && Game.PlayerPed.IsInVehicle() && this._vehicleConfigService.IsPoliceVehicle(Game.PlayerPed.CurrentVehicle));

        this._controlService.RegisterMomentaryKeybind(
            Controls.EnterVehicleAsPassenger.Id,
            Controls.EnterVehicleAsPassenger.Key,
            Controls.EnterVehicleAsPassenger.Title,
            Controls.EnterVehicleAsPassenger.TimerBarTitle,
            Controls.EnterVehicleAsPassenger.TimeToHoldInMs,
            this.EnterVehicleAsPassenger,
            canInvokeOnPress: () => !Game.PlayerPed.IsInVehicle());

        this._controlService.RegisterMomentaryKeybind(
            "fivepd_cuff_ped",
            "G",
            "Cuff or uncuff the nearest stopped pedestrian",
            "Cuffing pedestrian",
            750,
            this.TryCuffPed,
            canInvokeOnPress: () => this._localPlayerService.Player.DutyStatus.Value == FDutyStatus.OnDuty && !Game.PlayerPed.IsInVehicle());

        this._controlService.RegisterMomentaryKeybind(
            "fivepd_ask_ped_id",
            "H",
            "Ask the nearest stopped pedestrian for ID",
            "Requesting identification",
            750,
            this.TryAskPedForId,
            canInvokeOnPress: () => this._localPlayerService.Player.DutyStatus.Value == FDutyStatus.OnDuty && !Game.PlayerPed.IsInVehicle());

        this._controlService.RegisterMomentaryKeybind(
            "fivepd_escort_ped",
            "K",
            "Escort or release the nearest handcuffed pedestrian",
            "Escorting pedestrian",
            500,
            this.TryTogglePedEscort,
            canInvokeOnPress: () => this._localPlayerService.Player.DutyStatus.Value == FDutyStatus.OnDuty && !Game.PlayerPed.IsInVehicle());

        this._controlService.RegisterMomentaryKeybind(
            "fivepd_take_ped_into_custody",
            "J",
            "Place the nearest handcuffed pedestrian into a patrol vehicle",
            "Taking pedestrian into custody",
            750,
            this.TryTakePedIntoCustody,
            canInvokeOnPress: () => this._localPlayerService.Player.DutyStatus.Value == FDutyStatus.OnDuty && !Game.PlayerPed.IsInVehicle());
    }

    /// <inheritdoc/>
    public Entity GetLikelyTargetEntity()
    {
        return GetLikelyTargetEntityInternal(false);
    }

    /// <inheritdoc/>
    public T GetLikelyTargetEntity<T>()
        where T : Entity
    {
        var possibleEntity = GetLikelyTargetEntityInternal(typeof(T) == typeof(Ped));
        if (possibleEntity is null)
        {
            return null;
        }

        if (typeof(T) == typeof(Ped) && Cfx.API.IsEntityAPed(possibleEntity.Handle))
        {
            return (T)possibleEntity;
        }

        if (typeof(T) == typeof(Vehicle) && Cfx.API.IsEntityAVehicle(possibleEntity.Handle))
        {
            return (T)possibleEntity;
        }

#pragma warning disable
        // if (typeof(T) == typeof(Prop) && Cfx.API.IsEntityAnObject(possibleEntity.Handle))
        // {
        //     return (T)possibleEntity;
        // }
        //
        // if (typeof(T) == typeof(Pickup) && Cfx.API.IsObjectAPickup(possibleEntity.Handle))
        // {
        //     return (T)possibleEntity;
        // }
#pragma warning restore

        return null;
    }

    private static Entity GetLikelyTargetEntityInternal(bool preferPeds)
    {
        var targetedEntity = TryGetEntityInAim(BaseInteractionDistance * 1.5f);
        if (targetedEntity is not null)
        {
            return targetedEntity;
        }

        IEnumerable<Entity> entities;
        if (preferPeds)
        {
            entities = World.GetAllPeds();
        }
        else
        {
            entities = World.GetAllVehicles();
        }

        var closestEntity = entities
            .OrderBy(x => World.GetDistance(x.Position, Game.PlayerPed.Position))
            .FirstOrDefault(x =>
                Cfx.API.NetworkGetEntityIsNetworked(x.Handle) && x.NetworkId != Game.PlayerPed.NetworkId &&
                x.IsInRangeOf(Game.PlayerPed.Position, BaseInteractionDistance));

        return closestEntity;
    }

    private static Entity TryGetEntityInAim(float range)
    {
        var entity = Game.Player.GetTargetedEntity();
        if (entity is null)
        {
            return null;
        }

        return entity.IsInRangeOf(Game.PlayerPed.Position, range)
            ? entity
            : null;
    }

    // TODO: remove?
    private void GetTargetedEntityServer(string eventId, string type)
    {
        var possibleEntity = GetLikelyTargetEntityInternal(type == "ped");
        if (possibleEntity is null)
        {
            BaseScript.TriggerServerEvent(Events.Generic.Callback, eventId, "-1");
            return;
        }

        // We need to make sure the entity is of the correct type.
        // If it's not, then we'll return null.
        if (type == "ped" && Cfx.API.IsEntityAPed(possibleEntity.Handle))
        {
            this._pedService.GeneratePed((Ped)possibleEntity);
            BaseScript.TriggerServerEvent(Events.Generic.Callback, eventId, possibleEntity.NetworkId.ToString());
            return;
        }

        // TODO: seems not to be working
        if (type == "vehicle" && Cfx.API.IsEntityAVehicle(possibleEntity.Handle))
        {
            this._vehicleService.GenerateVehicle((Vehicle)possibleEntity);
            BaseScript.TriggerServerEvent(Events.Generic.Callback, eventId, possibleEntity.NetworkId.ToString());
            return;
        }

        BaseScript.TriggerServerEvent(Events.Generic.Callback, eventId, "-1");
    }

    private void TryAskPedForId()
    {
        var ped = this.GetLikelyTargetEntity<Ped>();
        if (ped is null || ped.IsDead || ped.IsPlayer || ped.IsInVehicle() ||
            !Cfx.API.NetworkGetEntityIsNetworked(ped.Handle) ||
            !ped.IsInRangeOf(Game.PlayerPed.Position, 2.5f))
        {
            this._gameNotificationService.Notify(new GameNotificationOptions
            {
                Title = "Identification",
                Message = "Move closer to a pedestrian to request identification.",
            });
            return;
        }

        // Do not gate identification on the replicated Stopped flag. That state is
        // server-owned and may not have replicated to this client when the officer
        // presses H. The interaction is already constrained by proximity and ped type.
        this._pedService.GeneratePed(ped);

        BaseScript.TriggerServerEvent(Events.Ped.GetIdentity, ped.NetworkId);
        this._gameNotificationService.Notify(new GameNotificationOptions
        {
            Title = "Identification",
            Message = "Requesting identification from the pedestrian...",
        });
    }

    private void ShowPedIdentity(string serializedIdentity)
    {
        var identity = JsonConvert.DeserializeObject<Newtonsoft.Json.Linq.JObject>(serializedIdentity);
        if (identity is null || (bool?)identity["Success"] != true)
        {
            this._gameNotificationService.Notify(new GameNotificationOptions
            {
                Title = "Identification",
                Message = "The pedestrian could not provide valid identification.",
                Timeout = 6000,
            });
            return;
        }

        var name = $"{(string)identity["Firstname"]} {(string)identity["Lastname"]}".Trim();
        var birthdate = (string)identity["Birthdate"] ?? "Unknown";
        var gender = (string)identity["Gender"] ?? "Unknown";
        var idNumber = (string)identity["IdNumber"] ?? "Unknown";
        var warrants = identity["Warrants"]?.ToObject<List<string>>() ?? new List<string>();
        var warrantText = warrants.Count == 0 ? "No active warrants" : $"WARRANTS: {string.Join(", ", warrants)}";

        this._gameNotificationService.Notify(new GameNotificationOptions
        {
            Title = "IDENTIFICATION VERIFIED",
            Message = $"NAME: {name}\nDOB: {birthdate}\nGENDER: {gender}\nID: {idNumber}\n{warrantText}",
            Timeout = 10000,
        });
    }

    private void TryCuffPed()
    {
        var ped = this.GetLikelyTargetEntity<Ped>();
        if (ped is null || ped.IsDead || ped.IsPlayer || ped.IsInVehicle() ||
            !Cfx.API.NetworkGetEntityIsNetworked(ped.Handle) ||
            !ped.IsInRangeOf(Game.PlayerPed.Position, 2.2f))
        {
            this._gameNotificationService.Notify(new GameNotificationOptions
            {
                Title = "FivePD",
                Message = "Move closer to a pedestrian to cuff them.",
            });
            return;
        }

        // Stopped is a server-owned state and is not guaranteed to be replicated
        // before this client interaction runs. Generate/resolve the ped, then let
        // the cuff service request network control and apply the restraint.
        this._pedService.GeneratePed(ped);

        _ = this._pedService.ToggleCuffsAsync(ped);
        this._gameNotificationService.Notify(new GameNotificationOptions
        {
            Title = "FivePD",
            Message = ped.IsCuffed ? "Removing handcuffs..." : "Applying handcuffs...",
        });
    }

    private void TryTogglePedEscort()
    {
        if (this._currentlyEscortingPed is not null)
        {
            var pedToRelease = this._currentlyEscortingPed;
            this._currentlyEscortingPed = null;
            _ = this._pedService.SetEscortAsync(pedToRelease, false);
            this._gameNotificationService.Notify(new GameNotificationOptions
            {
                Title = "Escort",
                Message = "Pedestrian escort stopped.",
            });
            return;
        }

        var ped = this.GetLikelyTargetEntity<Ped>();
        if (ped is null || ped.IsDead || ped.IsPlayer || ped.IsInVehicle() || !ped.IsCuffed ||
            !Cfx.API.NetworkGetEntityIsNetworked(ped.Handle) ||
            !ped.IsInRangeOf(Game.PlayerPed.Position, 3f))
        {
            this._gameNotificationService.Notify(new GameNotificationOptions
            {
                Title = "Escort",
                Message = "Move within 3 metres of a handcuffed pedestrian to escort them.",
            });
            return;
        }

        this._currentlyEscortingPed = ped;
        _ = this._pedService.SetEscortAsync(ped, true);
        this._gameNotificationService.Notify(new GameNotificationOptions
        {
            Title = "Escort",
            Message = "Pedestrian is following you. Press K again to stop escorting.",
        });
    }

    private void TryTakePedIntoCustody()
    {
        var ped = this.GetLikelyTargetEntity<Ped>();
        if (ped is null || ped.IsDead || ped.IsPlayer || ped.IsInVehicle() ||
            !Cfx.API.NetworkGetEntityIsNetworked(ped.Handle) ||
            !ped.IsInRangeOf(Game.PlayerPed.Position, 3f))
        {
            this._gameNotificationService.Notify(new GameNotificationOptions
            {
                Title = "Custody",
                Message = "Move within 3 metres of a handcuffed pedestrian.",
            });
            return;
        }

        if (!ped.IsCuffed)
        {
            this._gameNotificationService.Notify(new GameNotificationOptions
            {
                Title = "Custody",
                Message = "The pedestrian must be handcuffed before being taken into custody.",
            });
            return;
        }

        var policeVehicle = World.GetAllVehicles()
            .Where(vehicle =>
                Cfx.API.NetworkGetEntityIsNetworked(vehicle.Handle) &&
                vehicle.IsInRangeOf(ped.Position, 8f) &&
                this._vehicleConfigService.IsPoliceVehicle(vehicle))
            .OrderBy(vehicle => World.GetDistance(vehicle.Position, ped.Position))
            .FirstOrDefault();

        if (policeVehicle is null)
        {
            this._gameNotificationService.Notify(new GameNotificationOptions
            {
                Title = "Custody",
                Message = "Bring a configured patrol vehicle within 8 metres.",
            });
            return;
        }

        if (this._taskService.EnterVehicle(ped, policeVehicle) == 0)
        {
            this._gameNotificationService.Notify(new GameNotificationOptions
            {
                Title = "Custody",
                Message = "No available passenger or rear seat in the patrol vehicle.",
            });
            return;
        }

        this._gameNotificationService.Notify(new GameNotificationOptions
        {
            Title = "Custody",
            Message = "Pedestrian is being placed into the patrol vehicle.",
        });
    }

    private void TryAlertEntity()
    {
        if (this._localPlayerService.Player.DutyStatus.Value == FDutyStatus.OffDuty)
        {
            return;
        }

        if (Game.PlayerPed.IsInVehicle())
        {
            return;
        }

        var ped = this.GetLikelyTargetEntity<Ped>();
        if (ped is null)
        {
            return;
        }

        if (ped.IsDead || ped.IsInVehicle())
        {
            return;
        }

        var fPed = this._pedService.GeneratePed(ped);
        if (fPed is null || fPed.Stopped.Value)
        {
            return;
        }

        ped.CreateBlip(FBlipSprite.Friend, FBlipColor.LightYellow, "Stopped ped");
        BaseScript.TriggerServerEvent(Events.Ped.OnAlerted, ped.NetworkId);
    }

#pragma warning disable

    private void TryAlertVehicle()
    {
        if (this._localPlayerService.Player.DutyStatus.Value == FDutyStatus.OffDuty)
        {
            return;
        }

        if (this._localPlayerService.Information.IncidentWrapper is not null &&
            this._localPlayerService.Information.IncidentWrapper.Incident.Type == FIncidentType.TrafficStop)
        {
            return;
        }

        if (!Game.PlayerPed.IsInVehicle())
        {
            var closestVehicle = World.GetAllVehicles()
                .OrderBy(x => World.GetDistance(x.Position, Game.PlayerPed.Position))
                .FirstOrDefault(x =>
                    Cfx.API.NetworkGetEntityIsNetworked(x.Handle) && x.NetworkId != Game.PlayerPed.NetworkId &&
                    x.IsInRangeOf(Game.PlayerPed.Position, BaseInteractionDistance));

            if (closestVehicle?.Driver is null)
            {
                return;
            }

            if (!this.TryGenerateVehicleData(closestVehicle, out var driver))
            {
                return;
            }

            this.TriggerVehicleOnAlertedEvent(closestVehicle, driver, true);
            return;
        }

        var forwardPosition = Game.PlayerPed.Position + Game.PlayerPed.ForwardVector * 12f;
        var target = World.GetAllVehicles()
            .Where(v => Game.PlayerPed.CurrentVehicle is null || v.NetworkId != Game.PlayerPed.CurrentVehicle.NetworkId)
            .Where(v => v.IsInRangeOf(forwardPosition, 8f))
            .Select(v =>
            {
                if (v.IsAttached() && v.GetEntityAttachedTo().Model.IsVehicle)
                {
                    return (Vehicle)v.GetEntityAttachedTo();
                }
                return v;
            })
            .FirstOrDefault();

        if (target is null)
        {
            return;
        }

        if (!this.TryGenerateVehicleData(target, out var targetDriver))
        {
            return;
        }

        this.TriggerVehicleOnAlertedEvent(target, targetDriver, alertedOnFoot: false);
    }

    private bool TryGenerateVehicleData(Vehicle vehicle, out Ped driverPed)
    {
        driverPed = vehicle.GetPedOnSeat(VehicleSeat.Driver);

        if (driverPed is null)
        {
            return false;
        }

        if (Cfx.API.IsPedAPlayer(driverPed.Handle) || driverPed.NetworkId == 0)
        {
            return false;
        }

        var fVehicle = this._vehicleService.GenerateVehicle(vehicle);
        if (fVehicle is null || fVehicle.Stopped.Value)
        {
            return false;
        }
        
        return true;
    }

    private void TriggerVehicleOnAlertedEvent(Vehicle vehicle, Ped driverPed, bool alertedOnFoot)
    {
        BaseScript.TriggerServerEvent(Events.Vehicle.OnAlerted, JsonConvert.SerializeObject(new OnVehicleAlertedDTO
        {
            AlertedOnFoot = alertedOnFoot,
            VehicleNetworkId = vehicle.NetworkId,
            OccupantNetworkIds = vehicle.Occupants.Where(x => Cfx.API.NetworkGetEntityIsNetworked(x.Handle)).Select(x => x.NetworkId).ToList(),
            DriverPedNetworkId = driverPed.NetworkId,
            CreateTrafficStopInstance = this._localPlayerService.Information.IncidentWrapper is null,
        }));
    }

    private void EnterVehicleAsPassenger()
    {
        var closestVehicle = World.GetAllVehicles()
            .OrderBy(x => World.GetDistance(x.Position, Game.PlayerPed.Position))
            .FirstOrDefault(x =>
                Cfx.API.NetworkGetEntityIsNetworked(x.Handle) && x.NetworkId != Game.PlayerPed.NetworkId &&
                x.IsInRangeOf(Game.PlayerPed.Position, BaseInteractionDistance));

        if (closestVehicle is null)
        {
            return;
        }

        if (this._taskService.EnterVehicle(Game.PlayerPed, closestVehicle) == 0)
        {
            this._gameNotificationService.Notify(new GameNotificationOptions
            {
                Title = "FivePD",
                Message = "No free passenger seats available in this vehicle.",
            });
        }
    }

    private void ToggleFollowPlayer(int networkId, bool follow)
    {
        if (this._currentlyFollowingPed is not null && this._currentlyFollowingPed.NetworkId == networkId)
        {
            this._currentlyFollowingPed = null;
            this._tickService.OnTick -= this.FollowAsync;
            return;
        }

        if (!Cfx.API.NetworkDoesEntityExistWithNetworkId(networkId))
        {
            return;
        }

        if (Entity.FromNetworkId(networkId) is not Ped ped)
        {
            return;
        }

        this._currentlyFollowingPed = ped;

        if (follow)
        {
            this._tickService.OnTick += this.FollowAsync;
        }
        else
        {
            this._tickService.OnTick -= this.FollowAsync;
        }
    }

    private async Task FollowAsync()
    {
        if (this._currentlyFollowingPed is not null)
        {
            if (this._currentlyFollowingPed.IsInRangeOf(Game.PlayerPed.Position, 3f))
            {
                this._currentlyFollowingPed.Task.ChatTo(Game.PlayerPed);
            }
            else
            {
                this._currentlyFollowingPed.Task.RunTo(Game.PlayerPed.Position);
            }

            await BaseScript.Delay(200);
        }
    }
}
