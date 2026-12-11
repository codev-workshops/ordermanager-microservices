import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InventoryItem } from '../../models/inventory.model';
import { InventoryApiService } from '../../services/inventory.service';
import { InventoryRestockComponent } from '../inventory-restock/inventory-restock.component';

@Component({
  selector: 'app-inventory-list',
  standalone: true,
  imports: [CommonModule, FormsModule, InventoryRestockComponent],
  template: `
    <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:1rem;">
      <h2 style="margin:0;">Inventory</h2>
      <input
        type="text"
        [(ngModel)]="search"
        placeholder="Filter by product, SKU, or location..."
        style="width:260px;"
      />
    </div>

    <p *ngIf="loading">Loading inventory...</p>
    <p *ngIf="error" style="color:#b91c1c;">{{ error }}</p>

    <table *ngIf="!loading && filteredItems.length">
      <thead>
        <tr>
          <th>SKU</th>
          <th>Product</th>
          <th>On Hand</th>
          <th>Reorder Level</th>
          <th>Status</th>
          <th>Location</th>
          <th>Last Restocked</th>
          <th>Action</th>
        </tr>
      </thead>
      <tbody>
        <tr *ngFor="let item of filteredItems" [class.low-stock]="item.quantityOnHand <= item.reorderLevel">
          <td>{{ item.productSku }}</td>
          <td>{{ item.productName }}</td>
          <td>{{ item.quantityOnHand }}</td>
          <td>{{ item.reorderLevel }}</td>
          <td>
            <span [class]="item.quantityOnHand <= item.reorderLevel ? 'badge-low' : 'badge-ok'">
              {{ item.quantityOnHand <= item.reorderLevel ? 'Low Stock' : 'In Stock' }}
            </span>
          </td>
          <td>{{ item.warehouseLocation }}</td>
          <td>{{ item.lastRestocked | date:'short' }}</td>
          <td>
            <app-inventory-restock [item]="item" (restocked)="onRestocked($event)"></app-inventory-restock>
          </td>
        </tr>
      </tbody>
    </table>

    <p *ngIf="!loading && !filteredItems.length">No inventory items found.</p>
  `
})
export class InventoryListComponent implements OnInit {
  items: InventoryItem[] = [];
  search = '';
  loading = true;
  error = '';

  constructor(private inventoryApi: InventoryApiService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';
    this.inventoryApi.getAll().subscribe({
      next: data => {
        this.items = data;
        this.loading = false;
      },
      error: () => {
        this.error = 'Failed to load inventory.';
        this.loading = false;
      }
    });
  }

  get filteredItems(): InventoryItem[] {
    const q = this.search.trim().toLowerCase();
    if (!q) return this.items;
    return this.items.filter(
      i =>
        i.productName.toLowerCase().includes(q) ||
        i.productSku.toLowerCase().includes(q) ||
        i.warehouseLocation.toLowerCase().includes(q)
    );
  }

  onRestocked(updated: InventoryItem): void {
    const idx = this.items.findIndex(i => i.productId === updated.productId);
    if (idx !== -1) {
      this.items[idx] = updated;
    }
  }
}
