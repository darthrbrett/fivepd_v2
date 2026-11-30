using System.Collections.Generic;
using System.Threading.Tasks;
using CitizenFX.Core;
using FivePD.Server.API;
using FivePD.Server.EntityWrappers;

namespace FivePD.Callouts.BasePursuit;

/// <summary>
/// Starter pursuit callout showing the FivePD callout lifecycle and extension points.
/// Implement suspect spawning, vehicle setup, pursuit activation, and cleanup for a
/// complete in-game pursuit scenario.
/// </summary>
public class BasePursuitCallout : Callout
{
    private static readonly Vector3[] SpawnLocations =
    {
        new Vector3(215.0f, -810.0f, 30.0f),
        new Vector3(425.0f, -1020.0f, 29.0f),
        new Vector3(-450.0f, -1700.0f, 18.0f),
    };

    /// <inheritdoc />
    public override Task<CalloutSetupProperties> Setup()
    {
        return Task.FromResult(new CalloutSetupProperties
        {
            Title = "Vehicle Pursuit",
            Description = "A vehicle is attempting to evade officers. Respond and locate the suspect.",
            RandomPriority = true,
            ActivityRadius = 175.0f,
            Locations = SpawnLocations,
            MinOnDutyOfficers = 1,
        });
    }

    /// <inheritdoc />
    public override Task<bool> CanBeDispatched()
    {
        // Add time, population, or server-condition checks here when needed.
        return Task.FromResult(true);
    }

    /// <inheritdoc />
    public override Task OnDispatched(List<Unit> units)
    {
        // Optional: prepare the scenario after units are notified.
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public override Task OnUnitAssigned(Unit unit)
    {
        // Optional: track responding units or send scenario setup to clients.
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public override Task OnUnitUnassigned(Unit unit)
    {
        // Optional: update scenario state when a unit is removed.
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public override Task OnAccepted(Unit unit)
    {
        // TODO: Trigger client-side suspect/vehicle creation and begin the pursuit.
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public override Task OnPlayerEnteredInActivityZone(FPlayer player)
    {
        // TODO: Add arrival behavior, suspect AI activation, or scene updates.
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public override Task OnCompleted()
    {
        // TODO: Delete spawned entities, stop client tasks, and release scenario resources.
        return Task.CompletedTask;
    }
}
