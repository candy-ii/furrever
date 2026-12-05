import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { EditProfileForm } from './edit-profile-form';

describe('EditProfileForm', () => {
  let component: EditProfileForm;
  let fixture: ComponentFixture<EditProfileForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EditProfileForm],
      // a fake backend and an empty router, so that the page can be built without the real ones
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(EditProfileForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
