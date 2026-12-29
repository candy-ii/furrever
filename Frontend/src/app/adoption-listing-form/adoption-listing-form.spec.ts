import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { AdoptionListingForm } from './adoption-listing-form';

describe('AdoptionListingForm', () => {
  let component: AdoptionListingForm;
  let fixture: ComponentFixture<AdoptionListingForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdoptionListingForm],
      // a fake backend and an empty router, so that the form can be built without the real ones
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(AdoptionListingForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
