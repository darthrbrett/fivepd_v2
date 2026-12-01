import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from "@angular/router";
import { PedHistoryService } from "@services/ped-history/ped-history.service";
import { takeUntilDestroyed } from "@angular/core/rxjs-interop";
import { PedLicense, PedLicenseStatus, VariableDataAttribute } from "@models";
import { BehaviorSubject, combineLatest, filter, map, of, switchMap, tap } from "rxjs";
import { CoreSetId, FGender, PedLicenseType, SetId } from "@enums";
import { Store } from "@ngrx/store";
import { GlobalState } from "@store";
import { TranslatePipe } from '../../../../pipes/translate.pipe';
import { IconComponent } from '../../../../components/icon/icon.component';
import { AsyncPipe, DatePipe } from '@angular/common';
import { ContainerComponent } from '../../../../components/container/container.component';
import { PageHeaderComponent } from '../../../../components/page-header/page-header.component';
import { AppActions } from "@store/app.actions";
import { mapCoreAttributesToFields } from "@helpers";
import { ModalService } from "@services/modals/modal/modal.service";
import { ModalFormService } from "@services/modals/modal-form/modal-form.service";
import { EntityViewComponent } from "./_components/entity-view.component";
import { parseId } from "../../../../helpers/parse-id";
import { VariableDataService } from "@services/variable-data/variable-data.service";
import { Tab, TabsComponent } from "../../../../components/tabs/tabs.component";
import { TabComponent } from "../../../../components/tabs/tab/tab.component";
import { CoreAttributes } from "../../../../helpers/core-attributes";

@Component({
  selector: 'app-citizen-database-id',
  templateUrl: './citizen-database-id.component.html',
  styleUrls: ['./citizen-database-id.component.sass'],
  imports: [PageHeaderComponent, ContainerComponent, IconComponent, DatePipe, TranslatePipe, EntityViewComponent, AsyncPipe, RouterLink, TabsComponent, TabComponent, TabComponent]
})
export class CitizenDatabaseIdComponent {

  private readonly _activatedRoute = inject(ActivatedRoute);
  private readonly _pedHistoryService = inject(PedHistoryService);
  private readonly _store = inject<Store<GlobalState>>(Store<GlobalState>);
  private readonly _variableDataService = inject(VariableDataService);
  private readonly _modalService = inject(ModalService);
  private readonly _modalFormService = inject(ModalFormService);

  protected readonly CoreSetId = CoreSetId;
  protected readonly FGender = FGender;
  protected readonly PedLicenseStatus = PedLicenseStatus;

  readonly tabs: Tab[] = [
    {
      label: 'LABEL.TICKET.PLURAL',
      disabled: () => false,
      routerLink: '',
    },
    {
      label: 'LABEL.WARNING.PLURAL',
      disabled: () => false,
      routerLink: '',
    },
    {
      label: 'LABEL.ARREST_REPORT.PLURAL',
      disabled: () => false,
      routerLink: '',
    },
  ];

  readonly id$ = new BehaviorSubject<number>(0);
  readonly ped$ = this._activatedRoute.params
    .pipe(
      takeUntilDestroyed(),
      map(params => parseId(params['id'])),
      tap(id => this.id$.next(id)),
      switchMap(id => this._pedHistoryService.get(id)),
      tap(pedHistory => this._store.dispatch(AppActions.addPedToRecentlyViewed({ped: pedHistory}))),
    );

  readonly ticketsRefresh$ = new BehaviorSubject<void>(undefined);
  readonly tickets$ = combineLatest([
    this.id$,
    this.ticketsRefresh$,
  ]).pipe(
    switchMap(([id]) => this._variableDataService.getEntities(CoreSetId.PedTicket, {PedHistoryId: id})),
    map(entities => entities.map(x => this._variableDataService.mapEntityValues({
      entity: x,
      attributes: this._variableDataService.getSetAttributes(CoreSetId.PedTicket)
        .filter(attribute => attribute.Name !== 'CitationId')
        .map(attribute => attribute.Name === 'Fine'
          ? {...attribute, Label: 'Base scheduled fine ($)'}
          : attribute),
    }))),
  );

  readonly warningsRefresh$ = new BehaviorSubject<void>(undefined);
  readonly warnings$ = combineLatest([
    this.id$,
    this.warningsRefresh$,
  ]).pipe(
    switchMap(([id]) => this._variableDataService.getEntities(CoreSetId.PedWarning, {PedHistoryId: id})),
    map(entities => entities.map(x => this._variableDataService.mapEntityValues({
      entity: x,
      attributes: this._variableDataService.getSetAttributes(CoreSetId.PedWarning),
    }))),
  );

  readonly arrestReports$ = this.id$.pipe(
    switchMap(id => this._variableDataService.getEntities(CoreSetId.ArrestReport, {PedHistoryIds: [id]})),
    map(entities => entities.map(x => this._variableDataService.mapEntityValues({
      entity: x,
      attributes: this._variableDataService.getSetAttributes(CoreSetId.ArrestReport)
        .filter(attribute => attribute.Name !== 'ChargeId'),
    }))),
  );

  licenseTypeI18nKey(licenseType: PedLicenseType): string {
    switch (licenseType) {
      case PedLicenseType.Driving:
        return 'Driving';
      case PedLicenseType.Fishing:
        return 'Fishing';
      case PedLicenseType.Hunting:
        return 'Hunting';
      case PedLicenseType.Ccw:
        return 'Ccw';
    }
  }

