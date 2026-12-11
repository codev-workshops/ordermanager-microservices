import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InventoryItem } from '../../models/inventory.model';
import { InventoryApiService } from '../../services/inventory.service';
import { InventoryRestockComponent } from '../inventory-restock/inventory-restock.component';

@Component({
  selector: 'app-low-stock-alerts',
  standalone: true,
  imports: [CommonModule, InventoryRestockComponent],
  template: `
    <h2>Low Stock Alerts</h2>
    <p *ngIf="loading">Checking stock levels...</p>
    <p *ngIf="error" style="color:#b91c1c;">{{ error }}</p>

    <table *ngIf="!loading && items.length">
      <thead>
        <tr>
          <th>SKU</th>
          <th>Product</th>
          <th>On Hand</th>
          <th>Reorder Level</th>
          <th>Location</th>
          <th>Quick Restock</th>
        </tr>
      </thead>
      <tbody>
        <tr *ngFor="let item of items" class="low-stock">
          <td>{{ item.productSku }}</td>
          <td>{{ item.productName }}</td>
          <td>{{ item.quantityOnHand }}</td>
          <td>{{ item.reorderLevel }}</td>
          <td>{{ item.warehouseLocation }}</td>
          <td>
            <app-inventory-restock [item]="item" (restocked)="load()"></app-inventory-restock>
          </td>
        </tr>
      </tbody>
    </table>

    <p *ngIf="!loading && !items.length">All inventory items are above their reorder levels.</p>
  `
})
export class LowStockAlertsComponent implements OnInit {
  items: InventoryItem[] = [];
  loading = true;
  error = '';

  constructor(private inventoryApi: InventoryApiService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';
    this.inventoryApi.getLowStock().subscribe({
      next: data => {
        this.items = data;
        this.loading = false;
      },
      error: () => {
        this.error = 'Failed to load low stock alerts.';
        this.loading = false;
      }
    });
  }
}
