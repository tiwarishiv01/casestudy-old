import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GuestComponent } from '../guest/guest.component';

@NgModule({
  imports: [CommonModule, GuestComponent],
  exports: [GuestComponent]
})
export class GuestModule {}
