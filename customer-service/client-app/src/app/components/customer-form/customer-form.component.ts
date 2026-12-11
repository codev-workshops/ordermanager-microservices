import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CustomerPayload } from '../../models/customer.model';
import { CustomerApiService } from '../../services/customer.service';

@Component({
  selector: 'app-customer-form',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="card">
      <h2>{{ customerId ? 'Edit Customer' : 'New Customer' }}</h2>
      <div *ngIf="error" class="error">{{ error }}</div>
      <form (ngSubmit)="save()">
        <div class="form-grid">
          <div class="form-field">
            <label for="name">Name</label>
            <input id="name" name="name" [(ngModel)]="form.name" required />
          </div>
          <div class="form-field">
            <label for="email">Email</label>
            <input id="email" name="email" type="email" [(ngModel)]="form.email" required />
          </div>
          <div class="form-field">
            <label for="phone">Phone</label>
            <input id="phone" name="phone" [(ngModel)]="form.phone" />
          </div>
          <div class="form-field">
            <label for="address">Address</label>
            <input id="address" name="address" [(ngModel)]="form.address" />
          </div>
          <div class="form-field">
            <label for="city">City</label>
            <input id="city" name="city" [(ngModel)]="form.city" />
          </div>
          <div class="form-field">
            <label for="state">State</label>
            <input id="state" name="state" [(ngModel)]="form.state" />
          </div>
          <div class="form-field">
            <label for="zipCode">Zip Code</label>
            <input id="zipCode" name="zipCode" [(ngModel)]="form.zipCode" />
          </div>
        </div>
        <div class="actions">
          <button type="submit" [disabled]="saving">{{ saving ? 'Saving...' : 'Save' }}</button>
          <a routerLink="/customers"><button type="button" class="secondary">Cancel</button></a>
        </div>
      </form>
    </div>
  `
})
export class CustomerFormComponent implements OnInit {
  customerId: number | null = null;
  saving = false;
  error = '';
  form: CustomerPayload = {
    name: '',
    email: '',
    phone: '',
    address: '',
    city: '',
    state: '',
    zipCode: ''
  };

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly api: CustomerApiService
  ) {}

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.customerId = Number(idParam);
      this.api.getById(this.customerId).subscribe({
        next: (c) => {
          this.form = {
            name: c.name,
            email: c.email,
            phone: c.phone,
            address: c.address,
            city: c.city,
            state: c.state,
            zipCode: c.zipCode
          };
        },
        error: () => (this.error = 'Failed to load customer.')
      });
    }
  }

  save(): void {
    this.saving = true;
    this.error = '';
    const request$ = this.customerId
      ? this.api.update(this.customerId, this.form)
      : this.api.create(this.form);

    request$.subscribe({
      next: () => {
        this.saving = false;
        this.router.navigate(['/customers']);
      },
      error: (err) => {
        this.saving = false;
        this.error = err?.error?.error || 'Failed to save customer.';
      }
    });
  }
}
