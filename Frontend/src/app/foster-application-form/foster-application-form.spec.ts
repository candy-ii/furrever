import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FosterApplicationForm } from './foster-application-form';

describe('FosterApplicationForm', () => {
  let component: FosterApplicationForm;
  let fixture: ComponentFixture<FosterApplicationForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FosterApplicationForm],
    }).compileComponents();

    fixture = TestBed.createComponent(FosterApplicationForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
