import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CheckInForm } from './check-in-form';

describe('CheckInForm', () => {
  let component: CheckInForm;
  let fixture: ComponentFixture<CheckInForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CheckInForm],
    }).compileComponents();

    fixture = TestBed.createComponent(CheckInForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
