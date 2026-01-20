import { Component, OnInit } from '@angular/core';
import { StaffService, Staff } from './staff.service';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { NgFor, NgIf } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-staff',
  standalone: true,
  imports: [ReactiveFormsModule, FormsModule, NgFor, NgIf],
  templateUrl: './staff.component.html',
  styleUrls: ['./staff.component.css']
})
export class StaffComponent implements OnInit {
  staffList: Staff[] = [];
  selectedStaff: Staff | null = null;
  staffForm: FormGroup;
  isEdit = false;
  error: string | null = null;
  loading = false;
  staffToDelete: Staff | null = null;
  searchId = '';
  searchResult: Staff | null = null;

  constructor(private staffService: StaffService, private fb: FormBuilder) {
    this.staffForm = this.fb.group({
      userId: ['', Validators.required],
      name: ['', Validators.required],
      designation: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      address: ['', Validators.required]
    });
  }

  ngOnInit() {
    this.getStaff();
  }

  getStaff() {
    this.loading = true;
    this.staffService.getAll().subscribe({
      next: staff => { this.staffList = staff; this.loading = false; },
      error: err => { this.error = 'Failed to load staff.'; this.loading = false; }
    });
  }

  selectStaff(staff: Staff) {
    this.selectedStaff = staff;
    this.isEdit = true;
    this.staffForm.patchValue(staff);
  }

  clearForm() {
    this.selectedStaff = null;
    this.isEdit = false;
    this.staffForm.reset();
    this.error = null;
  }

  submit() {
    if (this.staffForm.invalid) return;
    this.loading = true;
    const staffData = this.staffForm.value;
    if (this.isEdit && this.selectedStaff) {
      this.staffService.update(this.selectedStaff.id, staffData).subscribe({
        next: updated => { this.getStaff(); this.clearForm(); this.loading = false; },
        error: err => { this.error = 'Update failed.'; this.loading = false; }
      });
    } else {
      this.staffService.add(staffData).subscribe({
        next: added => { this.getStaff(); this.clearForm(); this.loading = false; },
        error: err => { this.error = 'Add failed.'; this.loading = false; }
      });
    }
  }

  confirmDelete() {
    if (this.staffToDelete) {
      this.deleteStaff(this.staffToDelete);
    }
  }

  deleteStaff(staff: Staff) {
    this.loading = true;
    this.staffService.delete(staff.id).subscribe({
      next: () => { this.getStaff(); this.clearForm(); this.loading = false; this.staffToDelete = null; },
      error: err => { this.error = 'Delete failed.'; this.loading = false; this.staffToDelete = null; }
    });
  }

  searchStaff() {
    if (!this.searchId.trim()) return;
    this.loading = true;
    const id = Number(this.searchId.trim());
    if (isNaN(id)) { this.error = 'Invalid ID.'; this.loading = false; return; }
    this.staffService.getById(id).subscribe({
      next: staff => { this.searchResult = staff; this.loading = false; },
      error: err => { this.error = 'Staff not found.'; this.searchResult = null; this.loading = false; }
    });
  }

  clearSearch() {
    this.searchId = '';
    this.searchResult = null;
    this.error = null;
  }
}
