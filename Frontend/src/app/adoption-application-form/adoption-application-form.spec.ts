import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AdoptionApplicationForm } from './adoption-application-form';

describe('AdoptionApplicationForm', () => {
  let component: AdoptionApplicationForm;
  let fixture: ComponentFixture<AdoptionApplicationForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdoptionApplicationForm],
    }).compileComponents();

    fixture = TestBed.createComponent(AdoptionApplicationForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
