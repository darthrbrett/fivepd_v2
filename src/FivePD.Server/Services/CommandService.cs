using System;
using System.Collections.Generic;
using System.Linq;
using FivePD.Common.Enums;
using FivePD.Server.Attributes;
using FivePD.Server.EntityWrappers;
using FivePD.Server.Interfaces;
using FivePD.Server.Models.CommandModels;
using Cfx = CitizenFX.Core.Native;

namespace FivePD.Server.Services;

/// <inheritdoc />
[Obfuscate]
public class CommandService : ICommandService
{
    private readonly List<Command> _commands = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="CommandService"/> class.
    /// </summary>
    public CommandService()
    {
        Cfx.API.RegisterCommand("fivepd", new Action<int, List<object>, string>(this.OnCommand), false);
        Cfx.API.RegisterCommand("fpdhelp", new Action<int, List<object>, string>(this.OnHelpCommand), false);
        Cfx.API.RegisterCommand("fpdonduty", new Action<int, List<object>, string>(this.OnDutyCommand), false);
        Cfx.API.RegisterCommand("fpdoffduty", new Action<int, List<object>, string>(this.OffDutyCommand), false);
    }

    /// <inheritdoc />
    public Command RegisterCommand(string name, Action<int, List<object>> function, Func<bool> canInvoke = null)
    {
        var command = new Command(name, function, canInvoke);
        if (this._commands.All(key => key.Name != name))
        {
            this._commands.Add(command);
        }

        return command;
    }

    private void OnHelpCommand(int source, List<object> args, string rawCommand)
    {
        if (source <= 0)
        {
            return;
        }

        var player = FPlayer.FromNetId(source).GetUnderlyingPlayer();
        player.TriggerEvent("chat:addMessage", new
        {
            color = new[] { 0, 150, 255 },
            args = new[] { "FivePD", "Available FivePD commands:" },
        });
        player.TriggerEvent("chat:addMessage", new
        {
            color = new[] { 255, 255, 255 },
            args = new[] { "FivePD", "/fpdhelp - Show this command list." },
        });
        player.TriggerEvent("chat:addMessage", new
        {
            color = new[] { 255, 255, 255 },
            args = new[] { "FivePD", "/fpdonduty - Go on duty (10-8); requires a department." },
        });
        player.TriggerEvent("chat:addMessage", new
        {
            color = new[] { 255, 255, 255 },
            args = new[] { "FivePD", "/fpdoffduty - Go off duty (10-7)." },
        });

        foreach (var command in this._commands.OrderBy(command => command.Name))
        {
            if (command.Subcommands.Count == 0)
            {
                player.TriggerEvent("chat:addMessage", new
                {
                    color = new[] { 255, 255, 255 },
                    args = new[] { "FivePD", $"/fivepd {command.Name}" },
                });
                continue;
            }

            foreach (var subcommand in command.Subcommands.OrderBy(subcommand => subcommand.Name))
            {
                player.TriggerEvent("chat:addMessage", new
                {
                    color = new[] { 255, 255, 255 },
                    args = new[] { "FivePD", $"/fivepd {command.Name} {subcommand.Name}" },
                });
            }
        }
    }

    private void OnDutyCommand(int source, List<object> args, string rawCommand)
    {
        this.SetDutyStatus(source, FDutyStatus.OnDuty);
    }

    private void OffDutyCommand(int source, List<object> args, string rawCommand)
    {
        this.SetDutyStatus(source, FDutyStatus.OffDuty);
    }

    private void SetDutyStatus(int source, FDutyStatus status)
    {
        if (source <= 0)
        {
            return;
        }

        var player = FPlayer.FromNetId(source);
        var underlyingPlayer = player.GetUnderlyingPlayer();
        if (player.Department() is null)
        {
            underlyingPlayer.TriggerEvent("chat:addMessage", new
            {
                color = new[] { 255, 80, 80 },
                args = new[] { "FivePD", "Join a department before changing your duty status." },
            });
            return;
        }

        player.DutyStatus.Value = status;
        var message = status == FDutyStatus.OnDuty
            ? "You are now on duty (10-8)."
            : "You are now off duty (10-7).";
        underlyingPlayer.TriggerEvent("chat:addMessage", new
        {
            color = new[] { 0, 150, 255 },
            args = new[] { "FivePD", message },
        });
    }

    private void OnCommand(int source, List<object> args, string rawCommand)
    {
        if (args.Count == 0)
        {
            return;
        }

        var commandName = (string)args[0];
        var subcommandName = args.Count > 1 ? (string)args[1] : string.Empty;

        var command = this._commands.FirstOrDefault(command => command.Name == commandName);
        if (command is null)
        {
            return;
        }

        var shouldInvokeMainCommand = true;
        if (command.Subcommands.Count > 0 && !string.IsNullOrEmpty(subcommandName))
        {
            var subcommand = command.Subcommands.FirstOrDefault(subcommand => subcommand.Name == subcommandName);
            if (subcommand != null)
            {
                shouldInvokeMainCommand = false;
                args.RemoveRange(0, 2);
                var canBeInvoked = subcommand.CanBeInvoked is null || subcommand.CanBeInvoked();
                if (canBeInvoked)
                {
                    subcommand.Function?.Invoke(source, args);
                }
            }
        }

        if (shouldInvokeMainCommand)
        {
            args.RemoveAt(0);
            var canBeInvoked = command.CanBeInvoked is null || command.CanBeInvoked();
            if (canBeInvoked)
            {
                command.Function?.Invoke(source, args);
            }
        }
    }
}