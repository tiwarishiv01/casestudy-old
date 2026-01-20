import { Component, OnInit } from '@angular/core';
import { RoomService, Room } from './room.service';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { NgFor, NgIf, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-room',
  standalone: true,
  imports: [ReactiveFormsModule, FormsModule, NgFor, NgIf, DecimalPipe],
  templateUrl: './room.component.html',
  styleUrls: ['./room.component.css']
})
export class RoomComponent implements OnInit {
  rooms: Room[] = [];
  selectedRoom: Room | null = null;
  roomForm: FormGroup;
  isEdit = false;
  error: string | null = null;
  loading = false;
  roomToDelete: Room | null = null;
  searchId = '';
  searchResult: Room | null = null;

  constructor(private roomService: RoomService, private fb: FormBuilder) {
    this.roomForm = this.fb.group({
      roomNumber: ['', Validators.required],
      type: ['', Validators.required],
      status: ['', Validators.required],
      price: ['', [Validators.required, Validators.min(0)]]
    });
  }

  ngOnInit() {
    this.getRooms();
  }

  getRooms() {
    this.loading = true;
    this.roomService.getAll().subscribe({
      next: rooms => { this.rooms = rooms; this.loading = false; },
      error: err => { this.error = 'Failed to load rooms.'; this.loading = false; }
    });
  }

  selectRoom(room: Room) {
    this.selectedRoom = room;
    this.isEdit = true;
    this.roomForm.patchValue(room);
  }

  clearForm() {
    this.selectedRoom = null;
    this.isEdit = false;
    this.roomForm.reset();
    this.error = null;
  }

  submit() {
    if (this.roomForm.invalid) return;
    this.loading = true;
    const roomData = this.roomForm.value;
    if (this.isEdit && this.selectedRoom) {
      this.roomService.update(this.selectedRoom.id, roomData).subscribe({
        next: updated => { this.getRooms(); this.clearForm(); this.loading = false; },
        error: err => { this.error = 'Update failed.'; this.loading = false; }
      });
    } else {
      this.roomService.add(roomData).subscribe({
        next: added => { this.getRooms(); this.clearForm(); this.loading = false; },
        error: err => { this.error = 'Add failed.'; this.loading = false; }
      });
    }
  }

  confirmDelete() {
    if (this.roomToDelete) {
      this.deleteRoom(this.roomToDelete);
    }
  }

  deleteRoom(room: Room) {
    this.loading = true;
    this.roomService.delete(room.id).subscribe({
      next: () => { this.getRooms(); this.clearForm(); this.loading = false; this.roomToDelete = null; },
      error: err => { this.error = 'Delete failed.'; this.loading = false; this.roomToDelete = null; }
    });
  }

  searchRoom() {
    if (!this.searchId.trim()) return;
    this.loading = true;
    const id = Number(this.searchId.trim());
    if (isNaN(id)) { this.error = 'Invalid ID.'; this.loading = false; return; }
    this.roomService.getById(id).subscribe({
      next: room => { this.searchResult = room; this.loading = false; },
      error: err => { this.error = 'Room not found.'; this.searchResult = null; this.loading = false; }
    });
  }

  clearSearch() {
    this.searchId = '';
    this.searchResult = null;
    this.error = null;
  }
}
