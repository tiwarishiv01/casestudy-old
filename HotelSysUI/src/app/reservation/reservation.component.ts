import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { forkJoin } from 'rxjs';

import { ReservationService, Reservation, ReservationDisplay } from './reservation.service';
import { GuestService, Guest } from '../guest/guest.service';
import { RoomService, Room } from '../room/room.service';

@Component({
  selector: 'app-reservation',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule, 
    FormsModule
  ],
  templateUrl: './reservation.component.html',
  styleUrls: ['./reservation.component.css']
})
export class ReservationComponent implements OnInit {
  reservations: ReservationDisplay[] = [];
  guests: Guest[] = [];
  rooms: Room[] = [];
  selectedReservation: ReservationDisplay | null = null;
  reservationForm: FormGroup;
  isEdit = false;
  error: string | null = null;
  loading = false;
  reservationToDelete: ReservationDisplay | null = null;
  searchId = '';
  searchResult: ReservationDisplay | null = null;
  success: string | null = null;

  constructor(
    private reservationService: ReservationService,
    private guestService: GuestService,
    private roomService: RoomService,
    private fb: FormBuilder
  ) {
    this.reservationForm = this.fb.group({
      guestId: ['', Validators.required],
      roomId: ['', Validators.required],
      checkInDate: ['', Validators.required],
      checkOutDate: ['', Validators.required],
      status: ['', Validators.required]
    });
  }

  ngOnInit() {
    this.loadInitialData();
  }

  loadInitialData() {
    this.loading = true;
    forkJoin({
      reservations: this.reservationService.getAll(),
      guests: this.guestService.getAll(),
      rooms: this.roomService.getAll()
    }).subscribe({
      next: ({ reservations, guests, rooms }) => {
        this.guests = guests;
        this.rooms = rooms;
        this.reservations = this.populateDisplayData(reservations);
        this.loading = false;
      },
      error: err => {
        this.error = 'Failed to load data.';
        this.loading = false;
      }
    });
  }

  populateDisplayData(reservations: Reservation[]): ReservationDisplay[] {
    return reservations.map(reservation => ({
      ...reservation,
      guestName: this.guests.find(g => g.id === reservation.guestId)?.name || 'Unknown Guest',
      roomNumber: this.rooms.find(r => r.id === reservation.roomId)?.roomNumber || 'Unknown Room'
    }));
  }

  getReservations() {
    this.loading = true;
    this.reservationService.getAll().subscribe({
      next: reservations => {
        this.reservations = this.populateDisplayData(reservations);
        this.loading = false;
      },
      error: err => {
        this.error = 'Failed to load reservations.';
        this.loading = false;
      }
    });
  }

  selectReservation(reservation: ReservationDisplay) {
    this.selectedReservation = reservation;
    this.isEdit = true;
    this.reservationForm.patchValue({
      guestId: reservation.guestId,
      roomId: reservation.roomId,
      checkInDate: reservation.checkInDate.split('T')[0],
      checkOutDate: reservation.checkOutDate.split('T')[0],
      status: reservation.status
    });
  }

  clearForm() {
    this.selectedReservation = null;
    this.isEdit = false;
    this.reservationForm.reset();
    this.error = null;
  }

  submit() {
    if (this.reservationForm.invalid) return;
    this.loading = true;
    const reservationData = this.reservationForm.value;
    if (this.isEdit && this.selectedReservation) {
      this.reservationService.update(this.selectedReservation.id, reservationData).subscribe({
        next: updated => {
          this.getReservations();
          this.clearForm();
          this.loading = false;
          this.success = 'Reservation updated successfully.';
          setTimeout(() => this.success = null, 3000);
        },
        error: err => { this.error = 'Update failed.'; this.loading = false; }
      });
    } else {
      this.reservationService.add(reservationData).subscribe({
        next: added => { this.getReservations(); this.clearForm(); this.loading = false; },
        error: err => { this.error = 'Add failed.'; this.loading = false; }
      });
    }
  }

  confirmDelete() {
    if (this.reservationToDelete) {
      this.deleteReservation(this.reservationToDelete);
    }
  }

  deleteReservation(reservation: ReservationDisplay) {
    this.loading = true;
    this.reservationService.delete(reservation.id).subscribe({
      next: () => {
        this.getReservations();
        this.clearForm();
        this.loading = false;
        this.reservationToDelete = null;
        this.success = 'Reservation deleted successfully.';
        setTimeout(() => this.success = null, 3000);
      },
      error: err => { this.error = 'Delete failed.'; this.loading = false; this.reservationToDelete = null; }
    });
  }

  searchReservation() {
    if (!this.searchId.trim()) return;
    this.loading = true;
    const id = Number(this.searchId.trim());
    if (isNaN(id)) { this.error = 'Invalid ID.'; this.loading = false; return; }
    this.reservationService.getById(id).subscribe({
      next: reservation => {
        this.searchResult = this.populateDisplayData([reservation])[0];
        this.loading = false;
      },
      error: err => { this.error = 'Reservation not found.'; this.searchResult = null; this.loading = false; }
    });
  }

  clearSearch() {
    this.searchId = '';
    this.searchResult = null;
    this.error = null;
  }
}
