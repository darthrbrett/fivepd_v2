import { Injectable } from '@angular/core';
import { LocalizationChangeEvent } from '@models';
import { HttpBackend, HttpClient } from '@angular/common/http';
import { EventService } from '@services/event/event.service';
import getKeyFromObjectPath from 'lodash-es/get';
import { replaceParams } from '@helpers';

@Injectable({
  providedIn: 'root'
})
export class LocalizationService {

  _localization: object = {};
  private readonly _staticHttp: HttpClient;

  constructor(
    private _http: HttpClient,
    private _event: EventService,
    backend: HttpBackend,
  ) {
    // Bypass the FiveM callback interceptor for this bundled NUI asset.
    this._staticHttp = new HttpClient(backend);

    this._event.onEvent<LocalizationChangeEvent>('fivepd:player:localizationChange').subscribe(localization => {
      this.set(localization.Data);
    });
  }

  get(): object {
    return this._localization;
  }

  load(): void {
    // Load a local English fallback first so the MDT can always render labels,
    // even if the server localization callback or event handoff fails.
    this._staticHttp.get<object>('assets/localizations/en-US.json').subscribe({
      next: fallback => {
        this._localization = fallback;
        this._http.post('fivepd:localization:getLocalizationFromNui', {}).subscribe(res => {
          this.set(res);
        });
      },
      error: error => {
        console.error('[FivePD] Failed to load bundled English localization.', error);
        this._http.post('fivepd:localization:getLocalizationFromNui', {}).subscribe(res => {
          this.set(res);
        });
      }
    });
  }

  getAvailableLocalizations() {
    return this._http.post<Record<string, string>>('fivepd:localization:getAvailableLocalizations', {});
  }

  translate(path: string, params: Record<string, string> = {}, boldParams: boolean = true): string {
    const translation = getKeyFromObjectPath(this._localization, path, path);
    for (const [key, value] of Object.entries(params ?? {})) {
      params[key] = this.translate(value, {}, false);
    }

    return replaceParams(translation, params, boldParams);
  }

  private set(localization: object | string): void {
    let parsed: object;

    try {
      parsed = typeof localization === 'string' ? JSON.parse(localization) : localization;
    } catch (error) {
      console.error('[FivePD] Server localization payload was not valid JSON.', error);
      return;
    }

    // Reject the old flattened key/value format. The NUI translate pipe
    // resolves nested paths (LABEL.DASHBOARD.TITLE), so accepting a flat
    // object silently displays the raw keys everywhere.
    const dashboardTitle = getKeyFromObjectPath(parsed as Record<string, unknown>, 'LABEL.DASHBOARD.TITLE');
    if (typeof dashboardTitle !== 'string' || !dashboardTitle.trim()) {
      console.warn('[FivePD] Ignoring localization payload with an unsupported structure; using bundled English.');
      return;
    }

    this._localization = {
      ...this._localization,
      ...parsed,
    };
  }
}
