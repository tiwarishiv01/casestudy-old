import { Component, OnInit } from '@angular/core';
import { BillService, Bill } from './bill.service';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { NgFor, NgIf, DatePipe } from '@angular/common';

@Component({
  selector: 'app-bill',
  standalone: true,
  imports: [ReactiveFormsModule, NgFor, NgIf, DatePipe],
  templateUrl: './bill.component.html',
  styleUrls: ['./bill.component.css']
})
export class BillComponent implements OnInit {
  bills: Bill[] = [];
  selectedBill: Bill | null = null;
  billForm: FormGroup;
  isEdit = false;
  error: string | null = null;
  loading = false;
  billToDelete: Bill | null = null;

  constructor(private billService: BillService, private fb: FormBuilder) {
    this.billForm = this.fb.group({
      reservationId: ['', Validators.required],
      amount: ['', [Validators.required, Validators.min(0)]],
      issueDate: ['', Validators.required]
    });
  }

  ngOnInit() {
    this.getBills();
  }

  getBills() {
    this.loading = true;
    this.billService.getAll().subscribe({
      next: bills => { this.bills = bills; this.loading = false; },
      error: err => { this.error = 'Failed to load bills.'; this.loading = false; }
    });
  }

  selectBill(bill: Bill) {
    this.selectedBill = bill;
    this.isEdit = true;
    // Convert issueDate to yyyy-MM-dd for input type="date"
    const dateOnly = bill.issueDate ? bill.issueDate.split('T')[0] : '';
    this.billForm.patchValue({ ...bill, issueDate: dateOnly });
  }

  clearForm() {
    this.selectedBill = null;
    this.isEdit = false;
    this.billForm.reset();
    this.error = null;
  }

  submit() {
    if (this.billForm.invalid) return;
    this.loading = true;
    const billData = this.billForm.value;
    if (this.isEdit && this.selectedBill) {
      this.billService.update(this.selectedBill.id, billData).subscribe({
        next: updated => { this.getBills(); this.clearForm(); this.loading = false; },
        error: err => { this.error = 'Update failed.'; this.loading = false; }
      });
    } else {
      this.billService.add(billData).subscribe({
        next: added => { this.getBills(); this.clearForm(); this.loading = false; },
        error: err => { this.error = 'Add failed.'; this.loading = false; }
      });
    }
  }

  deleteBill(bill: Bill) {
    this.loading = true;
    this.billService.delete(bill.id).subscribe({
      next: () => { this.getBills(); this.clearForm(); this.loading = false; this.billToDelete = null; },
      error: err => { this.error = 'Delete failed.'; this.loading = false; this.billToDelete = null; }
    });
  }

  confirmDelete() {
    if (this.billToDelete) {
      this.deleteBill(this.billToDelete);
    }
  }

  getBillById(id: number) {
    this.loading = true;
    this.billService.getById(id).subscribe({
      next: bill => { this.selectedBill = bill; this.isEdit = true; this.billForm.patchValue(bill); this.loading = false; },
      error: err => { this.error = 'Bill not found.'; this.loading = false; }
    });
  }
}
