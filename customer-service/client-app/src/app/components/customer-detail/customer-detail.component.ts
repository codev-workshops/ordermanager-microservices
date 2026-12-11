import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Customer } from '../../models/customer.model';
import { CustomerApiService } from '../../services/customer.service';

@Component({
  selector: 'app-customer-detail',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div *ngIf="error" class="error">{{ error }}</div>
    <div *ngIf="customer" class="card">
      <h2>{{ customer.name }}</h2>
      <p><strong>Email:</strong> {{ customer.email }}</p>
      <p><strong>Phone:</strong> {{ customer.phone || '—' }}</p>
      <p>
        <strong>Address:</strong>
        {{ customer.address }}, {{ customer.city }}, {{ customer.state }} {{ customer.zipCode }}
      </p>
      <div class="actions">
        <a [routerLink]="['/customers', customer.id, 'edit']"><button type="button">Edit</button></a>
        <a routerLink="/customers"><button type="button" class="secondary">Back</button></a>
      </div>
    </div>
  `
})
export class CustomerDetailComponent implements OnInit {
  customer: Customer | null = null;
  error = '';

  constructor(
    private readonly route: ActivatedRoute,
    private readonly api: CustomerApiService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.api.getById(id).subscribe({
      next: (data) => (this.customer = data),
      error: () => (this.error = 'Customer not found.')
    });
  }
}
