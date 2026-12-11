import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InventoryItem } from '../../models/inventory.model';
import { InventoryApiService } from '../../services/inventory.service';

@Component({
  selector: 'app-inventory-restock',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div style="display:flex; gap:0.5rem; align-items:center;">
      <input
        type="number"
        min="1"
        [(ngModel)]="quantity"
        style="width:70px;"
        aria-label="Restock quantity"
      />
      <button (click)="submit()" [disabled]="loading || quantity < 1">
        {{ loading ? '...' : 'Restock' }}
      </button>
    </div>
    <small *ngIf="error" style="color:#b91c1c;">{{ error }}</small>
  `
})
export class InventoryRestockComponent {
  @Input({ required: true }) item!: InventoryItem;
  @Output() restocked = new EventEmitter<InventoryItem>();

  quantity = 10;
  loading = false;
  error = '';

  constructor(private inventoryApi: InventoryApiService) {}

  submit(): void {
    if (this.quantity < 1) return;
    this.loading = true;
    this.error = '';
    this.inventoryApi.restock(this.item.productId, this.quantity).subscribe({
      next: updated => {
        this.loading = false;
        this.restocked.emit(updated);
      },
      error: () => {
        this.loading = false;
        this.error = 'Restock failed';
      }
    });
  }
}
