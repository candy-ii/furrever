import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { AuthApi } from '../auth-api';
import { ProfileDropdown } from './profile-dropdown';

describe('ProfileDropdown', () => {
  let component: ProfileDropdown;
  let fixture: ComponentFixture<ProfileDropdown>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProfileDropdown],
      // a fake backend and an empty router, so that the box can be built without the real ones
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(ProfileDropdown);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should show the profile when the name is clicked, and close when something else is', async () => {
    const page = fixture.nativeElement as HTMLElement;

    const backend = TestBed.inject(HttpTestingController);

    // the profile loads as soon as it is known who is logged in, and again when the box opens
    const user = { id: 1, email: 'test@email.com', firstName: 'Alex', lastName: 'Rivera', isAdmin: false };
    TestBed.inject(AuthApi).currentUser.set(user);
    fixture.detectChanges();
    backend.expectOne('/api/profile').flush({ ...user, animalTypes: [] });

    page.querySelector<HTMLElement>('.toggle')!.click();
    backend.expectOne('/api/profile').flush({ ...user, animalTypes: [] });
    await fixture.whenStable();
    expect(page.querySelector('.box')?.textContent).toContain('Alex Rivera');

    document.body.click();
    await fixture.whenStable();
    expect(page.querySelector('.box')).toBeNull();
  });
});
