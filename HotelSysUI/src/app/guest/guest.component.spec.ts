import { ComponentFixture, TestBed } from '@angular/core/testing';
import { GuestComponent } from './guest.component';
import { GuestService } from './guest.service';
import { FormBuilder } from '@angular/forms';
import { of, throwError } from 'rxjs';

// Mock GuestService
class MockGuestService {
  getAll = jasmine.createSpy().and.returnValue(of([]));
  add = jasmine.createSpy().and.returnValue(of({}));
  update = jasmine.createSpy().and.returnValue(of({}));
  delete = jasmine.createSpy().and.returnValue(of({}));
  getByName = jasmine.createSpy().and.returnValue(of({}));
}

describe('GuestComponent', () => {
  let component: GuestComponent;
  let fixture: ComponentFixture<GuestComponent>;
  let guestService: MockGuestService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GuestComponent],
      providers: [
        FormBuilder,
        { provide: GuestService, useClass: MockGuestService }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(GuestComponent);
    component = fixture.componentInstance;
    guestService = TestBed.inject(GuestService) as any;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load guests on init', () => {
    const guests = [{ id: 1, name: 'John', email: '', phone: '', address: '', gender: '' }];
    guestService.getAll.and.returnValue(of(guests));
    component.getGuests();
    expect(component.guests).toEqual(guests);
    expect(component.loading).toBeFalse();
  });

  it('should handle error when loading guests', () => {
    guestService.getAll.and.returnValue(throwError(() => new Error('fail')));
    component.getGuests();
    expect(component.error).toBe('Failed to load guests.');
    expect(component.loading).toBeFalse();
  });
});
