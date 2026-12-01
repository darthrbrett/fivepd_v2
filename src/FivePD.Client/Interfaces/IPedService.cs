using CitizenFX.Core;
using FivePD.Client.Models;
using FivePD.Common.Models;

namespace FivePD.Client.Interfaces;

/// <summary>
/// Handles all ped related features.
/// </summary>
internal interface IPedService
{
    /// <summary>
    /// If the player is aiming stops the targeted ped, otherwise the closest one to the player.
    /// </summary>
    /// <param name="ped">The ped to stop.</param>
    public void PedLeaveVehicleWithHandsUp(Ped ped);

    /// <summary>
    /// Applies or removes handcuffs on a pedestrian.
    /// </summary>
    /// <param name="ped">The pedestrian to restrain or release.</param>
    /// <returns>A task representing the animation and cuff operation.</returns>
    public System.Threading.Tasks.Task ToggleCuffsAsync(Ped ped);

    /// <summary>
    /// Starts or stops escorting a handcuffed pedestrian.
    /// </summary>
    /// <param name="ped">The handcuffed pedestrian to escort.</param>
    /// <param name="escorting">Whether the pedestrian should follow the officer.</param>
    /// <returns>A task representing the network-control and escort operation.</returns>
    public System.Threading.Tasks.Task SetEscortAsync(Ped ped, bool escorting);

    /// <summary>
    /// Generates a ped's <see cref="CommonFPed"/> object.
    /// </summary>
    /// <param name="ped">The ped that's data need to be generated and stored on the server.</param>
    /// <param name="owningVehicleId">The id of the vehicle the ped is owning.</param>
    /// <returns>The <see cref="FPed"/> object.</returns>
    public FPed GeneratePed(Ped ped, int owningVehicleId = 0);
}