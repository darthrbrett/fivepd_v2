using System.Threading.Tasks;
using CitizenFX.Core;
using FivePD.Common.Enums;
using FivePD.Server.EntityWrappers.VehicleWrapper;
using FivePD.Server.Interfaces;
using Cfx = CitizenFX.Core.Native;

namespace FivePD.Server.EntityWrappers.PedWrapper.States;

#pragma warning disable

public class FPedDriveVehiclePullOverState : FPedState
{
    private readonly ICfxService _cfxService;

    public FPedDriveVehiclePullOverState(FPed fPed, FVehicle fVehicle)
        : base(fPed, fVehicle)
    {
        this._cfxService = ServiceLocator.GetService<ICfxService>();
    }

    public override async Task Enter()
    {
        Debug.WriteLine($"Ped with network id of {this.FPed.NetworkId} entering FPedDriveVehiclePullOverState.");
        this.FPed.Task.ClearAll();
        this._cfxService.TaskVehicleTempAction(this.FPed.NetworkId, this.FVehicle.NetworkId, 24, int.MaxValue);

        var vehicle = this.FVehicle.GetUnderlyingVehicle;
        for (var attempt = 0; attempt < 150 && vehicle is not null && Cfx.API.GetEntitySpeed(vehicle.Handle) > 0.5f; attempt++)
        {
            await Task.Delay(100);
        }

        if (vehicle is null || Cfx.API.GetEntitySpeed(vehicle.Handle) > 0.5f)
        {
            Debug.WriteLine($"Vehicle {this.FVehicle.NetworkId} did not reach a safe stop; driver remains inside.");
            return;
        }

        // First request a normal exit so the driver gets out using the door.
        this.FPed.Task.LeaveVehicle(vehicle, false);
        for (var attempt = 0; attempt < 50 && this.FPed.Properties.IsInVehicle; attempt++)
        {
            await Task.Delay(100);
        }

        // If the normal exit task did not complete, retry with the native warp-out
        // flag as a fallback. This is only used after the vehicle has fully stopped.
        if (this.FPed.Properties.IsInVehicle)
        {
            this.FPed.Task.LeaveVehicle(FLeaveVehicleFlags.WarpOut);
            for (var attempt = 0; attempt < 30 && this.FPed.Properties.IsInVehicle; attempt++)
            {
                await Task.Delay(100);
            }
        }

        if (!this.FPed.Properties.IsInVehicle)
        {
            this.FPed.Movement.Value = FPedMovement.None;
            this.FPed.Task.StandStill(-1);
            this.FPed.Stopped.Value = true;
            Debug.WriteLine($"Driver {this.FPed.NetworkId} exited vehicle {this.FVehicle.NetworkId} and is ready for officer interaction.");
        }
        else
        {
            Debug.WriteLine($"Driver {this.FPed.NetworkId} could not exit vehicle {this.FVehicle.NetworkId} after normal and fallback exit tasks.");
        }
    }

    public override Task Exit()
    {
        return Task.CompletedTask;
    }
}