  join(array: any[] = []): string {
    return array.join(', ');
  }

  getLicenseStatusLabel(license: PedLicense): string {
    switch (license.Status) {
      case PedLicenseStatus.Valid:
        return 'LABEL.VALID';
      case PedLicenseStatus.Expired:
        return 'LABEL.EXPIRED';
      case PedLicenseStatus.Suspended:
        return 'LABEL.SUSPENDED';
      case PedLicenseStatus.Revoked:
        return 'LABEL.REVOKED';
    }
  }

  private getFormAttributes(setId: SetId, attributes: VariableDataAttribute[]): VariableDataAttribute[] {
    if (setId !== CoreSetId.PedTicket && setId !== CoreSetId.ArrestReport) {
      return attributes;
    }

    const legacyAttribute = setId === CoreSetId.PedTicket ? 'CitationId' : 'ChargeId';
    const readonlyAttributes = setId === CoreSetId.PedTicket
      ? ['Offense', 'Fine', 'Surcharge', 'CourtCosts', 'TotalFine']
      : ['TotalFine', 'JailTimeMinutes'];

    return attributes
      .filter(attribute => attribute.Name !== legacyAttribute)
      .map(attribute => readonlyAttributes.includes(attribute.Name)
        ? {
          ...attribute,
          Readonly: true,
          ...(setId === CoreSetId.PedTicket ? {Hidden: true} : {}),
        }
        : attribute);
  }

  private withCatalogValues(setId: SetId, values: Record<string, any>): Record<string, any> {
    if (setId !== CoreSetId.PedTicket && setId !== CoreSetId.ArrestReport) {
      return values;
    }

    const attributes = this._variableDataService.getSetAttributes(setId) ?? [];
    const catalogName = setId === CoreSetId.PedTicket ? 'CitationIds' : 'ChargeIds';
    const options = attributes.find(attribute => attribute.Name === catalogName)?.Options?.Items ?? {};
    const selectedIds = Array.isArray(values[catalogName]) ? values[catalogName] as number[] : [];
    const selectedLabels = selectedIds
      .map(id => options[id])
      .filter((label): label is string => typeof label === 'string');

    if (setId === CoreSetId.PedTicket) {
      const citationDetails = selectedLabels
        .map(label => {
          const match = label.match(/\(\$(\d+);\s*(\d+(?:\.\d+)?)%;\s*\$(\d+(?:\.\d+)?) court cost\)/);
          return match
            ? {fine: Number(match[1]), surchargePercent: Number(match[2]), courtCost: Number(match[3])}
            : null;
        })
        .filter((item): item is {fine: number; surchargePercent: number; courtCost: number} => item !== null);
      const baseFine = citationDetails.reduce((total, item) => total + item.fine, 0);
      const surchargePercent = citationDetails[0]?.surchargePercent ?? 15;
      const courtCost = citationDetails.length ? citationDetails[0].courtCost : 0;
      const surcharge = Math.round((baseFine * surchargePercent / 100) * 100) / 100;
      const totalFine = baseFine + surcharge + courtCost;
      const currency = (amount: number) => `$${amount.toFixed(2)}`;

      return {
        ...values,
        Offense: selectedLabels.map(label => label.replace(/\s*\(\$\d+;.*\)$/, '')).join('; '),
        Fine: baseFine,
        Surcharge: currency(surcharge),
        CourtCosts: currency(courtCost),
        TotalFine: currency(totalFine),
      };
    }

    const totals = selectedLabels.reduce((result, label) => {
      const match = label.match(/\(\$(\d+),\s*(\d+)\s*min\)/);
      if (match) {
        result.fine += Number(match[1]);
        result.jailTime += Number(match[2]);
      }

      return result;
    }, {fine: 0, jailTime: 0});

    return {
      ...values,
      TotalFine: totals.fine,
      JailTimeMinutes: totals.jailTime,
    };
  }

  tryCreateVariableDataEntity(setId: SetId): void {
    of(this._variableDataService.getSetAttributes(setId))
      .pipe(
        switchMap(attributes => {
          if (attributes) {
            return of(attributes);
          }

          return this._variableDataService.updateSetAttributes(setId);
        }),
        switchMap(attributes => {
          return this._modalFormService.open({
            title: 'ACTION.CREATE.TITLE',
            buttons: {
              submit: {variant: 'primary', label: 'ACTION.CREATE.TITLE'},
            },
            fields: (_, _2, coreAttributeDropdownItems) => {
              const entity = setId === CoreSetId.ArrestReport
                ? {[CoreAttributes.PedHistoryIds]: [this.id$.value]}
                : {[CoreAttributes.PedHistoryId]: this.id$.value};
              return mapCoreAttributesToFields({
                attributes: this.getFormAttributes(setId, attributes),
                coreAttributeDropdownItems,
                entity: entity as any
              });
            },
          }).result.pipe(res => {
            return res;
          })
        }),
        filter(res => res.success),
        switchMap(res => {
          return this._variableDataService.addEntity(setId, this.withCatalogValues(setId, res.value));
        }),
        this._modalService.handleResponse()
      )
      .subscribe(() => {
        if (setId === CoreSetId.PedTicket) {
          this.ticketsRefresh$.next();
        }
        if (setId === CoreSetId.PedWarning) {
          this.warningsRefresh$.next();
        }
      });
  }
}
