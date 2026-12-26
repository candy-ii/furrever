import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AdoptionListingForm } from './adoption-listing-form';

describe('AdoptionListingForm', () => {
  let component: AdoptionListingForm;
  let fixture: ComponentFixture<AdoptionListingForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdoptionListingForm],
    }).compileComponents();

    fixture = TestBed.createComponent(AdoptionListingForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
