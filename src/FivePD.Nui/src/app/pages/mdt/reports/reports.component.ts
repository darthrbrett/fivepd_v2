import { Component, OnInit } from '@angular/core';
import {
  Button,
  Collation,
  Column,
  DropdownItem,
  MappedVariableDataEntity,
  Page,
  SimplePedHistory,
  User,
  VariableDataAttribute
} from '@models';
import { filter, map, switchMap } from 'rxjs';
import { ATTRIBUTES, ENTITY } from '../../../components/modal/modal-entity-view/entity-token';
import { LocalizationService } from '@services/localization/localization.service';
import { CoreSetId, FGender } from '@enums';
import { Store } from '@ngrx/store';
import { ModalEntityViewComponent } from '../../../components/modal/modal-entity-view/modal-entity-view.component';
import { ModalConfirmService } from '@services/modals/modal-confirm/modal-confirm.service';
import { GlobalState } from '@store';
import { formatDate, mapCoreAttributesToFields, mapAttributesToGridColumns } from '@helpers';
import { ValueResolver } from '@services/modals/modal-form/modal-form-value-resolver';
import { ModalFormService } from '@services/modals/modal-form/modal-form.service';
import { ModalService } from '@services/modals/modal/modal.service';
import { UserRole, UserService } from '@services/user/user.service';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TranslatePipe } from '../../../pipes/translate.pipe';
import { GridComponent } from '../../../components/grid/grid.component';
import { PageHeaderComponent } from '../../../components/page-header/page-header.component';
import { VariableDataService } from "@services/variable-data/variable-data.service";
import { DataResolver } from "@services/modals/modal-form/modal-form-data-resolver";
import { PedHistoryService } from "@services/ped-history/ped-history.service";
import { IncidentHistoryService } from "@services/incident-history/incident-history.service";

@Component({
  selector: 'app-reports',
  templateUrl: './reports.component.html',
  styleUrls: ['./reports.component.sass'],
  imports: [PageHeaderComponent, GridComponent, TranslatePipe]
})
export class ReportsComponent implements OnInit {

  user?: User;

  arrestReportButtons: Button[] = [
    {
      type: 'button',
      label: this._localization.translate('ACTION.CREATE.TITLE'),
      show: () => true,
      disabled: () => !this.user?.Department,
      tooltip: {
        enabled: () => !this.user?.Department,
        text: this._localization.translate('LABEL.ARREST_REPORT.CREATE.TOOLTIP'),
        placement: 'left',
      },
      onClick: () => this.modalFormService.open({
        title: 'ACTION.CREATE.TITLE',
        buttons: {
          submit: {variant: 'primary', label: 'ACTION.CREATE.TITLE'},
        },
        fields: (_, _2, coreAttributeDropdownItems) => mapCoreAttributesToFields({
          attributes: this.getArrestReportAttributes(),
          coreAttributeDropdownItems
        }),
      }).result
        .pipe(
          filter(res => res.success),
          switchMap(res => this._variableDataService.addEntity(CoreSetId.ArrestReport, this.withArrestTotals(res.value!))),
          this._modal.handleResponse()
        ).subscribe(() => this.getArrestReports())
    }
  ];
  arrestReportCollation: Collation = {
    Page: 1,
    Filters: {},
  };
  arrestReports?: Page<MappedVariableDataEntity>;
  arrestReportColumns: Column<MappedVariableDataEntity>[] = [];

  incidentReportButtons: Button[] = [
    {
      type: 'button',
      label: this._localization.translate('ACTION.CREATE.TITLE'),
      show: () => true,
      disabled: () => !this.user?.Department,
      tooltip: {
        enabled: () => !this.user?.Department,
        text: this._localization.translate('LABEL.ARREST_REPORT.CREATE.TOOLTIP'),
        placement: 'left',
      },
      onClick: () => this.modalFormService.open({
        title: 'ACTION.CREATE.TITLE',
        buttons: {
          submit: {variant: 'primary', label: 'ACTION.CREATE.TITLE'},
        },
        fields: (_, _2, coreAttributeDropdownItems) => mapCoreAttributesToFields({
          attributes: this._variableDataService.getSetAttributes(CoreSetId.IncidentReport),
          coreAttributeDropdownItems
        })
      }).result
        .pipe(
          filter(res => res.success),
          switchMap(res => this._variableDataService.addEntity(CoreSetId.IncidentReport, {
            ...res.value!,
          })),
          this._modal.handleResponse()
        ).subscribe(() => this.getIncidentReports())
    }
  ];
  incidentReportCollation: Collation = {
    Page: 1,
    Filters: {},
  };
  incidentReports?: Page<MappedVariableDataEntity>;
  incidentReportColumns: Column<MappedVariableDataEntity>[] = [];

