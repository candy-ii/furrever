import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { AdoptionApplicationForm } from './adoption-application-form';

describe('AdoptionApplicationForm', () => {
  let component: AdoptionApplicationForm;
  let fixture: ComponentFixture<AdoptionApplicationForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdoptionApplicationForm],
      // a fake backend and an empty router, so that the form can be built without the real ones
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(AdoptionApplicationForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
