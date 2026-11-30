using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Dynamic;
using System.IO;
using System.Linq;
using CitizenFX.Core;
using FivePD.Common;
using FivePD.Common.Extensions;
using FivePD.Server.Attributes;
using FivePD.Server.Extensions;
using FivePD.Server.Interfaces;
using FivePD.Server.Interfaces.Lifecycle;
using FivePD.Server.Models.Requests;
using Newtonsoft.Json;
using Serilog;
using Cfx = CitizenFX.Core.Native;

namespace FivePD.Server.Services;

/// <inheritdoc cref="FivePD.Server.Interfaces.ILocalizationService" />
[Obfuscate]
public class LocalizationService : ILocalizationService, IOnInit
{
    private readonly EventHandlerDictionary _eventHandlerDictionary;
    private readonly INetworkEventService _networkEventService;
    private readonly IPlayerHandlerService _playerHandlerService;
    private readonly IConfigService _configService;
    private readonly ILogger _logger;
    private readonly PlayerList _playerList;

    private readonly Dictionary<string, string> _localizationCache = new();
    private readonly Dictionary<string, string> _availableLocalizations = new();

    /// <summary>Initializes a new instance of the <see cref="LocalizationService"/> class.</summary>
    /// <param name="eventHandlerDictionary">The <see cref="EventHandlerDictionary"/> to use.</param>
    /// /// <param name="networkEventService">The <see cref="INetworkEventService"/> to use.</param>
    /// <param name="playerHandlerService">The <see cref="IPlayerHandlerService"/> to use.</param>
    /// <param name="configService">The <see cref="IConfigService"/> to use.</param>
    /// <param name="logger">The <see cref="ILogger"/> to use.</param>
    /// <param name="playerList">The <see cref="PlayerList"/> to use.</param>
    public LocalizationService(
        EventHandlerDictionary eventHandlerDictionary,
        INetworkEventService networkEventService,
        IPlayerHandlerService playerHandlerService,
        IConfigService configService,
        ILogger logger,
        PlayerList playerList)
    {
        this._eventHandlerDictionary = eventHandlerDictionary;
        this._networkEventService = networkEventService;
        this._playerHandlerService = playerHandlerService;
        this._configService = configService;
        this._logger = logger;
        this._playerList = playerList;
    }

    /// <inheritdoc />
    public ReadOnlyDictionary<string, string> AvailableLocalizations => new(this._availableLocalizations);

    /// <inheritdoc/>
    void IOnInit.OnInit()
    {
        this.LoadLocalizations();

        this._eventHandlerDictionary[Events.Localization.GetDefaultOrPreferred] += this.OnGetDefaultOrPreferred;
    }

    /// <inheritdoc />
    public string GetLocalization(string key)
    {
        return this._localizationCache.TryGetValue(key, out var localization) ? localization : null;
    }

    private void OnGetDefaultOrPreferred([FromSource] Player player, string guid)
    {
        string locale;

        var user = this._playerHandlerService.FindUserOfPlayer(player);
        if (user is null || string.IsNullOrEmpty(user.PreferredLanguage))
        {
            locale = this._configService.GeneralConfig.DefaultLanguage;
        }
        else
        {
            locale = user.PreferredLanguage;
        }

        var localization = this.GetLocalization(locale)
            ?? this.GetLocalization(this._configService.GeneralConfig.DefaultLanguage)
            ?? this.GetLocalization("en-US");

        if (localization is null)
        {
            this._logger.Warning("No usable localization was found for player {Player}. Check the resource Localizations folder.", player.Name);
        }

        this._networkEventService.TriggerEvent(player, guid, localization);
    }

    [UIEvent(Events.Localization.GetAvailableLocalizations)]
    private void OnGetAvailableLocalizations([FromSource] Player player, string guid, string serializedRequest)
    {
        this._networkEventService.TriggerEventSerialized(player, guid, this._availableLocalizations);
    }

    private void LoadLocalizations()
    {
        var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Localizations");

        try
        {
            if (Directory.Exists(path))
            {
                foreach (var file in Directory.GetFiles(path, "*.json"))
                {
                    var fileName = Path.GetFileName(file);
                    var locale = Path.GetFileNameWithoutExtension(file);
                    this.CacheLocalization(locale, File.ReadAllText(file));
                }
            }
            else
            {
                this._logger.Warning("Localization directory was not found at {Path}. Trying resource-file fallback.", path);
            }
        }
        catch (Exception e)
        {
            this._logger.Warning("Could not enumerate localization files at {Path}: {Error}", path, e);
        }

        // Resource-file loading is relative to the FiveM resource and remains reliable
        // when the runtime's AppDomain base directory differs from the resource root.
        var defaultLanguage = this._configService.GeneralConfig.DefaultLanguage;
        this.EnsureLocalizationLoaded(defaultLanguage);
        this.EnsureLocalizationLoaded("en-US");

        if (this._localizationCache.Count == 0)
        {
            this._logger.Error("No localization files could be loaded. Verify that Localizations/en-US.json is included in the FiveM resource.");
            return;
        }

        this._logger.Information("Loaded {LocalizationCount} localization file(s): {Localizations}",
            this._localizationCache.Count,
            string.Join(", ", this._localizationCache.Keys));

        this.UpdateLocalizationForPlayers();
    }

    private void EnsureLocalizationLoaded(string locale)
    {
        if (string.IsNullOrWhiteSpace(locale) || this._localizationCache.ContainsKey(locale))
        {
            return;
        }

        try
        {
            var content = Cfx.API.LoadResourceFile(Cfx.API.GetCurrentResourceName(), $"Localizations/{locale}.json");
            if (!string.IsNullOrWhiteSpace(content))
            {
                this.CacheLocalization(locale, content);
            }
        }
        catch (Exception e)
        {
            this._logger.Warning("Could not load localization {Locale} through the resource API: {Error}", locale, e);
        }
    }

    private void CacheLocalization(string locale, string serializedLocalization)
    {
        if (string.IsNullOrWhiteSpace(serializedLocalization))
        {
            return;
        }

        try
        {
            var deserializeLocalization = JsonConvert.DeserializeObject(serializedLocalization);
            var title = deserializeLocalization.GetValueByPath("TITLE");
            if (title is null)
            {
                this._logger.Warning("Localization {Locale} does not contain a TITLE value and was skipped.", locale);
                return;
            }

            this._availableLocalizations[locale] = title.ToString();
            this._localizationCache[locale] = serializedLocalization;
        }
        catch (Exception e)
        {
            this._logger.Warning("Could not parse localization {Locale}: {Error}", locale, e);
        }
    }

    private void UpdateLocalizationForPlayers()
    {
        foreach (var player in this._playerList)
        {
            var user = this._playerHandlerService.FindUserOfPlayer(player);
            if (user is null)
            {
                continue;
            }

            var localization = this.GetLocalization(user.PreferredLanguage)
                ?? this.GetLocalization(this._configService.GeneralConfig.DefaultLanguage)
                ?? this.GetLocalization("en-US");

            if (localization is not null)
            {
                player.TriggerEvent(Events.UI.Player.LocalizationChange, localization);
            }
        }
    }
}