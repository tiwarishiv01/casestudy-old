import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BillComponent } from '../bill/bill.component';

@NgModule({
  imports: [CommonModule, BillComponent],
  exports: [BillComponent]
})
export class BillModule {}
