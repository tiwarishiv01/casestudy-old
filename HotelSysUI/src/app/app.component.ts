import { Component } from '@angular/core';
import { NgIf } from '@angular/common';
import { NavbarComponent } from './navbar/navbar.component';
import { ChatbotComponent } from './chatbot/chatbot.component';
import { RouterOutlet, Router, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [NgIf, RouterOutlet, NavbarComponent, ChatbotComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'HotelSysUI';
  isAuthRoute = false;

  constructor(public router: Router) {
    // Set initial value for first load
    this.isAuthRoute = this.router.url.startsWith('/auth');
    this.router.events.pipe(filter(e => e instanceof NavigationEnd)).subscribe(() => {
      this.isAuthRoute = this.router.url.startsWith('/auth');
    });
  }

  onLogout() {
    localStorage.removeItem('token');
    this.router.navigate(['/auth']);
  }
}
