import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FosterListingForm } from './foster-listing-form';

describe('FosterListingForm', () => {
  let component: FosterListingForm;
  let fixture: ComponentFixture<FosterListingForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FosterListingForm],
    }).compileComponents();

    fixture = TestBed.createComponent(FosterListingForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
