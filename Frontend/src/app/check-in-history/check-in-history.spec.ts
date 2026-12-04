import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CheckInHistory } from './check-in-history';

describe('CheckInHistory', () => {
  let component: CheckInHistory;
  let fixture: ComponentFixture<CheckInHistory>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CheckInHistory],
    }).compileComponents();

    fixture = TestBed.createComponent(CheckInHistory);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
