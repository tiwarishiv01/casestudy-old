import { Routes } from '@angular/router';
import { GuestComponent } from './guest/guest.component';
import { RoomComponent } from './room/room.component';
import { ReservationComponent } from './reservation/reservation.component';
import { StaffComponent } from './staff/staff.component';
import { PaymentComponent } from './payment/payment.component';
import { BillComponent } from './bill/bill.component';
import { InventoryComponent } from './inventory/inventory.component';
import { AuthComponent } from './auth/auth.component';
import { DashboardComponent } from './dashboard/dashboard.component';
import { ChatbotComponent } from './chatbot/chatbot.component';

export const routes: Routes = [
  { path: 'dashboard', component: DashboardComponent },
  { path: 'guest', component: GuestComponent },
  { path: 'room', component: RoomComponent },
  { path: 'reservation', component: ReservationComponent },
  { path: 'staff', component: StaffComponent },
  { path: 'payment', component: PaymentComponent },
  { path: 'bill', component: BillComponent },
  { path: 'inventory', component: InventoryComponent },
  { path: 'chatbot', component: ChatbotComponent },
  { path: 'auth', component: AuthComponent },
  { path: '', redirectTo: '/auth', pathMatch: 'full' },
  { path: '**', redirectTo: '/auth' }
];
