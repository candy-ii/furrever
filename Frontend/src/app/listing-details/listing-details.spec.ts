import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { ListingDetails } from './listing-details';

describe('ListingDetails', () => {
  let component: ListingDetails;
  let fixture: ComponentFixture<ListingDetails>;

  beforeEach(async () => {
    // the fake browser that runs the tests can't open popups, so opening one does nothing here
    HTMLDialogElement.prototype.showModal = () => {};

    await TestBed.configureTestingModule({
      imports: [ListingDetails],
      // a fake backend and an empty router, so that the popup can be built without the real ones
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(ListingDetails);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