  ticketCollation: Collation = {
    Page: 1,
    Filters: {},
  };
  tickets?: Page<MappedVariableDataEntity>;
  ticketColumns: Column<MappedVariableDataEntity>[] = [];

  constructor(
    private readonly store: Store<GlobalState>,
    private readonly _variableDataService: VariableDataService,
    private readonly _localization: LocalizationService,
    private readonly _modal: ModalService,
    private readonly modalFormService: ModalFormService,
    private readonly modalConfirmService: ModalConfirmService,
    private readonly _userService: UserService,
  ) {
    store.pipe(takeUntilDestroyed()).subscribe(state => {
      this.user = state.user.details.User;
    });
  }


  ngOnInit(): void {
    this.getArrestReports();
    this.getIncidentReports();
    this.getTickets();
  }

  private getArrestReportAttributes(): VariableDataAttribute[] {
    return this._variableDataService.getSetAttributes(CoreSetId.ArrestReport)
      .filter(attribute => attribute.Name !== 'ChargeId')
      .map(attribute => ['TotalFine', 'JailTimeMinutes'].includes(attribute.Name)
        ? {...attribute, Readonly: true}
        : attribute);
  }

  private withArrestTotals(values: Record<string, any>): Record<string, any> {
    const attributes = this._variableDataService.getSetAttributes(CoreSetId.ArrestReport);
    const options = attributes.find(attribute => attribute.Name === 'ChargeIds')?.Options?.Items ?? {};
    const selectedIds = Array.isArray(values['ChargeIds']) && values['ChargeIds'].length
      ? values['ChargeIds'] as number[]
      : (values['ChargeId'] ? [Number(values['ChargeId'])] : []);

    const totals = selectedIds.reduce((result, id) => {
      const label = options[id];
      const match = typeof label === 'string' ? label.match(/\(\$(\d+),\s*(\d+)\s*min\)/) : null;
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


  private escapePrintValue(value: unknown): string {
    return String(value ?? '-').replace(/[&<>"']/g, character => ({
      '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;',
    }[character]!));
  }

  private printReport(entity: MappedVariableDataEntity, title: string, prefix: string): void {
    const printWindow = window.open('', '_blank');
    if (!printWindow) {
      alert('Please allow pop-ups to print or save reports as PDF.');
      return;
    }

    this._variableDataService.getEntity(entity.SetId, entity.Id).subscribe({
      next: wrapper => {
        const hiddenLabels = new Set(wrapper.attributes
          .filter(attribute => attribute.Hidden || ['UserId', 'SubmitDate'].includes(attribute.Name))
          .map(attribute => attribute.Label));
        const values = this._variableDataService.mapEntityValues(wrapper)
          .filter(value => !hiddenLabels.has(value.name));
        const department = (wrapper.entity as any).Department?.Name
          ?? (this.user as any)?.Department?.Name ?? 'Department not specified';
        const officer = (wrapper.entity as any).User?.Name
          ?? (this.user as any)?.Name ?? 'Officer not specified';
        const reportNumber = `${prefix}-${new Date().getFullYear()}-${String(entity.Id).padStart(6, '0')}`;
        const rows = values.map(value => {
          const printable = Array.isArray(value.value)
            ? value.value.map(item => typeof item === 'string' ? item : item.label).join(', ')
            : value.value;
          return `<section class="field"><h3>${this.escapePrintValue(value.name)}</h3><div>${this.escapePrintValue(printable)}</div></section>`;
        }).join('');

        printWindow.document.open();
        printWindow.document.write(`<!doctype html><html lang="en"><head><meta charset="utf-8">
<title>${this.escapePrintValue(title)} ${reportNumber}</title>
<style>
@page{size:letter;margin:.65in}*{box-sizing:border-box}body{font:12px Arial,Helvetica,sans-serif;color:#18212b;margin:0}
.masthead{border-bottom:3px solid #24384b;padding-bottom:14px;margin-bottom:18px;display:flex;justify-content:space-between}
.brand{font-size:20px;font-weight:bold;letter-spacing:1px;text-transform:uppercase}.sub,.meta{color:#526273;margin-top:5px}
.stamp{text-align:right;font-size:10px;color:#526273}.stamp strong{display:block;color:#18212b;font-size:14px;margin:4px 0}
h1{font-size:19px;text-transform:uppercase;letter-spacing:.7px;margin:18px 0 4px}
.fields{display:grid;grid-template-columns:1fr 1fr;gap:10px 14px}.field{border:1px solid #cbd3dc;padding:9px;break-inside:avoid;min-height:48px}
.field h3{font-size:9px;text-transform:uppercase;letter-spacing:.7px;color:#526273;margin:0 0 6px}
.field div{white-space:pre-wrap;line-height:1.45;overflow-wrap:anywhere}
.field:nth-last-child(-n+4){grid-column:1/-1}
.signatures{display:grid;grid-template-columns:1fr 1fr;gap:40px;margin-top:44px;break-inside:avoid}
.signature{border-top:1px solid #24384b;padding-top:7px;color:#526273;font-size:10px}
.footer{border-top:1px solid #cbd3dc;margin-top:28px;padding-top:9px;color:#687786;font-size:9px;display:flex;justify-content:space-between}
@media screen{body{max-width:8.5in;margin:24px auto;padding:28px;box-shadow:0 2px 18px #0002}}
@media print{.no-print{display:none!important}}
</style></head><body>
<header class="masthead"><div><div class="brand">${this.escapePrintValue(department)}</div><div class="sub">Official law-enforcement records</div></div>
<div class="stamp">REPORT NUMBER<strong>${this.escapePrintValue(reportNumber)}</strong>CONFIDENTIAL • OFFICIAL USE</div></header>
<h1>${this.escapePrintValue(title)}</h1><div class="meta">Prepared by ${this.escapePrintValue(officer)} • Generated ${new Date().toLocaleString()}</div>
<div class="fields">${rows}</div>
<div class="signatures"><div class="signature">Reporting officer signature / date</div><div class="signature">Supervisor review / date</div></div>
<footer class="footer"><span>${this.escapePrintValue(department)} • Official record</span><span>${this.escapePrintValue(reportNumber)}</span></footer>
<div class="no-print" style="margin-top:24px"><button onclick="window.print()">Print / Save as PDF</button></div>
<script>window.addEventListener('load',()=>setTimeout(()=>window.print(),250));</script>
</body></html>`);
        printWindow.document.close();
      },
      error: () => printWindow.close(),
    });
  }

  getArrestReports(): void {
    this._variableDataService.getEntitiesPageable(CoreSetId.ArrestReport, this.arrestReportCollation).subscribe(wrapper => {
      this.arrestReports = wrapper.page;
      const reportAttributes = wrapper.attributes.filter(attribute => attribute.Name !== 'ChargeId');
      this.arrestReportColumns = mapAttributesToGridColumns(reportAttributes, [
        {
          index: 0,
          item: new Column<MappedVariableDataEntity>({
            header: 'LABEL.ID.SHORT.SINGULAR',
            valueResolver: item => item.Id.toString(),
          }),
        },
      ]);

      const chargeOptions = this._variableDataService.getSetAttributes(CoreSetId.ArrestReport)
        .find(attribute => attribute.Name === 'ChargeIds')?.Options?.Items ?? {};
      this.arrestReportColumns = this.arrestReportColumns.map(column => column.accessorKey === 'ChargeIds'
        ? new Column<MappedVariableDataEntity>({
          header: column.header,
          valueResolver: item => (Array.isArray((item as any).ChargeIds) ? (item as any).ChargeIds as number[] : [])
            .map(id => chargeOptions[id] ?? `Unknown (${id})`)
            .join('; '),
        })
        : column);
      this.arrestReportColumns.push(
        {
          header: 'Actions',
          show: () => true,
          actions: [
            {
              type: 'button',
              label: this._localization.translate('ACTION.VIEW.TITLE'),
              show: () => true,
              onClick: entity => {
                this._modal.open(ModalEntityViewComponent, {
                  title: 'LABEL.ARREST_REPORT.SINGULAR',
                  columns: 2,
                }, new Map().set(ENTITY, entity).set(ATTRIBUTES, reportAttributes))
                  .result
                  .pipe(this._modal.close())
                  .subscribe();

            {
              type: 'button',
              label: 'Print / PDF',
              show: () => true,
              onClick: entity => this.printReport(entity, 'Arrest Report', 'AR'),
            },              }
            },
            {
              type: 'button',
              label: this._localization.translate('ACTION.EDIT.TITLE'),
              show: () => this._userService.userIsDepartmentManagerOrAdmin(),
              onClick: entity => {
                this.modalFormService.open({
                    title: 'ACTION.EDIT.TITLE',
                    buttons: {
                      submit: {variant: 'primary', label: 'ACTION.SAVE.TITLE'},
                    },
                    columns: 2,
                    fields: (updatedEntity, _, coreAttributeDropdownItems) => mapCoreAttributesToFields({
                      attributes: this.getArrestReportAttributes(),
                      entity: updatedEntity,
                      coreAttributeDropdownItems
                    }),
                    valueResolver: new ValueResolver(entity, this._variableDataService.getEntity(entity.SetId, entity.Id), v => v.entity)
                  }
                ).result
                  .pipe(
                    filter(res => res.success),
                    switchMap(res => this._variableDataService.editEntity(CoreSetId.ArrestReport, entity.Id, {...entity, ...this.withArrestTotals({...entity, ...res.value!})})),
                    this._modal.handleResponse(),
                  )
                  .subscribe(() => this.getArrestReports());
              }
            },
            {
              type: 'button',
              label: this._localization.translate('ACTION.DELETE.TITLE'),
              show: () => this._userService.userIsDepartmentManagerOrAdmin(),
              onClick: item => {
                this.modalConfirmService.open({
                  title: 'LABEL.ARREST_REPORT.DELETE.TITLE',
                  description: this._localization.translate('LABEL.ARREST_REPORT.DELETE.DESCRIPTION'),
                  buttons: {
                    submit: {variant: 'danger', label: 'ACTION.DELETE.TITLE'},
                  },
                }).result
                  .pipe(
                    filter(res => res.success),
                    switchMap(() => this._variableDataService.deleteEntity(CoreSetId.ArrestReport, item.Id)),
                    this._modal.handleResponse()
                  ).subscribe(() => this.getArrestReports())
              }
            }
          ],
        }
      );
    });
  }

  onArrestReportCollationChange(collation: Collation): void {
    this.arrestReportCollation = collation;
    this.getArrestReports();
  }

  getIncidentReports(): void {
    this._variableDataService.getEntitiesPageable(CoreSetId.IncidentReport, this.incidentReportCollation).subscribe(wrapper => {
      this.incidentReports = wrapper.page;
      this.incidentReportColumns = mapAttributesToGridColumns(wrapper.attributes, [
        {
          index: 0,
          item: new Column<MappedVariableDataEntity>({
            header: 'LABEL.ID.SHORT.SINGULAR',
            valueResolver: item => item.Id.toString(),
          }),
        },
        // {
        //   index: 2,
        //   item: new Column<MappedVariableDataEntity>({
        //     header: 'Submitted by',
        //     valueResolver: item => item['User'] ? item['User']['Name'] : '',
        //   }),
        // },
      ]);
      this.incidentReportColumns.push(
        {
          header: 'Actions',
          show: () => true,
          actions: [
            {
              type: 'button',
              label: this._localization.translate('ACTION.VIEW.TITLE'),
              show: () => true,
              onClick: entity => {
                this._modal.open(ModalEntityViewComponent, {
                  title: 'LABEL.INCIDENT_REPORT.SINGULAR',
                }, new Map().set(ENTITY, entity).set(ATTRIBUTES, wrapper.attributes))
                  .result
                  .pipe(this._modal.close())
                  .subscribe();

            {
              type: 'button',
              label: 'Print / PDF',
              show: () => true,
              onClick: entity => this.printReport(entity, 'Incident Report', 'IR'),
            },              }
            },
            {
              type: 'button',
              label: this._localization.translate('ACTION.EDIT.TITLE'),
              show: () => this._userService.userIsDepartmentManagerOrAdmin(),
              onClick: entity => {
                this.modalFormService.open({
                    title: 'ACTION.EDIT.TITLE',
                    buttons: {
                      submit: {variant: 'primary', label: 'ACTION.SAVE.TITLE'},
                    },
                    fields: (updatedEntity, _, coreAttributeDropdownItems) => mapCoreAttributesToFields({
                      attributes: this._variableDataService.getSetAttributes(entity.SetId),
                      entity: updatedEntity,
                      coreAttributeDropdownItems
                    }),
                    valueResolver: new ValueResolver(entity, this._variableDataService.getEntity(entity.SetId, entity.Id), v => v.entity)
                  }
                ).result
                  .pipe(
                    filter(res => res.success),
                    switchMap(res => this._variableDataService.editEntity(CoreSetId.IncidentReport, entity.Id, {...entity, ...res.value!})),
                    this._modal.handleResponse(),
                  )
                  .subscribe(() => this.getIncidentReports());
              }
            },
            {
              type: 'button',
              label: this._localization.translate('ACTION.DELETE.TITLE'),
              show: () => this._userService.userIsDepartmentManagerOrAdmin(),
              onClick: item => {
                this.modalConfirmService.open({
                  title: 'LABEL.INCIDENT_REPORT.DELETE.TITLE',
                  description: this._localization.translate('LABEL.INCIDENT_REPORT.DELETE.DESCRIPTION'),
                  buttons: {
                    submit: {variant: 'danger', label: 'ACTION.DELETE.TITLE'},
                  },
                }).result
                  .pipe(
                    filter(res => res.success),
                    switchMap(() => this._variableDataService.deleteEntity(CoreSetId.IncidentReport, item.Id)),
                    this._modal.handleResponse()
                  ).subscribe(() => this.getIncidentReports())
              }
            }
          ],
        }
      );
    });
  }

  getTickets(): void {
    this._variableDataService.getEntitiesPageable(CoreSetId.PedTicket, this.ticketCollation).subscribe(wrapper => {
      this.tickets = wrapper.page;
      const ticketAttributes = wrapper.attributes
        .filter(attribute => attribute.Name !== 'CitationId')
        .map(attribute => attribute.Name === 'Fine'
          ? {...attribute, Label: 'Base scheduled fine ($)'}
          : attribute);
      this.ticketColumns = mapAttributesToGridColumns(ticketAttributes, [
        {
          index: 0,
          item: new Column<MappedVariableDataEntity>({
            header: 'LABEL.ID.SHORT.SINGULAR',
            valueResolver: item => item.Id.toString(),
          }),
        },
      ]);

      const citationOptions = this._variableDataService.getSetAttributes(CoreSetId.PedTicket)
        .find(attribute => attribute.Name === 'CitationIds')?.Options?.Items ?? {};
      this.ticketColumns = this.ticketColumns.map(column => column.accessorKey === 'CitationIds'
        ? new Column<MappedVariableDataEntity>({
          header: column.header,
          valueResolver: item => (Array.isArray((item as any).CitationIds) ? (item as any).CitationIds as number[] : [])
            .map(id => citationOptions[id] ?? 'Unknown (' + id + ')')
            .join('; '),
        })
        : column);

      this.ticketColumns.push({
        header: 'Actions',
        show: () => true,
        actions: [
          {
            type: 'button',
            label: this._localization.translate('ACTION.VIEW.TITLE'),
            show: () => true,
            onClick: entity => {
              this._modal.open(ModalEntityViewComponent, {
                title: 'LABEL.TICKET.SINGULAR',
                columns: 2,
              }, new Map().set(ENTITY, entity).set(ATTRIBUTES, ticketAttributes))
                .result
                .pipe(this._modal.close())
                .subscribe();

            {
              type: 'button',
              label: 'Print / PDF',
              show: () => true,
              onClick: entity => this.printReport(entity, 'Traffic Citation', 'TC'),
            },            }
          },
        ],
      });
    });
  }

  onTicketCollationChange(collation: Collation): void {
    this.ticketCollation = collation;
    this.getTickets();
  }
  onIncidentReportCollationChange(collation: Collation): void {
    this.incidentReportCollation = collation;
    this.getIncidentReports();
  }

}
