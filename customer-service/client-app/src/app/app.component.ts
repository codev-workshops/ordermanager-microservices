import { Component } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <nav>
      <h1>Customer Service</h1>
      <a routerLink="/customers" routerLinkActive="active" [routerLinkActiveOptions]="{ exact: true }">Customers</a>
      <a routerLink="/customers/new" routerLinkActive="active">New Customer</a>
    </nav>
    <main>
      <router-outlet></router-outlet>
    </main>
  `
})
export class AppComponent {
  title = 'Customer Service';
}
