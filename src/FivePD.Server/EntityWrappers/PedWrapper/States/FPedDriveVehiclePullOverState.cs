using System.Threading.Tasks;
using CitizenFX.Core;
using FivePD.Server.EntityWrappers.VehicleWrapper;
using FivePD.Server.Interfaces;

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
        for (var attempt = 0; attempt < 150 && vehicle is not null && vehicle.Speed > 0.5f; attempt++)
        {
            await Task.Delay(100);
        }

        if (vehicle is null || vehicle.Speed > 0.5f)
        {
            Debug.WriteLine($"Vehicle {this.FVehicle.NetworkId} did not reach a safe stop; driver remains inside.");
            return;
        }

        this.FPed.Task.LeaveVehicle(vehicle, false);

        for (var attempt = 0; attempt < 50 && this.FPed.Properties.IsInVehicle; attempt++)
        {
            await Task.Delay(100);
        }

        if (!this.FPed.Properties.IsInVehicle)
        {
            this.FPed.Task.StandStill(-1);
            this.FPed.Stopped.Value = true;
        }
    }

    public override Task Exit()
    {
        return Task.CompletedTask;
    }
}