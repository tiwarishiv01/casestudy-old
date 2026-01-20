import { Component, OnInit } from '@angular/core';
import { GuestService, Guest } from './guest.service';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { NgFor, NgIf } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-guest',
  standalone: true,
  imports: [ReactiveFormsModule, FormsModule, NgFor, NgIf],
  templateUrl: './guest.component.html',
  styleUrls: ['./guest.component.css']
})
export class GuestComponent implements OnInit {
  guests: Guest[] = [];
  selectedGuest: Guest | null = null;
  guestForm: FormGroup;
  isEdit = false;
  error: string | null = null;
  loading = false;
  guestToDelete: Guest | null = null;
  searchName = '';
  searchResult: Guest | null = null;

  constructor(private guestService: GuestService, private fb: FormBuilder) {
    this.guestForm = this.fb.group({
      name: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      phone: ['', Validators.required],
      address: ['', Validators.required],
      gender: ['', Validators.required]
    });
  }

  ngOnInit() {
    this.getGuests();
  }

  getGuests() {
    this.loading = true;
    this.guestService.getAll().subscribe({
      next: guests => { this.guests = guests; this.loading = false; },
      error: err => { this.error = 'Failed to load guests.'; this.loading = false; }
    });
  }

  selectGuest(guest: Guest) {
    this.selectedGuest = guest;
    this.isEdit = true;
    this.guestForm.patchValue(guest);
  }

  clearForm() {
    this.selectedGuest = null;
    this.isEdit = false;
    this.guestForm.reset();
    this.error = null;
  }

  submit() {
    if (this.guestForm.invalid) return;
    this.loading = true;
    const guestData = this.guestForm.value;
    if (this.isEdit && this.selectedGuest) {
      this.guestService.update(this.selectedGuest.id, guestData).subscribe({
        next: updated => { this.getGuests(); this.clearForm(); this.loading = false; },
        error: err => { this.error = 'Update failed.'; this.loading = false; }
      });
    } else {
      this.guestService.add(guestData).subscribe({
        next: added => { this.getGuests(); this.clearForm(); this.loading = false; },
        error: err => { this.error = 'Add failed.'; this.loading = false; }
      });
    }
  }

  confirmDelete() {
    if (this.guestToDelete) {
      this.deleteGuest(this.guestToDelete);
    }
  }

  deleteGuest(guest: Guest) {
    this.loading = true;
    this.guestService.delete(guest.id).subscribe({
      next: () => { this.getGuests(); this.clearForm(); this.loading = false; this.guestToDelete = null; },
      error: err => {
        if (err.status === 500) {
          this.error = 'Cannot delete guest: guest has existing reservations.';
        } else {
          this.error = err?.error?.errors?.[0] || 'Delete failed.';
        }
        this.loading = false;
        this.guestToDelete = null;
      }
    });
  }

  searchGuest() {
    if (!this.searchName.trim()) return;
    this.loading = true;
    this.guestService.getByName(this.searchName.trim()).subscribe({
      next: guest => { this.searchResult = guest; this.loading = false; },
      error: err => { this.error = 'Guest not found.'; this.searchResult = null; this.loading = false; }
    });
  }

  clearSearch() {
    this.searchName = '';
    this.searchResult = null;
    this.error = null;
  }
}
