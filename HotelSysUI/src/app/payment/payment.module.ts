import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PaymentComponent } from '../payment/payment.component';

@NgModule({
  imports: [CommonModule, PaymentComponent],
  exports: [PaymentComponent]
})
export class PaymentModule {}
