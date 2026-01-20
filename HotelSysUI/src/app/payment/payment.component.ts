import { Component, OnInit } from '@angular/core';
import { PaymentService, Payment } from './payment.service';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { NgFor, NgIf, DatePipe, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-payment',
  standalone: true,
  imports: [ReactiveFormsModule, FormsModule, NgFor, NgIf, DatePipe, DecimalPipe],
  templateUrl: './payment.component.html',
  styleUrls: ['./payment.component.css']
})
export class PaymentComponent implements OnInit {
  payments: Payment[] = [];
  selectedPayment: Payment | null = null;
  paymentForm: FormGroup;
  isEdit = false;
  error: string | null = null;
  loading = false;
  paymentToDelete: Payment | null = null;
  searchId = '';
  searchResult: Payment | null = null;

  constructor(private paymentService: PaymentService, private fb: FormBuilder) {
    this.paymentForm = this.fb.group({
      id: [null], // Add id for edit
      reservationId: ['', Validators.required],
      amount: ['', [Validators.required, Validators.min(0)]],
      paymentDate: ['', Validators.required],
      status: ['Completed', Validators.required]
    });
  }

  ngOnInit() {
    this.getPayments();
  }

  getPayments() {
    this.loading = true;
    this.paymentService.getAll().subscribe({
      next: payments => { this.payments = payments; this.loading = false; },
      error: err => { this.error = 'Failed to load payments.'; this.loading = false; }
    });
  }

  selectPayment(payment: Payment) {
    this.selectedPayment = payment;
    this.isEdit = true;
    // Convert paymentDate to yyyy-MM-dd for input type="date"
    const dateOnly = payment.paymentDate ? payment.paymentDate.split('T')[0] : '';
    this.paymentForm.patchValue({
      id: payment.id,
      reservationId: payment.reservationId,
      amount: payment.amount,
      paymentDate: dateOnly,
      status: payment.status || 'Completed'
    });
  }

  clearForm() {
    this.selectedPayment = null;
    this.isEdit = false;
    this.paymentForm.reset();
    this.error = null;
  }

  submit() {
    if (this.paymentForm.invalid) return;
    this.loading = true;
    const paymentData = { ...this.paymentForm.value };
    // Convert paymentDate to ISO string if needed
    if (paymentData.paymentDate && typeof paymentData.paymentDate === 'string' && paymentData.paymentDate.length === 10) {
      paymentData.paymentDate = new Date(paymentData.paymentDate).toISOString();
    }
    paymentData.amount = Number(paymentData.amount);
    paymentData.reservationId = Number(paymentData.reservationId);
    // Always send all fields for both add and update
    if (this.isEdit && this.selectedPayment) {
      this.paymentService.update(this.selectedPayment.id, paymentData).subscribe({
        next: updated => { this.getPayments(); this.clearForm(); this.loading = false; },
        error: err => {
          this.error = err?.error?.errors?.[0] || 'Update failed.';
          this.loading = false;
        }
      });
    } else {
      // Remove id for add
      delete paymentData.id;
      this.paymentService.add(paymentData).subscribe({
        next: added => { this.getPayments(); this.clearForm(); this.loading = false; },
        error: err => {
          this.error = err?.error?.errors?.[0] || 'Add failed.';
          this.loading = false;
        }
      });
    }
  }

  confirmDelete() {
    if (this.paymentToDelete) {
      this.deletePayment(this.paymentToDelete);
    }
  }

  deletePayment(payment: Payment) {
    this.loading = true;
    this.paymentService.delete(payment.id).subscribe({
      next: () => { this.getPayments(); this.clearForm(); this.loading = false; this.paymentToDelete = null; },
      error: err => { this.error = 'Delete failed.'; this.loading = false; this.paymentToDelete = null; }
    });
  }

  searchPayment() {
    if (!this.searchId.trim()) return;
    this.loading = true;
    const id = Number(this.searchId.trim());
    if (isNaN(id)) { this.error = 'Invalid ID.'; this.loading = false; return; }
    this.paymentService.getById(id).subscribe({
      next: payment => { this.searchResult = payment; this.loading = false; },
      error: err => { this.error = 'Payment not found.'; this.searchResult = null; this.loading = false; }
    });
  }

  clearSearch() {
    this.searchId = '';
    this.searchResult = null;
    this.error = null;
  }
}
