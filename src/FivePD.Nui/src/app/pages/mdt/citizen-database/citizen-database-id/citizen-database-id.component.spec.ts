import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CitizenDatabaseIdComponent } from './citizen-database-id.component';
import { CoreSetId } from '@enums';
import { AttributeDataType } from '@models';
import { TestHelperModule } from "../../../../../test-helpers/test-helper.module";
import { RouterTestingModule } from "@angular/router/testing";

describe('CitizenDatabaseIdComponent', () => {
  let component: CitizenDatabaseIdComponent;
  let fixture: ComponentFixture<CitizenDatabaseIdComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        CitizenDatabaseIdComponent,
        RouterTestingModule,
        TestHelperModule.builder()
          .withStore()
          .withTranslatePipe()
          .withLocalizationService()
          .build()
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CitizenDatabaseIdComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('calculates the Iowa base fine, surcharge, court cost, and total', () => {
    const variableDataService = (component as any)['_variableDataService'];
    jest.spyOn(variableDataService, 'getSetAttributes').mockReturnValue([
      {
        Id: 1,
        Name: 'CitationIds',
        DataType: AttributeDataType.IntegerList,
        Required: true,
        AddonId: 'FivePD',
        Options: {
          Items: {
            101: 'Iowa Code §321.285 - Speeding 1-5 MPH Over ($30; 15%; $55 court cost)',
            102: 'Iowa Code §321.285 - Speeding 6-10 MPH Over ($55; 15%; $55 court cost)',
          },
        },
      },
    ]);

    const result = (component as any).withCatalogValues(CoreSetId.PedTicket, {
      CitationIds: [101, 102],
    });

    expect(result.Fine).toBe(85);
    expect(result.Surcharge).toBe('$12.75');
    expect(result.CourtCosts).toBe('$55.00');
    expect(result.TotalFine).toBe('$152.75');
    expect(result.Offense).toContain('Speeding 1-5 MPH Over');
  });
});
