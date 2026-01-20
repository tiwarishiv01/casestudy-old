import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { StaffComponent } from '../staff/staff.component';

@NgModule({
  imports: [CommonModule, StaffComponent],
  exports: [StaffComponent]
})
export class StaffModule {}
