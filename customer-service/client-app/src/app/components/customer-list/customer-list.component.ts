import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Customer } from '../../models/customer.model';
import { CustomerApiService } from '../../services/customer.service';

@Component({
  selector: 'app-customer-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="toolbar">
      <h2>Customers</h2>
      <div style="display: flex; gap: 0.5rem; align-items: center;">
        <input
          type="text"
          [(ngModel)]="search"
          (ngModelChange)="loadCustomers()"
          placeholder="Search name, email, or city..."
        />
        <a routerLink="/customers/new"><button type="button">Add Customer</button></a>
      </div>
    </div>

    <div *ngIf="error" class="error">{{ error }}</div>

    <table *ngIf="customers.length; else emptyState">
      <thead>
        <tr>
          <th>Name</th>
          <th>Email</th>
          <th>Phone</th>
          <th>Location</th>
          <th>Actions</th>
        </tr>
      </thead>
      <tbody>
        <tr *ngFor="let c of customers">
          <td><a [routerLink]="['/customers', c.id]">{{ c.name }}</a></td>
          <td>{{ c.email }}</td>
          <td>{{ c.phone }}</td>
          <td>{{ c.city }}<span *ngIf="c.city && c.state">, </span>{{ c.state }}</td>
          <td>
            <div style="display: flex; gap: 0.5rem;">
              <a [routerLink]="['/customers', c.id, 'edit']"><button type="button" class="secondary">Edit</button></a>
              <button type="button" class="danger" (click)="remove(c)">Delete</button>
            </div>
          </td>
        </tr>
      </tbody>
    </table>

    <ng-template #emptyState>
      <div class="card">No customers found.</div>
    </ng-template>
  `
})
export class CustomerListComponent implements OnInit {
  customers: Customer[] = [];
  search = '';
  error = '';

  constructor(private readonly api: CustomerApiService) {}

  ngOnInit(): void {
    this.loadCustomers();
  }

  loadCustomers(): void {
    this.error = '';
    this.api.getAll(this.search).subscribe({
      next: (data) => (this.customers = data),
      error: () => (this.error = 'Failed to load customers.')
    });
  }

  remove(customer: Customer): void {
    this.api.delete(customer.id).subscribe({
      next: () => this.loadCustomers(),
      error: () => (this.error = `Failed to delete ${customer.name}.`)
    });
  }
}
